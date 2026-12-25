using Matjari.Domain.Commerce;
using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Commerce;

/// <summary>
/// Executes order reads and transitions only after store membership authorization
/// and inside the transaction-local tenant/RLS boundary.
/// </summary>
public sealed class OrderLifecycleExecutor(StoreAccessExecutor access)
{
    public Task<IReadOnlyList<OrderListItem>> ListAsync(
        Guid userId, Guid storeId, int page, int pageSize, OrderStatus? status,
        CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.read", async (db, ct) =>
        {
            var query = db.Orders.AsNoTracking().Where(order => status == null || order.Status == status);
            var items = await query.OrderByDescending(order => order.CreatedAt)
                .ThenByDescending(order => order.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(order => new OrderListItem(order.Id, order.Status, order.MerchantStatusId,
                    order.CreatedAt, order.UpdatedAt))
                .ToListAsync(ct);
            return (IReadOnlyList<OrderListItem>)items;
        }, cancellationToken);

    public Task<OrderDetails?> GetAsync(
        Guid userId, Guid storeId, Guid orderId, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.read", async (db, ct) =>
        {
            var order = await db.Orders.AsNoTracking()
                .Where(item => item.Id == orderId)
                .Select(item => new OrderDetails(item.Id, item.Status, item.MerchantStatusId,
                    item.CreatedAt, item.UpdatedAt))
                .SingleOrDefaultAsync(ct);
            return order;
        }, cancellationToken);

    public Task<IReadOnlyList<OrderHistoryItem>?> GetHistoryAsync(
        Guid userId, Guid storeId, Guid orderId, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.read", async (db, ct) =>
        {
            if (!await db.Orders.AnyAsync(order => order.Id == orderId, ct)) return null;
            var history = await db.OrderStatusHistory.AsNoTracking()
                .Where(item => item.OrderId == orderId)
                .OrderBy(item => item.OccurredAt).ThenBy(item => item.Id)
                .Select(item => new OrderHistoryItem(item.Id, item.FromStatus, item.ToStatus,
                    item.MerchantStatusId, item.ActorUserId, item.OccurredAt, item.Note))
                .ToListAsync(ct);
            return (IReadOnlyList<OrderHistoryItem>)history;
        }, cancellationToken);

    public Task<TransitionOrderResult?> TransitionAsync(
        Guid userId, Guid storeId, Guid orderId, OrderStatus nextStatus,
        Guid? merchantStatusId, Guid requestKey, string? note,
        CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.manage", async (db, ct) =>
        {
            // Serialize transitions for this order. The row lock and history insert
            // are committed together by StoreAccessExecutor's transaction.
            var order = await db.Orders
                .FromSqlInterpolated($"SELECT * FROM public.orders WHERE store_id = {storeId} AND id = {orderId} FOR UPDATE")
                .SingleOrDefaultAsync(ct);
            if (order is null) return null;

            var prior = await db.OrderStatusHistory.AsNoTracking()
                .SingleOrDefaultAsync(item => item.OrderId == orderId && item.RequestKey == requestKey, ct);
            if (prior is not null)
            {
                if (prior.ActorUserId != userId || prior.ToStatus != nextStatus ||
                    prior.MerchantStatusId != merchantStatusId || prior.Note != NormalizeNote(note))
                    throw new OrderIdempotencyConflictException();
                return new TransitionOrderResult(orderId, prior.FromStatus, prior.ToStatus,
                    prior.MerchantStatusId, prior.OccurredAt, true);
            }

            MerchantOrderStatus? merchantStatus = null;
            if (merchantStatusId.HasValue)
            {
                merchantStatus = await db.MerchantOrderStatuses
                    .SingleOrDefaultAsync(item => item.Id == merchantStatusId.Value, ct);
                if (merchantStatus is null) throw new InvalidOrderStatusException("The selected merchant status does not exist in this store.");
            }

            var previousStatus = order.Status;
            var occurredAt = DateTimeOffset.UtcNow;
            try
            {
                order.TransitionTo(nextStatus, merchantStatus, occurredAt);
            }
            catch (InvalidOperationException exception)
            {
                throw new InvalidOrderStatusException(exception.Message);
            }

            db.OrderStatusHistory.Add(OrderStatusHistoryRecord.Create(
                Guid.NewGuid(), storeId, orderId, previousStatus, nextStatus,
                merchantStatus?.Id, userId, occurredAt, note, requestKey));
            await db.SaveChangesAsync(ct);
            return new TransitionOrderResult(orderId, previousStatus, nextStatus,
                merchantStatus?.Id, occurredAt, false);
        }, cancellationToken);

    public Task<IReadOnlyList<MerchantOrderStatusView>> ListMerchantStatusesAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.read", async (db, ct) =>
        {
            var statuses = await db.MerchantOrderStatuses.AsNoTracking()
                .OrderBy(item => item.Phase).ThenBy(item => item.SortOrder)
                .Select(item => new MerchantOrderStatusView(item.Id, item.Key, item.ArabicLabel,
                    item.EnglishLabel, item.Phase, item.SortOrder, item.IsActive, item.CreatedAt))
                .ToListAsync(ct);
            return (IReadOnlyList<MerchantOrderStatusView>)statuses;
        }, cancellationToken);

