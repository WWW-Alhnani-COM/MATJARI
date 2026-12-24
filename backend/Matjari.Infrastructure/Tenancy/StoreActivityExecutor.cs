using System.Text.Json;
using Matjari.Domain.Identity;
using Matjari.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

public sealed class StoreActivityExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<StoreActivitySelection?> GetSelectionAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var activityId = await db.Stores.AsNoTracking()
                .Select(store => store.ActivityCategoryId)
                .SingleAsync(ct);
            if (activityId is null) return null;
            var category = await db.ActivityCategories.AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == activityId.Value, ct);
            return category is null ? null : ToSelection(category);
        }, cancellationToken);

    public Task<StoreActivitySelection?> SetSelectionAsync(
        Guid userId,
        Guid storeId,
        Guid activityCategoryId,
        string? correlationId,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var category = await db.ActivityCategories.AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == activityCategoryId, ct);
            if (category is null || !category.IsActive || !category.IsSelectable)
                throw new InvalidActivitySelectionException();

            var profileKey = category.Key;
            var parentId = category.ParentId;
            while (parentId is not null)
            {
                var parent = await db.ActivityCategories.AsNoTracking()
                    .SingleOrDefaultAsync(item => item.Id == parentId.Value, ct);
                if (parent is null || !parent.IsActive)
                    throw new InvalidActivitySelectionException();
                profileKey = parent.Key;
                parentId = parent.ParentId;
            }

            var store = await db.Stores.SingleOrDefaultAsync(ct);
            if (store is null) return null;
            store.SetActivityCategory(category.Id);

            var now = DateTimeOffset.UtcNow;
            var activityStep = await db.StoreOnboardingSteps
                .SingleOrDefaultAsync(step => step.StepKey == "activity", ct);
            if (activityStep is null)
                throw new InvalidOperationException("The activity onboarding step is missing.");
            activityStep.MarkCompleted(now);

            var masterTemplate = await db.StoreTemplates.AsNoTracking()
                .SingleOrDefaultAsync(template => template.Key == "master-default" && template.IsMaster && template.IsActive, ct);
            if (masterTemplate is null)
                throw new InvalidOperationException("The active master template is not configured.");

            var storeDesign = await db.StoreDesigns
                .SingleOrDefaultAsync(design => design.StoreId == storeId, ct);
            if (storeDesign is null)
                db.StoreDesigns.Add(new StoreDesign(
                    storeId, masterTemplate.Id, profileKey, "{\"overrides\":{}}", 1, now));
            else
                storeDesign.SetProfile(masterTemplate.Id, profileKey, now);

            var templateStep = await db.StoreOnboardingSteps
                .SingleOrDefaultAsync(step => step.StepKey == "template", ct);
            if (templateStep is null)
                throw new InvalidOperationException("The template onboarding step is missing.");
            templateStep.MarkCompleted(now);

            var metadata = JsonSerializer.Serialize(new
            {
                activityCategoryId = category.Id,
                activityKey = category.Key,
                activityLevel = category.Level,
                activityProfileKey = profileKey,
                templateKey = masterTemplate.Key
            });
            db.AuditEvents.Add(new AuditEvent(
                Guid.NewGuid(), storeId, userId, "store.activity_selected", "store", storeId,
                now, correlationId, ipAddress, userAgent, metadata));

            await db.SaveChangesAsync(ct);
            return ToSelection(category);
        }, cancellationToken);

    private static StoreActivitySelection ToSelection(ActivityCategory category) =>
        new(category.Id, category.Key, category.Level, category.NameAr, category.NameEn, category.IsActive);

    public sealed record StoreActivitySelection(
        Guid ActivityCategoryId, string Key, short Level, string NameAr, string NameEn, bool IsActive);
}

public sealed class InvalidActivitySelectionException()
    : Exception("The selected activity is unavailable or cannot be selected.");
