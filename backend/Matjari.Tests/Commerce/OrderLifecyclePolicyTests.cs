using Matjari.Domain.Commerce;
using Xunit;

namespace Matjari.Tests.Commerce;

public sealed class OrderLifecyclePolicyTests
{
    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Confirmed, OrderStatus.Processing)]
    [InlineData(OrderStatus.Processing, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Delivered)]
    public void AllowsOnlyTheNextCanonicalHappyPathTransition(OrderStatus current, OrderStatus next) =>
        Assert.True(OrderTransitionPolicy.CanTransition(current, next));

    [Theory]
    [InlineData(OrderStatus.Pending, OrderStatus.Processing)]
    [InlineData(OrderStatus.Pending, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Confirmed, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Processing, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Confirmed)]
    public void RejectsSkippedOrBackwardTransitions(OrderStatus current, OrderStatus next) =>
        Assert.False(OrderTransitionPolicy.CanTransition(current, next));

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Rejected)]
    [InlineData(OrderStatus.DeliveryFailed)]
    [InlineData(OrderStatus.ReturnRequested)]
    [InlineData(OrderStatus.Returned)]
    public void ExceptionStatusesCannotBeReachedThroughHappyPathPolicy(OrderStatus exceptionStatus)
    {
        Assert.True(OrderTransitionPolicy.IsExceptionStatus(exceptionStatus));
        Assert.Null(OrderTransitionPolicy.GetCanonicalPhase(exceptionStatus));
        Assert.False(OrderTransitionPolicy.CanTransition(OrderStatus.Pending, exceptionStatus));
    }

    [Theory]
    [InlineData(OrderStatus.Pending, OrderLifecyclePhase.Pending)]
    [InlineData(OrderStatus.Confirmed, OrderLifecyclePhase.Confirmed)]
    [InlineData(OrderStatus.Processing, OrderLifecyclePhase.Processing)]
    [InlineData(OrderStatus.Shipped, OrderLifecyclePhase.Shipped)]
    [InlineData(OrderStatus.Delivered, OrderLifecyclePhase.Delivered)]
    public void ResolvesEveryCanonicalStatusToItsMatchingPhase(OrderStatus status, OrderLifecyclePhase phase) =>
        Assert.Equal(phase, OrderTransitionPolicy.GetCanonicalPhase(status));

    [Fact]
    public void MerchantStatusMustMapToCanonicalPhaseAndSupportArabicAndEnglishLabels()
    {
        var status = CreateStatus();

        Assert.Equal(OrderLifecyclePhase.Processing, status.Phase);
        Assert.Equal("قيد التجهيز", status.ArabicLabel);
        Assert.Equal("Preparing", status.EnglishLabel);
        Assert.True(status.IsActive);
    }

    [Theory]
    [InlineData("Processing")]
    [InlineData("processing-status")]
    [InlineData("_processing")]
    public void RejectsInvalidMerchantStatusKeys(string key) =>
        Assert.Throws<ArgumentException>(() => CreateStatus(key: key));

    [Fact]
    public void RejectsEmptyTenantIdentifier() =>
        Assert.Throws<ArgumentException>(() => CreateStatus(storeId: Guid.Empty));

    [Fact]
    public void RejectsEmptyLocalizedLabels() =>
        Assert.Throws<ArgumentException>(() => CreateStatus(arabicLabel: " "));

    [Fact]
    public void MerchantStatusCanBeDeactivatedButCannotChangeItsCanonicalPhase()
    {
        var status = CreateStatus();
        status.Deactivate();

        Assert.False(status.IsActive);
        Assert.Equal(OrderLifecyclePhase.Processing, status.Phase);
    }

    private static MerchantOrderStatus CreateStatus(
        string key = "preparing",
        Guid? storeId = null,
        string arabicLabel = "قيد التجهيز",
        string englishLabel = "Preparing") =>
        new(Guid.NewGuid(), storeId ?? Guid.NewGuid(), key, arabicLabel, englishLabel,
            OrderLifecyclePhase.Processing, 10, DateTimeOffset.Parse("2026-12-25T00:00:00Z"));
}
