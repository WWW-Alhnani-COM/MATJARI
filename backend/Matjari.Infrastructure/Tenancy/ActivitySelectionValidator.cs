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

        if (!selected.IsActive || !selected.IsSelectable || selected.Level is < 2 or > 3)
            return ActivitySelectionValidation.Invalid;

        var expectedParentLevel = (short)(selected.Level - 1);
        var parentId = selected.ParentId;
        while (parentId is Guid id)
        {
            if (!categories.TryGetValue(id, out var parent) || !parent.IsActive ||
                parent.Level != expectedParentLevel)
                return ActivitySelectionValidation.Invalid;

            expectedParentLevel--;
            parentId = parent.ParentId;
        }

        return expectedParentLevel == 0
            ? ActivitySelectionValidation.Valid
            : ActivitySelectionValidation.Invalid;
    }
}
