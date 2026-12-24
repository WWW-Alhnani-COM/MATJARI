using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

public sealed class StoreOnboardingExecutor(StoreAccessExecutor accessExecutor)
{
    public async Task<StoreOnboardingProgress> GetProgressAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default)
    {
        return await accessExecutor.ExecuteAsync(userId, storeId, "store.read",
            async (db, ct) =>
            {
                var steps = await db.StoreOnboardingSteps.AsNoTracking()
                    .OrderBy(step => step.SortOrder)
                    .Select(step => new StoreOnboardingStepView(
                        step.StepKey, step.SortOrder, step.Status, step.IsRequired, step.UpdatedAt, step.CompletedAt))
                    .ToListAsync(ct);
                var completed = steps.Count(step => step.Status == "completed");
                return new StoreOnboardingProgress(storeId, steps.Count, completed,
                    steps.Count == 0 ? 0 : (int)Math.Round(completed * 100d / steps.Count), steps);
            }, cancellationToken);
    }

    public async Task<StoreOnboardingStepView?> UpdateProgressAsync(
        Guid userId, Guid storeId, string stepKey, string status, CancellationToken cancellationToken = default)
    {
        if (status is not ("in_progress" or "deferred"))
            throw new ArgumentException("Only in_progress or deferred can be set by the merchant.", nameof(status));

        return await accessExecutor.ExecuteAsync(userId, storeId, "store.manage",
            async (db, ct) =>
            {
                var step = await db.StoreOnboardingSteps
                    .SingleOrDefaultAsync(item => item.StepKey == stepKey, ct);
                if (step is null) return null;
                step.SetProgress(status, DateTimeOffset.UtcNow);
                await db.SaveChangesAsync(ct);
                return new StoreOnboardingStepView(
                    step.StepKey, step.SortOrder, step.Status, step.IsRequired, step.UpdatedAt, step.CompletedAt);
            }, cancellationToken);
    }
}

public sealed record StoreOnboardingProgress(
    Guid StoreId, int TotalSteps, int CompletedSteps, int CompletionPercent,
    IReadOnlyList<StoreOnboardingStepView> Steps);

public sealed record StoreOnboardingStepView(
    string StepKey, int SortOrder, string Status, bool IsRequired,
    DateTimeOffset UpdatedAt, DateTimeOffset? CompletedAt);
