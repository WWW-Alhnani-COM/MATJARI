using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Matjari.IntegrationTests.Tenancy;

[Collection("PostgreSQL integration")]
public sealed class PublicStorefrontRlsIntegrationTests
{
    [Fact]
    public async Task AnonymousApplicationRoleCanReadOnlyPublishedStorefrontRecords()
    {
        var connectionString = Environment.GetEnvironmentVariable("MATJARI_TEST_DB")
            ?? throw new InvalidOperationException("MATJARI_TEST_DB must point to an ephemeral PostgreSQL test database.");

        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql(connectionString)
            .Options;
        await using (var migrationContext = new MatjariDbContext(options, new TenantContext()))
            await migrationContext.Database.MigrateAsync();

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        var activeStoreId = Guid.NewGuid();
        var draftStoreId = Guid.NewGuid();
        var activeProductId = Guid.NewGuid();
        var draftProductId = Guid.NewGuid();
        var activeContactId = Guid.NewGuid();
        var inactiveContactId = Guid.NewGuid();
        var activeDeliveryId = Guid.NewGuid();
        var inactiveDeliveryId = Guid.NewGuid();
        var templateId = await ScalarGuidAsync(connection,
            "SELECT id FROM public.store_templates WHERE is_active = true ORDER BY created_at LIMIT 1");

        await using var transaction = await connection.BeginTransactionAsync();
        await ExecuteAsync(connection, transaction,
            "INSERT INTO public.stores (id, slug, name, status, default_currency, default_locale, created_at) VALUES (@id, @slug, 'Public Store', 'active', 'YER', 'ar-YE', now()), (@draft, @draft_slug, 'Draft Store', 'draft', 'YER', 'ar-YE', now())",
            ("id", activeStoreId), ("slug", $"public-{activeStoreId:N}"),
            ("draft", draftStoreId), ("draft_slug", $"draft-{draftStoreId:N}"));

        if (templateId != Guid.Empty)
            await ExecuteAsync(connection, transaction,
                "INSERT INTO public.store_designs (store_id, template_id, activity_profile_key, design_config, version, updated_at) VALUES (@store, @template, 'default', '{\"overrides\":{\"brandColor\":\"#111111\",\"accentColor\":\"#D11A32\"}}'::jsonb, 1, now())",
                ("store", activeStoreId), ("template", templateId));

        await ExecuteAsync(connection, transaction,
            "INSERT INTO public.products (store_id, id, slug, name, price, currency, attributes, status, created_at, updated_at) VALUES (@store, @active_id, 'active-product', 'Active Product', 100, 'YER', '{}'::jsonb, 'active', now(), now()), (@store, @draft_id, 'draft-product', 'Draft Product', 100, 'YER', '{}'::jsonb, 'draft', now(), now())",
            ("store", activeStoreId), ("active_id", activeProductId), ("draft_id", draftProductId));
        await ExecuteAsync(connection, transaction,
            "INSERT INTO public.store_contact_methods (store_id, id, method_type, label, value, sort_order, is_primary, is_active, created_at, updated_at) VALUES (@store, @active_id, 'phone', 'Phone', '+967777123456', 0, true, true, now(), now()), (@store, @inactive_id, 'phone', 'Old phone', '+967777123457', 1, false, false, now(), now())",
            ("store", activeStoreId), ("active_id", activeContactId), ("inactive_id", inactiveContactId));
        await ExecuteAsync(connection, transaction,
            "INSERT INTO public.store_delivery_regions (store_id, id, region_key, name, fee, currency, min_days, max_days, is_active, created_at, updated_at) VALUES (@store, @active_id, 'sanaa-city', 'Sanaa', 500, 'YER', 1, 3, true, now(), now()), (@store, @inactive_id, 'old-city', 'Old City', 700, 'YER', 1, 4, false, now(), now())",
            ("store", activeStoreId), ("active_id", activeDeliveryId), ("inactive_id", inactiveDeliveryId));

        await ExecuteAsync(connection, transaction, "SET LOCAL ROLE matjari_app");
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.stores WHERE id = @id", ("id", activeStoreId)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.stores WHERE id = @id", ("id", draftStoreId)));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.products WHERE id = @id", ("id", activeProductId)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.products WHERE id = @id", ("id", draftProductId)));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.store_contact_methods WHERE id = @id", ("id", activeContactId)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.store_contact_methods WHERE id = @id", ("id", inactiveContactId)));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.store_delivery_regions WHERE id = @id", ("id", activeDeliveryId)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.store_delivery_regions WHERE id = @id", ("id", inactiveDeliveryId)));
        await ExecuteAsync(connection, transaction, "SAVEPOINT public_storefront_write_denied");
        var publicWriteException = await Assert.ThrowsAsync<PostgresException>(() => ExecuteAsync(connection, transaction,
            "INSERT INTO public.products (store_id, id, slug, name, price, currency, attributes, status, created_at, updated_at) VALUES (@store, @id, 'public-write-attempt', 'Forbidden Product', 1, 'YER', '{}'::jsonb, 'active', now(), now())",
            ("store", activeStoreId), ("id", Guid.NewGuid())));
        Assert.Equal("42501", publicWriteException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT public_storefront_write_denied");
        if (templateId != Guid.Empty)
            Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
                "SELECT count(*) FROM public.store_designs WHERE store_id = @store", ("store", activeStoreId)));

        var contextOptions = new DbContextOptionsBuilder<MatjariDbContext>().UseNpgsql(connection).Options;
        await using (var storefrontContext = new MatjariDbContext(contextOptions, new TenantContext()))
        {
            await storefrontContext.Database.UseTransactionAsync(transaction);
            var storefront = await new PublicStorefrontExecutor(storefrontContext)
                .GetAsync($"public-{activeStoreId:N}");
            Assert.NotNull(storefront);
            Assert.Equal("Public Store", storefront.Name);
            Assert.Single(storefront.Products);
            Assert.Equal("Active Product", storefront.Products[0].Name);
            Assert.Single(storefront.Contacts);
            Assert.Single(storefront.DeliveryRegions);
        }

        await transaction.RollbackAsync();
    }

    private static async Task ExecuteAsync(NpgsqlConnection connection, NpgsqlTransaction? transaction,
        string sql, params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        await command.ExecuteNonQueryAsync();
    }

    private static async Task<long> ScalarLongAsync(NpgsqlConnection connection, NpgsqlTransaction? transaction,
        string sql, params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value);
        return Convert.ToInt64(await command.ExecuteScalarAsync());
    }

    private static async Task<Guid> ScalarGuidAsync(NpgsqlConnection connection, string sql)
    {
        await using var command = new NpgsqlCommand(sql, connection);
        var value = await command.ExecuteScalarAsync();
        return value is Guid id ? id : Guid.Empty;
    }
}
