using Matjari.Domain.Catalog;
using Matjari.Infrastructure.Tenancy;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class ActivitySelectionValidatorTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-24T00:00:00Z");

    [Fact]
    public void AcceptsActiveRootActivityEvenWhenLegacySelectableFlagIsFalse()
    {
        var root = Category(1, null, 1, true, false);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root };

        Assert.Equal(ActivitySelectionValidation.Valid, ActivitySelectionValidator.Validate(categories, root.Id));
    }

    [Fact]
    public void RejectsNestedActivityEvenWhenSelectable()
    {
        var root = Category(1, null, 1, true, false);
        var child = Category(2, root.Id, 2, true, true);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root, [child.Id] = child };

        Assert.Equal(ActivitySelectionValidation.Invalid, ActivitySelectionValidator.Validate(categories, child.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RejectsInactiveRootActivity(bool selectable)
    {
        var root = Category(1, null, 1, false, selectable);
        var categories = new Dictionary<Guid, ActivityCategory> { [root.Id] = root };

        Assert.Equal(ActivitySelectionValidation.Invalid, ActivitySelectionValidator.Validate(categories, root.Id));
    }

    [Fact]
    public void RejectsRootWithParentReference()
    {
        var parent = Category(1, null, 1, true, false);
        var malformedRoot = Category(2, parent.Id, 1, true, false);
        var categories = new Dictionary<Guid, ActivityCategory> { [parent.Id] = parent, [malformedRoot.Id] = malformedRoot };

        Assert.Equal(ActivitySelectionValidation.Invalid, ActivitySelectionValidator.Validate(categories, malformedRoot.Id));
    }

    [Fact]
    public void ReturnsNotFoundForUnknownCategory()
    {
        Assert.Equal(ActivitySelectionValidation.NotFound,
            ActivitySelectionValidator.Validate(new Dictionary<Guid, ActivityCategory>(), Guid.NewGuid()));
    }

    private static ActivityCategory Category(int id, Guid? parentId, short level, bool active, bool selectable) =>
        new(Guid.Parse($"10000000-0000-4000-8000-{id.ToString().PadLeft(12, '0')}"),
            parentId, $"category-{id}", level, $"نشاط {id}", $"Activity {id}",
            null, null, active, selectable, id, Now);
}
