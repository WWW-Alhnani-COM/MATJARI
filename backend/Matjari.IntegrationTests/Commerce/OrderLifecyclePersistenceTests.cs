using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Matjari.IntegrationTests.Commerce;

[Collection("PostgreSQL integration")]
public sealed class OrderLifecyclePersistenceTests
{
    [Fact]
    public async Task OrderTablesEnforceTenantIsolationCompositeReferencesAndImmutableHistory()
    {
        var connectionString = Environment.GetEnvironmentVariable("MATJARI_TEST_DB")
            ?? throw new InvalidOperationException("MATJARI_TEST_DB must point to an ephemeral PostgreSQL test database.");
        var options = new DbContextOptionsBuilder<MatjariDbContext>().UseNpgsql(connectionString).Options;
        await using (var migrationContext = new MatjariDbContext(options, new TenantContext()))
            await migrationContext.Database.MigrateAsync();

        var storeA = Guid.NewGuid();
        var storeB = Guid.NewGuid();
        var statusA = Guid.NewGuid();
        var orderA = Guid.NewGuid();
        var orderB = Guid.NewGuid();
        var historyA = Guid.NewGuid();
        var requestKey = Guid.NewGuid();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();
        await InsertStoreAsync(connection, storeA);
        await InsertStoreAsync(connection, storeB);

        await using (var transaction = await connection.BeginTransactionAsync())
        {
            await ExecuteAsync(connection, transaction, "SET LOCAL ROLE matjari_app");
            await SetTenantAsync(connection, transaction, storeA);
            await ExecuteAsync(connection, transaction,
                """
                INSERT INTO merchant_order_statuses
                (id, store_id, key, arabic_label, english_label, phase, sort_order, created_at)
                VALUES (@id, @store, 'preparing', 'قيد التجهيز', 'Preparing', 3, 10, now())
                """, ("id", statusA), ("store", storeA));
            await ExecuteAsync(connection, transaction,
                """
                INSERT INTO orders (id, store_id, status, merchant_status_id, created_at, updated_at)
                VALUES (@id, @store, 'Processing', @status, now(), now())
                """, ("id", orderA), ("store", storeA), ("status", statusA));
            await ExecuteAsync(connection, transaction,
                """
                INSERT INTO order_status_history
                (id, store_id, order_id, from_status, to_status, merchant_status_id, occurred_at, request_key)
                VALUES (@id, @store, @order, 'Confirmed', 'Processing', @status, now(), @request)
                """, ("id", historyA), ("store", storeA), ("order", orderA), ("status", statusA), ("request", requestKey));

            Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
                "SELECT count(*) FROM orders WHERE store_id = @store", ("store", storeA)));
            Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
                "SELECT count(*) FROM orders WHERE store_id = @store", ("store", storeB)));
            Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
                "SELECT count(*) FROM order_status_history WHERE store_id = @store", ("store", storeA)));

            await ExecuteAsync(connection, transaction, "SAVEPOINT duplicate_order_request_key");
            var duplicateRequest = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(connection, transaction,
                    """
                    INSERT INTO order_status_history
                    (id, store_id, order_id, from_status, to_status, occurred_at, request_key)
                    VALUES (@id, @store, @order, 'Confirmed', 'Processing', now(), @request)
                    """, ("id", Guid.NewGuid()), ("store", storeA), ("order", orderA), ("request", requestKey)));
            Assert.Equal("23505", duplicateRequest.SqlState);
            await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT duplicate_order_request_key");

            await ExecuteAsync(connection, transaction, "SAVEPOINT cross_tenant_order_insert");
            var tenantWrite = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(connection, transaction,
                    "INSERT INTO orders (id, store_id, status, created_at, updated_at) VALUES (@id, @store, 'Pending', now(), now())",
                    ("id", Guid.NewGuid()), ("store", storeB)));
            Assert.Equal("42501", tenantWrite.SqlState);
            await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT cross_tenant_order_insert");

            // The runtime role is denied UPDATE before the append-only trigger is reached.
            await ExecuteAsync(connection, transaction, "SAVEPOINT immutable_history_runtime_role");
            var runtimeMutation = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(connection, transaction,
                    "UPDATE order_status_history SET note = 'tampered' WHERE store_id = @store AND id = @id",
                    ("store", storeA), ("id", historyA)));
            Assert.Equal("42501", runtimeMutation.SqlState);
            await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT immutable_history_runtime_role");

            // Verify the database trigger independently using the migration-owner session role.
            await ExecuteAsync(connection, transaction, "SAVEPOINT immutable_history_trigger");
            await ExecuteAsync(connection, transaction, "RESET ROLE");
            var triggerMutation = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(connection, transaction,
                    "UPDATE order_status_history SET note = 'tampered' WHERE store_id = @store AND id = @id",
                    ("store", storeA), ("id", historyA)));
            Assert.Equal("55000", triggerMutation.SqlState);
            await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT immutable_history_trigger");
            await transaction.CommitAsync();
        }

        await using (var transaction = await connection.BeginTransactionAsync())
        {
            await ExecuteAsync(connection, transaction, "SET LOCAL ROLE matjari_app");
            await SetTenantAsync(connection, transaction, storeB);
            await ExecuteAsync(connection, transaction,
                "INSERT INTO orders (id, store_id, status, created_at, updated_at) VALUES (@id, @store, 'Pending', now(), now())",
                ("id", orderB), ("store", storeB));
            await ExecuteAsync(connection, transaction, "SAVEPOINT cross_store_history_reference");
            var foreignKey = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(connection, transaction,
                    """
                    INSERT INTO order_status_history
                    (id, store_id, order_id, to_status, occurred_at)
                    VALUES (@id, @store, @order, 'Pending', now())
                    """, ("id", Guid.NewGuid()), ("store", storeB), ("order", orderA)));
            Assert.Equal("23503", foreignKey.SqlState);
            await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT cross_store_history_reference");
            await transaction.RollbackAsync();
        }
    }

    private static Task InsertStoreAsync(NpgsqlConnection connection, Guid storeId) =>
        ExecuteAsync(connection, null,
            """
            INSERT INTO stores (id, slug, name, status, default_currency, default_locale, created_at)
            VALUES (@id, @slug, 'Order persistence test', 'active', 'YER', 'ar-YE', now())
            """, ("id", storeId), ("slug", $"order-test-{storeId:N}"));

    private static Task SetTenantAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, Guid storeId) =>
        ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)", ("tenant", storeId.ToString()));

    private static async Task ExecuteAsync(
        NpgsqlConnection connection, NpgsqlTransaction? transaction, string sql,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<long> ScalarLongAsync(
        NpgsqlConnection connection, NpgsqlTransaction transaction, string sql,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }
}
