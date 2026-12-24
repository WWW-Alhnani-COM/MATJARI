using Matjari.Domain.Catalog;

namespace Matjari.Infrastructure.Tenancy;

public static class ActivitySelectionValidator
{
    public static ActivitySelectionResult Validate(
        IReadOnlyDictionary<Guid, ActivityCategory> categories, Guid activityCategoryId)
    {
        if (activityCategoryId == Guid.Empty || !categories.TryGetValue(activityCategoryId, out var selected))
            return ActivitySelectionResult.NotFound;

        if (!selected.IsActive || !selected.IsSelectable || selected.Level is < 2 or > 3)
            return ActivitySelectionResult.Invalid;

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

        return expectedParentLevel == 0
            ? ActivitySelectionResult.Valid
            : ActivitySelectionResult.Invalid;
    }
}
