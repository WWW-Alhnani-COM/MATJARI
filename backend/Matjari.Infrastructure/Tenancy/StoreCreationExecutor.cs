using Matjari.Application.Tenancy;
using Matjari.Domain.Identity;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Matjari.Infrastructure.Tenancy;
/// <summary>Creates a draft store and its primary ownership atomically under the new store's RLS context.</summary>
public sealed class StoreCreationExecutor(
    MatjariDbContext dbContext,
    ITenantContextAccessor tenantContext,
    TenantTransactionExecutor transactionExecutor)
{
    public async Task<Store> CreateAsync(
        Guid userId,
        string slug,
        string name,
        string defaultCurrency,
        string defaultLocale,
        string? correlationId = null,
        string? ipAddress = null,
        string? userAgent = null,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty) throw new ArgumentException("User identifier is required.", nameof(userId));
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultCurrency);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultLocale);

        var storeId = Guid.NewGuid();
        var now = DateTimeOffset.UtcNow;
        tenantContext.SetTenant(storeId);
        try
        {
            return await transactionExecutor.ExecuteAsync(async ct =>
            {
                var activeUser = await dbContext.Users.AsNoTracking()
                    .AnyAsync(user => user.Id == userId && user.Status == "active", ct);
                if (!activeUser) throw new StoreCreationDeniedException();

                var store = new Store(storeId, slug, name, "draft", defaultCurrency, defaultLocale, now);
                var ownership = new StoreOwnership(storeId, userId, "primary", now);
                dbContext.Stores.Add(store);
                dbContext.StoreOwnerships.Add(ownership);
                var audit = new AuditEvent(Guid.NewGuid(), storeId, userId, "store.created", "store", storeId, now,
                    correlationId, ipAddress, userAgent,
                    System.Text.Json.JsonSerializer.Serialize(new { slug, status = "draft" }));
                dbContext.AuditEvents.Add(audit);
                dbContext.StoreOnboardingSteps.AddRange(StoreOnboardingDefaults.Create(storeId, now));
                await dbContext.SaveChangesAsync(ct);
                return store;
            }, cancellationToken);
        }
        finally
        {
            tenantContext.Clear();
        }
    }
}
