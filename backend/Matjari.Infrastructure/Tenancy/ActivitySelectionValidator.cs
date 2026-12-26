using Matjari.Domain.Catalog;

namespace Matjari.Infrastructure.Tenancy;

public enum ActivitySelectionValidation
{
    Valid,
    NotFound,
    Invalid
}

public static class ActivitySelectionValidator
{
    public static ActivitySelectionValidation Validate(
        IReadOnlyDictionary<Guid, ActivityCategory> categories, Guid activityCategoryId)
    {
        if (activityCategoryId == Guid.Empty || !categories.TryGetValue(activityCategoryId, out var selected))
            return ActivitySelectionValidation.NotFound;

        if (!selected.IsActive || selected.Level != 1 || selected.ParentId is not null)
            return ActivitySelectionValidation.Invalid;

        // Merchant activity selection intentionally stops at the top-level taxonomy.
        // Root rows may remain non-selectable for legacy nested-taxonomy consumers.
        return ActivitySelectionValidation.Valid;
    }
}
