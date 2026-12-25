namespace Matjari.Domain.Commerce;

/// <summary>
/// Persistence-facing order aggregate record. Transition authorization remains
/// governed by OrderTransitionPolicy and is not implemented by this record.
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
    public DateTimeOffset OccurredAt { get; private set; }
    public string? Note { get; private set; }
}