    public Task<MerchantOrderStatusView> CreateMerchantStatusAsync(
        Guid userId, Guid storeId, string key, string arabicLabel, string englishLabel,
        OrderLifecyclePhase phase, int sortOrder, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.manage", async (db, ct) =>
        {
            var status = new MerchantOrderStatus(Guid.NewGuid(), storeId, key, arabicLabel,
                englishLabel, phase, sortOrder, DateTimeOffset.UtcNow);
            db.MerchantOrderStatuses.Add(status);
            await db.SaveChangesAsync(ct);
            return ToView(status);
        }, cancellationToken);

    public Task<MerchantOrderStatusView?> UpdateMerchantStatusAsync(
        Guid userId, Guid storeId, Guid statusId, string arabicLabel, string englishLabel,
        int sortOrder, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.manage", async (db, ct) =>
        {
            var status = await db.MerchantOrderStatuses.SingleOrDefaultAsync(item => item.Id == statusId, ct);
            if (status is null) return null;
            status.UpdateLabels(arabicLabel, englishLabel);
            status.SetSortOrder(sortOrder);
            await db.SaveChangesAsync(ct);
            return ToView(status);
        }, cancellationToken);

    public Task<bool> DeactivateMerchantStatusAsync(
        Guid userId, Guid storeId, Guid statusId, CancellationToken cancellationToken = default) =>
        access.ExecuteAsync(userId, storeId, "orders.manage", async (db, ct) =>
        {
            var status = await db.MerchantOrderStatuses.SingleOrDefaultAsync(item => item.Id == statusId, ct);
            if (status is null) return false;
            status.Deactivate();
            await db.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

    private static string? NormalizeNote(string? note) =>
        string.IsNullOrWhiteSpace(note) ? null : note.Trim();

    private static MerchantOrderStatusView ToView(MerchantOrderStatus status) =>
        new(status.Id, status.Key, status.ArabicLabel, status.EnglishLabel,
            status.Phase, status.SortOrder, status.IsActive, status.CreatedAt);
}

public sealed record OrderListItem(Guid OrderId, OrderStatus Status, Guid? MerchantStatusId,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record OrderDetails(Guid OrderId, OrderStatus Status, Guid? MerchantStatusId,
    DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
public sealed record OrderHistoryItem(Guid HistoryId, OrderStatus? FromStatus, OrderStatus ToStatus,
    Guid? MerchantStatusId, Guid? ActorUserId, DateTimeOffset OccurredAt, string? Note);
public sealed record TransitionOrderResult(Guid OrderId, OrderStatus? FromStatus, OrderStatus ToStatus,
    Guid? MerchantStatusId, DateTimeOffset OccurredAt, bool Replayed);
public sealed record MerchantOrderStatusView(Guid StatusId, string Key, string ArabicLabel,
    string EnglishLabel, OrderLifecyclePhase Phase, int SortOrder, bool IsActive, DateTimeOffset CreatedAt);

public sealed class InvalidOrderStatusException(string message) : Exception(message);
public sealed class OrderIdempotencyConflictException()
    : Exception("The idempotency key was already used with a different transition payload.");
