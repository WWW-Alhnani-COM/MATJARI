using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Matjari.IntegrationTests.Tenancy;

[Collection("PostgreSQL integration")]
public sealed class PostgresRlsIntegrationTests
{
    [Fact]
    public async Task TenantPoliciesFailClosedAndRejectCrossStoreWrites()
    {
        var connectionString = Environment.GetEnvironmentVariable("MATJARI_TEST_DB")
            ?? throw new InvalidOperationException("MATJARI_TEST_DB must point to an ephemeral PostgreSQL test database.");

        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using (var context = new MatjariDbContext(options, new TenantContext()))
        {
            await context.Database.MigrateAsync();
        }

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        Assert.Equal(1L, await ScalarLongAsync(connection, null,
            "SELECT count(*) FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'users' AND column_name = 'password_hash'"));
        Assert.Equal(1L, await ScalarLongAsync(connection, null,
            "SELECT CASE WHEN to_regclass('public.user_sessions') IS NULL THEN 0 ELSE 1 END"));

        var userA = Guid.NewGuid();
        var userB = Guid.NewGuid();
        var userC = Guid.NewGuid();
        var userD = Guid.NewGuid();
        var userE = Guid.NewGuid();
        var userF = Guid.NewGuid();
        var userG = Guid.NewGuid();
        var storeA = Guid.NewGuid();
        var storeB = Guid.NewGuid();
        var membershipA = Guid.NewGuid();
        var membershipB = Guid.NewGuid();
        var membershipC = Guid.NewGuid();
        var roleA = Guid.NewGuid();
        var roleB = Guid.NewGuid();
        Guid createdAuditId = Guid.Empty;

        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userA), ("email", $"{userA:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userB), ("email", $"{userB:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userC), ("email", $"{userC:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userD), ("email", $"{userD:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userE), ("email", $"{userE:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'active', now())",
            ("id", userF), ("email", $"{userF:N}@example.test"));
        await ExecuteAsync(connection, null,
            "INSERT INTO users (id, normalized_email, status, created_at) VALUES (@id, @email, 'suspended', now())",
            ("id", userG), ("email", $"{userG:N}@example.test"));

        await InsertStoreAsync(connection, storeA);
        await InsertStoreAsync(connection, storeB);

        await ExecuteAsync(connection, null,
            "INSERT INTO store_ownerships (store_id, user_id, ownership_type, created_at) VALUES (@store, @user, 'primary', now())",
            ("store", storeA), ("user", userA));
        await ExecuteAsync(connection, null,
            "INSERT INTO store_ownerships (store_id, user_id, ownership_type, created_at) VALUES (@store, @user, 'co_owner', now())",
            ("store", storeB), ("user", userB));

        await ExecuteAsync(connection, null,
            "INSERT INTO user_sessions (id, user_id, token_hash, created_at, expires_at) VALUES (@id, @user, @hash, now(), now() + interval '12 hours')",
            ("id", Guid.NewGuid()), ("user", userA), ("hash", new string('a', 64)));

        await InsertMembershipAsync(connection, membershipA, storeA, userA);
        await InsertMembershipAsync(connection, membershipB, storeB, userB);
        await InsertRoleAsync(connection, roleA, storeA);
        await InsertRoleAsync(connection, roleB, storeB);
        var storeReadPermissionId = await GetPermissionIdAsync(connection, "store.read");
        var storeManagePermissionId = await GetPermissionIdAsync(connection, "store.manage");
        Assert.NotEqual(Guid.Empty, storeManagePermissionId);
        await InsertMembershipAsync(connection, membershipC, storeB, userC, "suspended");
        await InsertMembershipRoleAsync(connection, storeB, membershipB, roleB);
        await InsertMembershipRoleAsync(connection, storeB, membershipC, roleB);
        await InsertRolePermissionAsync(connection, storeB, roleB, storeReadPermissionId);

        var verifiedHost = $"shop-{storeB:N}.example.test";
        var pendingHost = $"pending-{storeA:N}.example.test";
        await InsertDomainAsync(connection, Guid.NewGuid(), storeB, verifiedHost, "verified");
        await InsertDomainAsync(connection, Guid.NewGuid(), storeA, pendingHost, "pending");

        var roleSecurity = await ScalarLongAsync(connection, null,
            "SELECT count(*) FROM pg_roles WHERE rolname = 'matjari_app' AND rolsuper = false AND rolbypassrls = false AND rolcanlogin = false");
        Assert.Equal(1L, roleSecurity);
        Assert.Equal(0L, await ScalarLongAsync(connection, null,
            "SELECT count(*) FROM (VALUES ('INSERT'), ('UPDATE'), ('DELETE')) AS privilege(name) WHERE has_table_privilege('matjari_app', 'public.permissions', privilege.name)"));

        await using var transaction = await connection.BeginTransactionAsync();
        await ExecuteAsync(connection, transaction, "SET LOCAL ROLE matjari_app");
        Assert.Equal(24L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.activity_categories WHERE is_active = true"));
        Assert.Equal(8L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.activity_categories WHERE level = 1 AND parent_id IS NULL"));
        await ExecuteAsync(connection, transaction, "SAVEPOINT permission_catalog_write_denied");
        var permissionCatalogWriteException = await Assert.ThrowsAsync<PostgresException>(() =>
            ExecuteAsync(connection, transaction,
                "UPDATE public.permissions SET description = 'unauthorized mutation' WHERE key = 'orders.read'"));
        Assert.Equal("42501", permissionCatalogWriteException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT permission_catalog_write_denied");
        Assert.Equal(16L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM public.activity_categories WHERE level = 2 AND parent_id IS NOT NULL"));
        await ExecuteAsync(connection, transaction, "SAVEPOINT taxonomy_write_denied");
        var taxonomyWriteException = await Assert.ThrowsAsync<PostgresException>(() =>
            ExecuteAsync(connection, transaction,
                "UPDATE public.activity_categories SET name_ar = 'تعديل غير مصرح' WHERE key = 'fashion'"));
        Assert.Equal("42501", taxonomyWriteException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT taxonomy_write_denied");


        Assert.Equal(
            await ScalarLongAsync(connection, transaction, "SELECT count(*) FROM stores WHERE status = 'active'"),
            await ScalarLongAsync(connection, transaction, "SELECT count(*) FROM stores"));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction, "SELECT count(*) FROM store_memberships"));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM user_sessions WHERE token_hash = @hash", ("hash", new string('a', 64))));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_domains WHERE hostname = @hostname", ("hostname", verifiedHost)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_domains WHERE hostname = @hostname", ("hostname", pendingHost)));

        var resolverOptions = new DbContextOptionsBuilder<MatjariDbContext>().UseNpgsql(connection).Options;
        await using (var resolverContext = new MatjariDbContext(resolverOptions, new TenantContext()))
        {
            await resolverContext.Database.UseTransactionAsync(transaction);
            var resolver = new StoreHostResolver(resolverContext);
            Assert.Equal(storeB, await resolver.ResolveStoreIdAsync(verifiedHost));
            Assert.Null(await resolver.ResolveStoreIdAsync(pendingHost));
            Assert.Null(await resolver.ResolveStoreIdAsync("bad..hostname"));
        }

        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeA.ToString()));

        Assert.Equal(1L, await ScalarLongAsync(connection, transaction, "SELECT count(*) FROM stores"));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction, "SELECT count(*) FROM store_memberships"));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM roles WHERE store_id = @store", ("store", storeB)));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_ownerships WHERE store_id = @store", ("store", storeA)));

        await ExecuteAsync(connection, transaction,
            "INSERT INTO store_onboarding_steps (store_id, step_key, sort_order, status, is_required, updated_at) VALUES (@store, 'activity', 1, 'pending', true, now())",
            ("store", storeA));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeB.ToString()));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_onboarding_steps WHERE store_id = @store", ("store", storeA)));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeA.ToString()));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_onboarding_steps WHERE store_id = @store", ("store", storeA)));

        var productId = Guid.NewGuid();
        await ExecuteAsync(connection, transaction,
            "INSERT INTO products (store_id, id, slug, name, price, currency, attributes, status, created_at, updated_at) VALUES (@store, @id, 'rls-product', 'RLS Product', 10.00, 'YER', '{}'::jsonb, 'active', now(), now())",
            ("store", storeA), ("id", productId));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeB.ToString()));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM products WHERE store_id = @store", ("store", storeA)));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeA.ToString()));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM products WHERE id = @id", ("id", productId)));

        await ExecuteAsync(connection, transaction, "SAVEPOINT cross_tenant_product_write");
        var productRlsException = await Assert.ThrowsAsync<PostgresException>(() =>
            ExecuteAsync(connection, transaction,
                "INSERT INTO products (store_id, id, slug, name, price, currency, attributes, status, created_at, updated_at) VALUES (@store, @id, 'foreign-product', 'Foreign Product', 10.00, 'YER', '{}'::jsonb, 'active', now(), now())",
                ("store", storeB), ("id", Guid.NewGuid())));
        Assert.Equal("42501", productRlsException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT cross_tenant_product_write");

        var contactMethodId = Guid.NewGuid();
        await ExecuteAsync(connection, transaction,
            "INSERT INTO store_contact_methods (store_id, id, method_type, label, value, sort_order, is_primary, is_active, created_at, updated_at) VALUES (@store, @id, 'phone', 'Support', '+967777123456', 0, true, true, now(), now())",
            ("store", storeA), ("id", contactMethodId));
        var deliveryRegionId = Guid.NewGuid();
        await ExecuteAsync(connection, transaction,
            "INSERT INTO store_delivery_regions (store_id, id, region_key, name, fee, currency, min_days, max_days, is_active, created_at, updated_at) VALUES (@store, @id, 'taiz-city', 'Taiz City', 500.00, 'YER', 1, 3, true, now(), now())",
            ("store", storeA), ("id", deliveryRegionId));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeB.ToString()));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_contact_methods WHERE store_id = @store", ("store", storeA)));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_delivery_regions WHERE store_id = @store", ("store", storeA)));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeA.ToString()));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_contact_methods WHERE id = @id", ("id", contactMethodId)));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_delivery_regions WHERE id = @id", ("id", deliveryRegionId)));

        var previewId = Guid.NewGuid();
        var previewFingerprint = new string('a', 64);
        await ExecuteAsync(connection, transaction,
            "INSERT INTO store_preview_sessions (store_id, id, configuration_fingerprint, created_at, expires_at) VALUES (@store, @id, @fingerprint, now(), now() + interval '24 hours')",
            ("store", storeA), ("id", previewId), ("fingerprint", previewFingerprint));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeB.ToString()));
        Assert.Equal(0L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_preview_sessions WHERE store_id = @store", ("store", storeA)));
        await ExecuteAsync(connection, transaction,
            "SELECT set_config('app.current_tenant_id', @tenant, true)",
            ("tenant", storeA.ToString()));
        Assert.Equal(1L, await ScalarLongAsync(connection, transaction,
            "SELECT count(*) FROM store_preview_sessions WHERE id = @id", ("id", previewId)));

        await ExecuteAsync(connection, transaction, "SAVEPOINT cross_tenant_write");
        var rlsException = await Assert.ThrowsAsync<PostgresException>(() =>
            ExecuteAsync(connection, transaction,
                "INSERT INTO store_memberships (id, store_id, user_id, status, created_at) VALUES (@id, @store, @user, 'active', now())",
                ("id", Guid.NewGuid()), ("store", storeB), ("user", userC)));
        Assert.Equal("42501", rlsException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT cross_tenant_write");

        await ExecuteAsync(connection, transaction, "SAVEPOINT cross_store_role_assignment");
        var foreignKeyException = await Assert.ThrowsAsync<PostgresException>(() =>
            ExecuteAsync(connection, transaction,
                "INSERT INTO membership_roles (store_id, membership_id, role_id) VALUES (@store, @membership, @role)",
                ("store", storeA), ("membership", membershipA), ("role", roleB)));
        Assert.Equal("23503", foreignKeyException.SqlState);
        await ExecuteAsync(connection, transaction, "ROLLBACK TO SAVEPOINT cross_store_role_assignment");

        await transaction.CommitAsync();
        await connection.CloseAsync();

        var accessTenant = new TenantContext();
        await using (var accessContext = new MatjariDbContext(options, accessTenant))
        {
            var transactionExecutor = new TenantTransactionExecutor(accessContext, accessTenant);
            var accessExecutor = new StoreAccessExecutor(accessContext, accessTenant, transactionExecutor);
            Assert.True(await accessExecutor.HasPermissionAsync(userA, storeA, "store.read"));
            Assert.True(await accessExecutor.HasPermissionAsync(userB, storeB, "store.read"));
            Assert.False(await accessExecutor.HasPermissionAsync(userA, storeB, "store.read"));
            Assert.False(await accessExecutor.HasPermissionAsync(userB, storeA, "store.read"));
            Assert.False(await accessExecutor.HasPermissionAsync(userC, storeB, "store.read"));

            var storeName = await accessExecutor.ExecuteAsync(
                userB, storeB, "store.read",
                (db, ct) => db.Stores.AsNoTracking().Select(store => store.Name).SingleAsync(ct));
            Assert.Equal("RLS test store", storeName);

            await Assert.ThrowsAsync<StoreAccessDeniedException>(() => accessExecutor.ExecuteAsync(
                userA, storeB, "store.read",
                (db, ct) => db.Stores.CountAsync(ct)));

            var creationExecutor = new StoreCreationExecutor(accessContext, accessTenant, transactionExecutor);
            var createdStore = await creationExecutor.CreateAsync(userD, "onboarded-shop", "Onboarded Shop", "YER", "ar-YE");
            Assert.Equal("draft", createdStore.Status);
            Assert.True(await accessExecutor.HasPermissionAsync(userD, createdStore.Id, "store.read"));
            var createdAudit = await accessExecutor.ExecuteAsync(userD, createdStore.Id, "store.read", (db, ct) => db.AuditEvents.AsNoTracking().SingleAsync(x => x.Action == "store.created", ct));
            Assert.Equal(userD, createdAudit.ActorUserId);
            Assert.Equal(createdStore.Id, createdAudit.StoreId);
            Assert.Equal(createdStore.Id, createdAudit.ResourceId);
            createdAuditId = createdAudit.Id;
            var onboardingExecutor = new StoreOnboardingExecutor(accessExecutor);
            var onboarding = await onboardingExecutor.GetProgressAsync(userD, createdStore.Id);
            Assert.Equal(10, onboarding.TotalSteps);
            Assert.Equal(1, onboarding.CompletedSteps);
            Assert.Equal("completed", onboarding.Steps.Single(step => step.StepKey == "store_created").Status);
            // Required onboarding milestones must remain actionable and cannot be deferred.
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                onboardingExecutor.UpdateProgressAsync(userD, createdStore.Id, "activity", "deferred"));

            // Add an optional fixture step so this integration test still verifies that deferral
            // works for optional work without weakening the required-step guard.
            await accessExecutor.ExecuteAsync(userD, createdStore.Id, "store.manage", (db, ct) =>
            {
                db.StoreOnboardingSteps.Add(new Matjari.Domain.Identity.StoreOnboardingStep(
                    createdStore.Id, "optional_integration_note", 10, "pending", false, DateTimeOffset.UtcNow));
                return db.SaveChangesAsync(ct);
            });
            var deferredStep = await onboardingExecutor.UpdateProgressAsync(
                userD, createdStore.Id, "optional_integration_note", "deferred");
            Assert.Equal("deferred", deferredStep!.Status);
            var resumedProgress = await onboardingExecutor.GetProgressAsync(userD, createdStore.Id);
            Assert.Equal("deferred", resumedProgress.Steps.Single(step => step.StepKey == "optional_integration_note").Status);
            await Assert.ThrowsAsync<ArgumentException>(() =>
                onboardingExecutor.UpdateProgressAsync(userD, createdStore.Id, "activity", "completed"));
            await Assert.ThrowsAsync<StoreAccessDeniedException>(() =>
                onboardingExecutor.GetProgressAsync(userA, createdStore.Id));

            var activityExecutor = new StoreActivityExecutor(accessExecutor);
            var fashionActivityId = Guid.Parse("10000000-0000-4000-8000-000000000001");
            var selectedActivity = await activityExecutor.SetSelectionAsync(
                userD, createdStore.Id, fashionActivityId, "integration-test", "127.0.0.1", "MatjariIntegrationTest");
            Assert.NotNull(selectedActivity);
            Assert.Equal(fashionActivityId, selectedActivity!.ActivityCategoryId);
            Assert.Equal("fashion", selectedActivity.Key);
            var designExecutor = new StoreDesignExecutor(accessExecutor);
            var adaptiveDesign = await designExecutor.GetAsync(userD, createdStore.Id);
            Assert.NotNull(adaptiveDesign);
            Assert.Equal("master-default", adaptiveDesign!.TemplateKey);
            Assert.Equal("fashion", adaptiveDesign.ActivityProfileKey);
            Assert.Equal(1, adaptiveDesign.Version);
            Assert.Contains("fashion-hero", adaptiveDesign.TemplateDefinition
                .GetProperty("activityProfiles").GetProperty("fashion").GetProperty("sections")
                .EnumerateArray().Select(section => section.GetString()));
            var templateProgress = await onboardingExecutor.GetProgressAsync(userD, createdStore.Id);
            Assert.Equal("completed", templateProgress.Steps.Single(step => step.StepKey == "template").Status);
            await Assert.ThrowsAsync<StoreAccessDeniedException>(() =>
                designExecutor.GetAsync(userA, createdStore.Id));

            var restoredActivity = await activityExecutor.GetSelectionAsync(userD, createdStore.Id);
            Assert.Equal(fashionActivityId, restoredActivity!.ActivityCategoryId);
            var completedActivityProgress = await onboardingExecutor.GetProgressAsync(userD, createdStore.Id);
            Assert.Equal("completed", completedActivityProgress.Steps.Single(step => step.StepKey == "activity").Status);
            var activityAudit = await accessExecutor.ExecuteAsync(userD, createdStore.Id, "store.read",
                (db, ct) => db.AuditEvents.AsNoTracking().SingleAsync(item => item.Action == "store.activity_selected", ct));
            Assert.Equal(userD, activityAudit.ActorUserId);
            Assert.Equal(createdStore.Id, activityAudit.StoreId);
            var nestedActivityId = Guid.Parse("20000000-0000-4000-8000-000000000001");
            await Assert.ThrowsAsync<InvalidActivitySelectionException>(() =>
                activityExecutor.SetSelectionAsync(userD, createdStore.Id, nestedActivityId, null, null, null));
            await Assert.ThrowsAsync<StoreAccessDeniedException>(() =>
                activityExecutor.SetSelectionAsync(userA, createdStore.Id, fashionActivityId, null, null, null));

            var identityExecutor = new StoreIdentityExecutor(accessExecutor);
            var initialIdentity = await identityExecutor.GetAsync(userD, createdStore.Id);
            Assert.Equal("Onboarded Shop", initialIdentity!.Name);
            var updatedIdentity = await identityExecutor.UpdateAsync(
                userD, createdStore.Id, "Onboarded Shop Yemen", "متجر متخصص لخدمة العملاء في اليمن",
                "identity-integration-test", "127.0.0.1", "MatjariIntegrationTest");
            Assert.Equal("Onboarded Shop Yemen", updatedIdentity!.Name);
            Assert.Equal("متجر متخصص لخدمة العملاء في اليمن", updatedIdentity.Description);
            var restoredIdentity = await identityExecutor.GetAsync(userD, createdStore.Id);
            Assert.Equal(updatedIdentity.Name, restoredIdentity!.Name);
            var identityProgress = await onboardingExecutor.GetProgressAsync(userD, createdStore.Id);
            Assert.Equal("completed", identityProgress.Steps.Single(step => step.StepKey == "store_identity").Status);
            var identityAudit = await accessExecutor.ExecuteAsync(userD, createdStore.Id, "store.read",
                (db, ct) => db.AuditEvents.AsNoTracking().SingleAsync(item => item.Action == "store.identity_updated", ct));
            Assert.Equal(userD, identityAudit.ActorUserId);
            await Assert.ThrowsAsync<ArgumentException>(() =>
                identityExecutor.UpdateAsync(userD, createdStore.Id, "X", null, null, null, null));
            await Assert.ThrowsAsync<StoreAccessDeniedException>(() =>
                identityExecutor.UpdateAsync(userA, createdStore.Id, "Unauthorized", null, null, null, null));
        }

        await using (var auditConnection = new NpgsqlConnection(connectionString))
        {
            await auditConnection.OpenAsync();
            await using var auditTransaction = await auditConnection.BeginTransactionAsync();
            var auditStoreId = await ScalarGuidAsync(auditConnection, auditTransaction,
                "SELECT store_id FROM audit_events WHERE id = @id", ("id", createdAuditId));
            await ExecuteAsync(auditConnection, auditTransaction,
                "SELECT set_config('app.current_tenant_id', @tenant, true)", ("tenant", auditStoreId.ToString()));
            var appendOnlyException = await Assert.ThrowsAsync<PostgresException>(() =>
                ExecuteAsync(auditConnection, auditTransaction,
                    "UPDATE audit_events SET action = 'tampered' WHERE id = @id", ("id", createdAuditId)));
            Assert.Equal("55000", appendOnlyException.SqlState);
            await auditTransaction.RollbackAsync();
        }

        await using (var duplicateOwnerContext = new MatjariDbContext(options, new TenantContext()))
        {
            var tenant = new TenantContext();
            var executor = new StoreCreationExecutor(
                duplicateOwnerContext, tenant, new TenantTransactionExecutor(duplicateOwnerContext, tenant));
            await Assert.ThrowsAsync<DbUpdateException>(() =>
                executor.CreateAsync(userD, "second-shop", "Second Shop", "YER", "ar-YE"));
        }

        await using (var firstSlugContext = new MatjariDbContext(options, new TenantContext()))
        {
            var tenant = new TenantContext();
            var executor = new StoreCreationExecutor(
                firstSlugContext, tenant, new TenantTransactionExecutor(firstSlugContext, tenant));
            await executor.CreateAsync(userE, "shared-slug", "Shared Slug One", "YER", "ar-YE");
        }

        await using (var duplicateSlugContext = new MatjariDbContext(options, new TenantContext()))
        {
            var tenant = new TenantContext();
            var executor = new StoreCreationExecutor(
                duplicateSlugContext, tenant, new TenantTransactionExecutor(duplicateSlugContext, tenant));
            await Assert.ThrowsAsync<DbUpdateException>(() =>
                executor.CreateAsync(userF, "shared-slug", "Shared Slug Two", "YER", "ar-YE"));
        }

        await using (var inactiveUserContext = new MatjariDbContext(options, new TenantContext()))
        {
            var tenant = new TenantContext();
            var executor = new StoreCreationExecutor(
                inactiveUserContext, tenant, new TenantTransactionExecutor(inactiveUserContext, tenant));
            await Assert.ThrowsAsync<StoreCreationDeniedException>(() =>
                executor.CreateAsync(userG, "inactive-user-shop", "Inactive User Shop", "YER", "ar-YE"));
        }

        await using (var verifyContext = new MatjariDbContext(options, new TenantContext()))
        {
            Assert.False(await verifyContext.Stores.IgnoreQueryFilters().AnyAsync(store => store.Slug == "second-shop"));
            Assert.Equal(1, await verifyContext.Stores.IgnoreQueryFilters().CountAsync(store => store.Slug == "shared-slug"));
            Assert.False(await verifyContext.Stores.IgnoreQueryFilters().AnyAsync(store => store.Slug == "inactive-user-shop"));
        }

        // Exercise rollback without deleting the shared application role, then reapply the full chain.
        await using var rollbackContext = new MatjariDbContext(options, new TenantContext());
        await rollbackContext.Database.MigrateAsync("0");
        await using (var roleConnection = new NpgsqlConnection(connectionString))
        {
            await roleConnection.OpenAsync();
            Assert.Equal(1L, await ScalarLongAsync(roleConnection, null,
                "SELECT count(*) FROM pg_roles WHERE rolname = 'matjari_app' AND rolsuper = false AND rolbypassrls = false AND rolcanlogin = false"));
        }
        await rollbackContext.Database.MigrateAsync();
    }

    private static Task InsertStoreAsync(NpgsqlConnection connection, Guid storeId) =>
        ExecuteAsync(connection, null,
            "INSERT INTO stores (id, slug, name, status, default_currency, default_locale, created_at) VALUES (@id, @slug, 'RLS test store', 'active', 'YER', 'ar-YE', now())",
            ("id", storeId), ("slug", $"store-{storeId:N}"));

    private static Task InsertMembershipAsync(NpgsqlConnection connection, Guid id, Guid storeId, Guid userId, string status = "active") =>
        ExecuteAsync(connection, null,
            "INSERT INTO store_memberships (id, store_id, user_id, status, created_at) VALUES (@id, @store, @user, @status, now())",
            ("id", id), ("store", storeId), ("user", userId), ("status", status));

    private static Task InsertMembershipRoleAsync(NpgsqlConnection connection, Guid storeId, Guid membershipId, Guid roleId) =>
        ExecuteAsync(connection, null,
            "INSERT INTO membership_roles (store_id, membership_id, role_id) VALUES (@store, @membership, @role)",
            ("store", storeId), ("membership", membershipId), ("role", roleId));

    private static async Task<Guid> GetPermissionIdAsync(NpgsqlConnection connection, string key)
    {
        await using var command = new NpgsqlCommand("SELECT id FROM permissions WHERE key = @key", connection);
        command.Parameters.AddWithValue("key", key);
        var value = await command.ExecuteScalarAsync();
        return value is Guid id ? id : throw new InvalidOperationException($"Required permission '{key}' was not seeded.");
    }

    private static Task InsertRolePermissionAsync(NpgsqlConnection connection, Guid storeId, Guid roleId, Guid permissionId) =>
        ExecuteAsync(connection, null,
            "INSERT INTO role_permissions (store_id, role_id, permission_id) VALUES (@store, @role, @permission)",
            ("store", storeId), ("role", roleId), ("permission", permissionId));

    private static Task InsertRoleAsync(NpgsqlConnection connection, Guid id, Guid storeId) =>
        ExecuteAsync(connection, null,
            "INSERT INTO roles (id, store_id, key, name, scope, created_at) VALUES (@id, @store, 'manager', 'Manager', 'store', now())",
            ("id", id), ("store", storeId));

    private static Task InsertDomainAsync(NpgsqlConnection connection, Guid id, Guid storeId, string hostname, string status) =>
        ExecuteAsync(connection, null,
            "INSERT INTO store_domains (id, store_id, hostname, verification_status, ssl_status, created_at) VALUES (@id, @store, @hostname, @status, 'active', now())",
            ("id", id), ("store", storeId), ("hostname", hostname), ("status", status));

    private static async Task ExecuteAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string sql,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<Guid> ScalarGuidAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string sql,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        var result = await command.ExecuteScalarAsync();
        return result is Guid id ? id : throw new InvalidOperationException("Expected a UUID result.");
    }

    private static async Task<long> ScalarLongAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction? transaction,
        string sql,
        params (string Name, object Value)[] parameters)
    {
        await using var command = new NpgsqlCommand(sql, connection, transaction);
        foreach (var (name, value) in parameters)
        {
            command.Parameters.AddWithValue(name, value);
        }

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt64(result);
    }
}
