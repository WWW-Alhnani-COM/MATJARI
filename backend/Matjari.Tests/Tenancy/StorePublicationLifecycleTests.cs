using Matjari.Domain.Identity;
using Xunit;

namespace Matjari.Tests.Tenancy;

/// <summary>
/// Ensures a store cannot enter the published state through an invalid lifecycle transition.
/// Publication readiness itself is enforced by StorePublishReadinessExecutor before this method is called.
/// </summary>
public sealed class StorePublicationLifecycleTests
{
    private static readonly DateTimeOffset CreatedAt = DateTimeOffset.Parse("2026-12-26T00:00:00Z");

    [Fact]
    public void DraftStoreCanBePublished()
    {
        var store = new Store(Guid.NewGuid(), "ready-store", "Ready Store", "draft", "YER", "ar-YE", CreatedAt);

        store.MarkPublished();

        Assert.Equal("active", store.Status);
    }

    [Fact]
    public void ActiveStoreCannotBePublishedAgain()
    {
        var store = new Store(Guid.NewGuid(), "active-store", "Active Store", "active", "YER", "ar-YE", CreatedAt);

        var exception = Assert.Throws<InvalidOperationException>(() => store.MarkPublished());

        Assert.Equal("Only draft stores can be published.", exception.Message);
        Assert.Equal("active", store.Status);
    }

    [Fact]
    public void SuspendedOrUnknownStoreStatusCannotBePublished()
    {
        var store = new Store(Guid.NewGuid(), "suspended-store", "Suspended Store", "suspended", "YER", "ar-YE", CreatedAt);

        Assert.Throws<InvalidOperationException>(() => store.MarkPublished());
        Assert.Equal("suspended", store.Status);
    }
}
