using Matjari.Domain.Catalog;
using Matjari.Infrastructure.Tenancy;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class ActivitySelectionValidatorTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-24T00:00:00Z");

    [Fact]
    public void AcceptsSelectableSecondLevelActivityWithActiveRoot()
    {
        var root = Category(1, null, 1, active: true, selectable: false);
        var child = Category(2, root.Id, 2, active: true, selectable: true);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root, [child.Id] = child };

        Assert.Equal(ActivitySelectionResult.Valid, ActivitySelectionValidator.Validate(categories, child.Id));
    }

    [Fact]
    public void AcceptsSelectableThirdLevelActivityWithCompleteActiveHierarchy()
    {
        var root = Category(1, null, 1, active: true, selectable: false);
        var child = Category(2, root.Id, 2, active: true, selectable: false);
        var specialty = Category(3, child.Id, 3, active: true, selectable: true);
        var categories = new Dictionary<Guid, ActivityCategory>
        {
            [root.Id] = root, [child.Id] = child, [specialty.Id] = specialty
        };

        Assert.Equal(ActivitySelectionResult.Valid, ActivitySelectionValidator.Validate(categories, specialty.Id));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void RejectsInactiveOrNonSelectableActivity(bool active, bool selectable)
    {
        var root = Category(1, null, 1, active: true, selectable: false);
        var child = Category(2, root.Id, 2, active, selectable);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root, [child.Id] = child };

        Assert.Equal(ActivitySelectionResult.Invalid, ActivitySelectionValidator.Validate(categories, child.Id));
    }

    [Fact]
    public void RejectsActivityWithInactiveAncestor()
    {
        var root = Category(1, null, 1, active: false, selectable: false);
        var child = Category(2, root.Id, 2, active: true, selectable: true);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root, [child.Id] = child };

        Assert.Equal(ActivitySelectionResult.Invalid, ActivitySelectionValidator.Validate(categories, child.Id));
    }

    [Fact]
    public void RejectsActivityWithWrongParentLevel()
    {
        var root = Category(1, null, 1, active: true, selectable: false);
        var child = Category(2, root.Id, 3, active: true, selectable: true);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root, [child.Id] = child };

        Assert.Equal(ActivitySelectionResult.Invalid, ActivitySelectionValidator.Validate(categories, child.Id));
    }

    [Fact]
    public void ReturnsNotFoundForUnknownCategory()
    {
        Assert.Equal(ActivitySelectionResult.NotFound,
            ActivitySelectionValidator.Validate(new Dictionary<Guid, ActivityCategory>(), Guid.NewGuid()));
    }

    private static ActivityCategory Category(int id, Guid? parentId, short level, bool active, bool selectable) =>
        new(Guid.Parse($"10000000-0000-4000-8000-{id.ToString().PadLeft(12, '0')}"),
            parentId, $"category-{id}", level, $"نشاط {id}", $"Activity {id}",
            null, null, active, selectable, id, Now);
}
