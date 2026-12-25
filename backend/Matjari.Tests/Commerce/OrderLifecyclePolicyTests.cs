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


    [Fact]
    public void NewOrderStartsPendingWithMatchingTimestamps()
    {
        var now = DateTimeOffset.Parse("2026-12-25T00:00:00Z");
        var order = OrderRecord.Create(Guid.NewGuid(), Guid.NewGuid(), now);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Null(order.MerchantStatusId);
        Assert.Equal(now, order.CreatedAt);
        Assert.Equal(now, order.UpdatedAt);
    }

    [Fact]
    public void OrderTransitionUpdatesCanonicalAndMerchantStatusTogether()
    {
        var storeId = Guid.NewGuid();
        var order = OrderRecord.Create(Guid.NewGuid(), storeId, DateTimeOffset.Parse("2026-12-25T00:00:00Z"));
        var confirmedAt = DateTimeOffset.Parse("2026-12-25T00:01:00Z");
        order.TransitionTo(OrderStatus.Confirmed, null, confirmedAt);
        var customStatus = new MerchantOrderStatus(Guid.NewGuid(), storeId, "preparing", "قيد التجهيز",
            "Preparing", OrderLifecyclePhase.Processing, 10, confirmedAt);
        var processingAt = confirmedAt.AddMinutes(1);

        order.TransitionTo(OrderStatus.Processing, customStatus, processingAt);

        Assert.Equal(OrderStatus.Processing, order.Status);
        Assert.Equal(customStatus.Id, order.MerchantStatusId);
        Assert.Equal(processingAt, order.UpdatedAt);
    }

    [Fact]
    public void OrderRejectsSkippedCanonicalTransition()
    {
        var order = OrderRecord.Create(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow);
        Assert.Throws<InvalidOperationException>(() =>
            order.TransitionTo(OrderStatus.Processing, null, DateTimeOffset.UtcNow));
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Fact]
    public void OrderRejectsForeignInactiveOrWrongPhaseMerchantStatus()
    {
        var storeId = Guid.NewGuid();
        var order = OrderRecord.Create(Guid.NewGuid(), storeId, DateTimeOffset.Parse("2026-12-25T00:00:00Z"));
        order.TransitionTo(OrderStatus.Confirmed, null, DateTimeOffset.Parse("2026-12-25T00:01:00Z"));
        var time = DateTimeOffset.Parse("2026-12-25T00:02:00Z");
        var foreign = new MerchantOrderStatus(Guid.NewGuid(), Guid.NewGuid(), "preparing", "قيد التجهيز",
            "Preparing", OrderLifecyclePhase.Processing, 10, time);
        Assert.Throws<InvalidOperationException>(() => order.TransitionTo(OrderStatus.Processing, foreign, time));

        var inactive = new MerchantOrderStatus(Guid.NewGuid(), storeId, "packing", "التعبئة",
            "Packing", OrderLifecyclePhase.Processing, 20, time);
        inactive.Deactivate();
        Assert.Throws<InvalidOperationException>(() => order.TransitionTo(OrderStatus.Processing, inactive, time));

        var wrongPhase = new MerchantOrderStatus(Guid.NewGuid(), storeId, "awaiting", "بانتظار التأكيد",
            "Awaiting confirmation", OrderLifecyclePhase.Pending, 30, time);
        Assert.Throws<InvalidOperationException>(() => order.TransitionTo(OrderStatus.Processing, wrongPhase, time));
    }

    [Fact]
    public void OrderRejectsTimestampMovingBackwards()
    {
        var order = OrderRecord.Create(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.Parse("2026-12-25T00:02:00Z"));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            order.TransitionTo(OrderStatus.Confirmed, null, DateTimeOffset.Parse("2026-12-25T00:01:00Z")));
    }

    [Fact]
    public void HistoryFactoryNormalizesOptionalReason()
    {
        var history = OrderStatusHistoryRecord.Create(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(),
            OrderStatus.Pending, OrderStatus.Confirmed, null, Guid.NewGuid(),
            DateTimeOffset.Parse("2026-12-25T00:01:00Z"), "  تم التأكيد  ");

        Assert.Equal("تم التأكيد", history.Note);
        Assert.Equal(OrderStatus.Pending, history.FromStatus);
        Assert.Equal(OrderStatus.Confirmed, history.ToStatus);
    }

    private static MerchantOrderStatus CreateStatus(
        string key = "preparing",
        Guid? storeId = null,
        string arabicLabel = "قيد التجهيز",
        string englishLabel = "Preparing") =>
        new(Guid.NewGuid(), storeId ?? Guid.NewGuid(), key, arabicLabel, englishLabel,
            OrderLifecyclePhase.Processing, 10, DateTimeOffset.Parse("2026-12-25T00:00:00Z"));
}
