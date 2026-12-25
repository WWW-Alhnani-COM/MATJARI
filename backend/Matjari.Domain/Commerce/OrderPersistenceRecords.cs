namespace Matjari.Domain.Commerce;

/// <summary>
/// Persistence-facing order aggregate record. State changes are guarded by the
/// canonical lifecycle policy; tenant and custom-status ownership are validated
/// by the application executor before this aggregate is changed.
/// </summary>
public sealed class OrderRecord
{
    private OrderRecord() { }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public OrderStatus Status { get; private set; }
    public Guid? MerchantStatusId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static OrderRecord Create(Guid id, Guid storeId, DateTimeOffset createdAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("Order identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        return new OrderRecord
        {
            Id = id,
            StoreId = storeId,
            Status = OrderStatus.Pending,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
    }

    public void TransitionTo(
        OrderStatus nextStatus,
        MerchantOrderStatus? merchantStatus,
        DateTimeOffset occurredAt)
    {
        if (!OrderTransitionPolicy.CanTransition(Status, nextStatus))
            throw new InvalidOperationException($"Transition from {Status} to {nextStatus} is not permitted.");

        var nextPhase = OrderTransitionPolicy.GetCanonicalPhase(nextStatus);
        if (merchantStatus is not null)
        {
            if (merchantStatus.StoreId != StoreId)
                throw new InvalidOperationException("Merchant status belongs to another store.");
            if (!merchantStatus.IsActive)
                throw new InvalidOperationException("Inactive merchant statuses cannot be assigned.");
            if (nextPhase is null || merchantStatus.Phase != nextPhase.Value)
                throw new InvalidOperationException("Merchant status must map to the target canonical phase.");
        }

        if (occurredAt < UpdatedAt)
            throw new ArgumentOutOfRangeException(nameof(occurredAt), "Order timestamps cannot move backwards.");

        Status = nextStatus;
        MerchantStatusId = merchantStatus?.Id;
        UpdatedAt = occurredAt;
    }
}

/// <summary>
/// Immutable audit record for an order status change.
/// </summary>
public sealed class OrderStatusHistoryRecord
{
    private OrderStatusHistoryRecord() { }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public Guid OrderId { get; private set; }
    public OrderStatus? FromStatus { get; private set; }
    public OrderStatus ToStatus { get; private set; }
    public Guid? MerchantStatusId { get; private set; }
    public Guid? ActorUserId { get; private set; }
    public Guid? RequestKey { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string? Note { get; private set; }

    public static OrderStatusHistoryRecord Create(
        Guid id,
        Guid storeId,
        Guid orderId,
        OrderStatus? fromStatus,
        OrderStatus toStatus,
        Guid? merchantStatusId,
        Guid? actorUserId,
        DateTimeOffset occurredAt,
        string? note,
        Guid? requestKey = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("History identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        if (orderId == Guid.Empty) throw new ArgumentException("Order identifier is required.", nameof(orderId));
        if (actorUserId == Guid.Empty) throw new ArgumentException("Actor identifier cannot be empty.", nameof(actorUserId));
        var normalizedNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (normalizedNote?.Length > 500)
            throw new ArgumentOutOfRangeException(nameof(note), "History note cannot exceed 500 characters.");

        return new OrderStatusHistoryRecord
        {
            Id = id,
            StoreId = storeId,
            OrderId = orderId,
            FromStatus = fromStatus,
            ToStatus = toStatus,
            MerchantStatusId = merchantStatusId,
            ActorUserId = actorUserId,
            RequestKey = requestKey,
            OccurredAt = occurredAt,
            Note = normalizedNote
        };
    }
}
