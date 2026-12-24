using Matjari.Domain.Catalog;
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

    public async Task<ActivitySelectionResult> SaveActivitySelectionAsync(
        Guid userId, Guid storeId, Guid activityCategoryId, CancellationToken cancellationToken = default)
    {
        if (activityCategoryId == Guid.Empty) return ActivitySelectionResult.Invalid;

        return await accessExecutor.ExecuteAsync(userId, storeId, "store.manage",
            async (db, ct) =>
            {
                var categories = await db.ActivityCategories.AsNoTracking()
                    .ToDictionaryAsync(item => item.Id, ct);
                if (!categories.TryGetValue(activityCategoryId, out var selected))
                    return ActivitySelectionResult.NotFound;

                if (!selected.IsActive || !selected.IsSelectable)
                    return ActivitySelectionResult.Invalid;

                if (selected.Level is < 2 or > 3) return ActivitySelectionResult.Invalid;
                var expectedParentLevel = (short)(selected.Level - 1);
                var parentId = selected.ParentId;
                while (parentId is Guid id)
                {
                    if (!categories.TryGetValue(id, out var parent) || !parent.IsActive ||
                        parent.Level != expectedParentLevel)
                        return ActivitySelectionResult.Invalid;
                    expectedParentLevel--;
                    parentId = parent.ParentId;
                }
                if (expectedParentLevel != 0) return ActivitySelectionResult.Invalid;

                var selection = await db.StoreActivitySelections
                    .SingleOrDefaultAsync(item => item.StoreId == storeId, ct);
                if (selection is null)
                    db.StoreActivitySelections.Add(new StoreActivitySelection(storeId, selected.Id, DateTimeOffset.UtcNow));
                else
                    selection.ChangeActivity(selected.Id, DateTimeOffset.UtcNow);

                var step = await db.StoreOnboardingSteps
                    .SingleOrDefaultAsync(item => item.StepKey == "activity", ct);
                if (step is null) return ActivitySelectionResult.Invalid;
                step.MarkCompleted(DateTimeOffset.UtcNow);
                await db.SaveChangesAsync(ct);
                return ActivitySelectionResult.Saved;
            }, cancellationToken);
    }

    public async Task<SelectedActivityView?> GetActivitySelectionAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default)
    {
        return await accessExecutor.ExecuteAsync(userId, storeId, "store.read",
            async (db, ct) => await (
                from selection in db.StoreActivitySelections.AsNoTracking()
                join category in db.ActivityCategories.AsNoTracking()
                    on selection.ActivityCategoryId equals category.Id
                select new SelectedActivityView(category.Id, category.ParentId, category.Key,
                    category.Level, category.NameAr, category.NameEn, selection.SelectedAt)
            ).SingleOrDefaultAsync(ct), cancellationToken);
    }
}

public enum ActivitySelectionResult { Saved, NotFound, Invalid }
public sealed record SelectedActivityView(
    Guid Id, Guid? ParentId, string Key, short Level, string NameAr, string NameEn, DateTimeOffset SelectedAt);

public sealed record StoreOnboardingProgress(
    Guid StoreId, int TotalSteps, int CompletedSteps, int CompletionPercent,
    IReadOnlyList<StoreOnboardingStepView> Steps);

public sealed record StoreOnboardingStepView(
    string StepKey, int SortOrder, string Status, bool IsRequired,
    DateTimeOffset UpdatedAt, DateTimeOffset? CompletedAt);
