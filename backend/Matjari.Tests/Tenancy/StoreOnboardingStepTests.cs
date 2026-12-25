using Matjari.Domain.Identity;
using Xunit;

namespace Matjari.Tests.Tenancy;

/// <summary>
/// Protects required onboarding milestones from being skipped by the merchant.
/// Optional steps remain deferrable, while server-owned completion remains authoritative.
/// </summary>
public sealed class StoreOnboardingStepTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-12-26T00:00:00Z");

    [Fact]
    public void RequiredStepCannotBeDeferred()
    {
        var step = new StoreOnboardingStep(Guid.NewGuid(), "activity", 1, "pending", true, Now);

        var exception = Assert.Throws<InvalidOperationException>(
            () => step.SetProgress("deferred", Now.AddMinutes(1)));

        Assert.Equal("Required onboarding steps cannot be deferred.", exception.Message);
        Assert.Equal("pending", step.Status);
        Assert.Equal(Now, step.UpdatedAt);
    }

    [Fact]
    public void OptionalStepCanBeDeferred()
    {
        var step = new StoreOnboardingStep(Guid.NewGuid(), "optional_help", 10, "pending", false, Now);

        step.SetProgress("deferred", Now.AddMinutes(1));

        Assert.Equal("deferred", step.Status);
        Assert.Equal(Now.AddMinutes(1), step.UpdatedAt);
    }

    [Fact]
    public void RequiredStepCanBeMarkedInProgress()
    {
        var step = new StoreOnboardingStep(Guid.NewGuid(), "activity", 1, "pending", true, Now);

        step.SetProgress("in_progress", Now.AddMinutes(1));

        Assert.Equal("in_progress", step.Status);
        Assert.Equal(Now.AddMinutes(1), step.UpdatedAt);
    }

    [Fact]
    public void CompletedStepCannotBeReopened()
    {
        var step = new StoreOnboardingStep(Guid.NewGuid(), "activity", 1, "completed", true, Now, Now);

        Assert.Throws<InvalidOperationException>(() => step.SetProgress("in_progress", Now.AddMinutes(1)));
        Assert.Equal("completed", step.Status);
        Assert.Equal(Now, step.CompletedAt);
    }
}
