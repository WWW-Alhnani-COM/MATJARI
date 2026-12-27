using Matjari.Infrastructure.Tenancy;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class StoreOnboardingDefaultsTests
{
    [Fact]
    public void ContactAndDeliveryAreOptionalWhileCoreLaunchStepsRemainRequired()
    {
        var steps = StoreOnboardingDefaults.Create(Guid.NewGuid(), DateTimeOffset.UtcNow)
            .ToDictionary(step => step.StepKey);

        Assert.False(steps["contact"].IsRequired);
        Assert.False(steps["delivery"].IsRequired);
        Assert.True(steps["activity"].IsRequired);
        Assert.True(steps["store_identity"].IsRequired);
        Assert.True(steps["template"].IsRequired);
        Assert.True(steps["visual_identity"].IsRequired);
        Assert.True(steps["first_product"].IsRequired);
        Assert.True(steps["preview"].IsRequired);
        Assert.True(steps["publish"].IsRequired);
    }
}
