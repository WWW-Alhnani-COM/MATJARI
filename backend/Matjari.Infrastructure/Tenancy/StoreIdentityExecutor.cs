using System.Text.Json;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

public sealed class StoreIdentityExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<StoreIdentity?> GetAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            return await db.Stores.AsNoTracking()
                .Select(store => new StoreIdentity(store.Id, store.Name, store.Description))
                .SingleOrDefaultAsync(ct);
        }, cancellationToken);

    public Task<StoreIdentity?> UpdateAsync(
        Guid userId,
        Guid storeId,
        string name,
        string? description,
        string? correlationId,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var store = await db.Stores.SingleOrDefaultAsync(ct);
            if (store is null) return null;
            store.UpdateIdentity(name, description);

            var now = DateTimeOffset.UtcNow;
            var step = await db.StoreOnboardingSteps
                .SingleOrDefaultAsync(item => item.StepKey == "store_identity", ct);
            if (step is null)
                throw new InvalidOperationException("The store identity onboarding step is missing.");
            step.MarkCompleted(now);

            var metadata = JsonSerializer.Serialize(new { fields = new[] { "name", "description" } });
            db.AuditEvents.Add(new AuditEvent(
                Guid.NewGuid(), storeId, userId, "store.identity_updated", "store", storeId,
                now, correlationId, ipAddress, userAgent, metadata));

            await db.SaveChangesAsync(ct);
            return new StoreIdentity(store.Id, store.Name, store.Description);
        }, cancellationToken);

    public sealed record StoreIdentity(Guid StoreId, string Name, string? Description);
}
