using System.Text.Json;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>Tenant-safe persistence operations for customer contact channels and merchant delivery regions.</summary>
public sealed class StoreSetupExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<IReadOnlyList<StoreContactMethodView>> ListContactMethodsAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var rows = await db.StoreContactMethods.AsNoTracking()
                .OrderByDescending(item => item.IsPrimary).ThenBy(item => item.SortOrder)
                .ThenBy(item => item.CreatedAt).ToListAsync(ct);
            return (IReadOnlyList<StoreContactMethodView>)rows.Select(ToView).ToList();
        }, cancellationToken);

    public Task<StoreContactMethodView> CreateContactMethodAsync(
        Guid userId, Guid storeId, string methodType, string label, string value,
        int sortOrder, bool isPrimary, string? correlationId, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var now = DateTimeOffset.UtcNow;
            var method = StoreContactMethod.Create(Guid.NewGuid(), storeId, methodType,
                label, value, sortOrder, isPrimary, now);
            db.StoreContactMethods.Add(method);
            await CompleteStepAsync(db, "contact", now, ct);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.contact_method_created",
                method.Id, "contact_method", now, correlationId, ipAddress, userAgent,
                new { method.MethodType, method.IsPrimary }));
            await db.SaveChangesAsync(ct);
            return ToView(method);
        }, cancellationToken);

    public Task<StoreContactMethodView?> UpdateContactMethodAsync(
        Guid userId, Guid storeId, Guid methodId, string label, string value,
        int sortOrder, bool isPrimary, string? correlationId, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var method = await db.StoreContactMethods.SingleOrDefaultAsync(item => item.Id == methodId, ct);
            if (method is null) return null;
            var now = DateTimeOffset.UtcNow;
            method.Update(label, value, sortOrder, isPrimary, now);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.contact_method_updated",
                method.Id, "contact_method", now, correlationId, ipAddress, userAgent,
                new { method.MethodType, method.IsPrimary }));
            await db.SaveChangesAsync(ct);
            return ToView(method);
        }, cancellationToken);

    public Task<bool> DeactivateContactMethodAsync(
        Guid userId, Guid storeId, Guid methodId, string? correlationId,
        string? ipAddress, string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var method = await db.StoreContactMethods.SingleOrDefaultAsync(item => item.Id == methodId, ct);
            if (method is null) return false;
            var now = DateTimeOffset.UtcNow;
            method.Deactivate(now);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.contact_method_deactivated",
                method.Id, "contact_method", now, correlationId, ipAddress, userAgent,
                new { method.MethodType }));
            await db.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

    public Task<IReadOnlyList<StoreDeliveryRegionView>> ListDeliveryRegionsAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var rows = await db.StoreDeliveryRegions.AsNoTracking()
                .OrderBy(item => item.Name).ToListAsync(ct);
            return (IReadOnlyList<StoreDeliveryRegionView>)rows.Select(ToView).ToList();
        }, cancellationToken);

    public Task<StoreDeliveryRegionView> CreateDeliveryRegionAsync(
        Guid userId, Guid storeId, string regionKey, string name, decimal fee,
        string? currency, short minDays, short maxDays, string? correlationId,
        string? ipAddress, string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var defaultCurrency = await db.Stores.AsNoTracking()
                .Select(store => store.DefaultCurrency).SingleAsync(ct);
            var now = DateTimeOffset.UtcNow;
            var region = StoreDeliveryRegion.Create(Guid.NewGuid(), storeId, regionKey,
                name, fee, string.IsNullOrWhiteSpace(currency) ? defaultCurrency : currency,
                minDays, maxDays, now);
            db.StoreDeliveryRegions.Add(region);
            await CompleteStepAsync(db, "delivery", now, ct);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.delivery_region_created",
                region.Id, "delivery_region", now, correlationId, ipAddress, userAgent,
                new { region.RegionKey, region.Fee, region.Currency }));
            await db.SaveChangesAsync(ct);
            return ToView(region);
        }, cancellationToken);

    public Task<StoreDeliveryRegionView?> UpdateDeliveryRegionAsync(
        Guid userId, Guid storeId, Guid regionId, string regionKey, string name,
        decimal fee, string? currency, short minDays, short maxDays,
        string? correlationId, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var region = await db.StoreDeliveryRegions.SingleOrDefaultAsync(item => item.Id == regionId, ct);
            if (region is null) return null;
            var defaultCurrency = await db.Stores.AsNoTracking()
                .Select(store => store.DefaultCurrency).SingleAsync(ct);
            var now = DateTimeOffset.UtcNow;
            region.Update(regionKey, name, fee,
                string.IsNullOrWhiteSpace(currency) ? defaultCurrency : currency,
                minDays, maxDays, now);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.delivery_region_updated",
                region.Id, "delivery_region", now, correlationId, ipAddress, userAgent,
                new { region.RegionKey, region.Fee, region.Currency }));
            await db.SaveChangesAsync(ct);
            return ToView(region);
        }, cancellationToken);

    public Task<bool> DeactivateDeliveryRegionAsync(
        Guid userId, Guid storeId, Guid regionId, string? correlationId,
        string? ipAddress, string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var region = await db.StoreDeliveryRegions.SingleOrDefaultAsync(item => item.Id == regionId, ct);
            if (region is null) return false;
            var now = DateTimeOffset.UtcNow;
            region.Deactivate(now);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "store.delivery_region_deactivated",
                region.Id, "delivery_region", now, correlationId, ipAddress, userAgent,
                new { region.RegionKey }));
            await db.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

    private static async Task CompleteStepAsync(
        Matjari.Infrastructure.Persistence.MatjariDbContext db,
        string stepKey, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var step = await db.StoreOnboardingSteps.SingleOrDefaultAsync(item => item.StepKey == stepKey, cancellationToken);
        if (step is null) throw new InvalidOperationException($"The {stepKey} onboarding step is missing.");
        step.MarkCompleted(now);
    }

    private static AuditEvent CreateAudit(
        Guid userId, Guid storeId, string action, Guid resourceId, string resourceType,
        DateTimeOffset now, string? correlationId, string? ipAddress, string? userAgent, object metadata) =>
        new(Guid.NewGuid(), storeId, userId, action, resourceType, resourceId, now,
            correlationId, ipAddress, userAgent, JsonSerializer.Serialize(metadata));

    private static StoreContactMethodView ToView(StoreContactMethod item) =>
        new(item.Id, item.MethodType, item.Label, item.Value, item.SortOrder,
            item.IsPrimary, item.IsActive, item.CreatedAt, item.UpdatedAt);

    private static StoreDeliveryRegionView ToView(StoreDeliveryRegion item) =>
        new(item.Id, item.RegionKey, item.Name, item.Fee, item.Currency,
            item.MinDays, item.MaxDays, item.IsActive, item.CreatedAt, item.UpdatedAt);
}

public sealed record StoreContactMethodView(
    Guid ContactMethodId, string MethodType, string Label, string Value, int SortOrder,
    bool IsPrimary, bool IsActive, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);

public sealed record StoreDeliveryRegionView(
    Guid DeliveryRegionId, string RegionKey, string Name, decimal Fee, string Currency,
    short MinDays, short MaxDays, bool IsActive, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
