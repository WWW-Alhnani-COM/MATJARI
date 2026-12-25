namespace Matjari.Domain.Commerce;

/// <summary>
/// Canonical order statuses. Exception statuses are reserved for explicit
/// exception workflows and are not reachable through the happy-path policy
/// until their transition rules are approved and implemented.
/// </summary>
public enum OrderStatus
{
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    Shipped = 4,
    Delivered = 5,
    Cancelled = 20,
    Rejected = 21,
    DeliveryFailed = 22,
    ReturnRequested = 23,
    Returned = 24
}

/// <summary>
/// The only phases that merchant-defined operational statuses may represent.
/// Exception outcomes are intentionally excluded.
/// </summary>
public enum OrderLifecyclePhase
{
    Pending = 1,
    Confirmed = 2,
    Processing = 3,
    Shipped = 4,
    Delivered = 5
}

public static class OrderTransitionPolicy
{
    public static bool CanTransition(OrderStatus current, OrderStatus next) =>
        (current, next) switch
        {
            (OrderStatus.Pending, OrderStatus.Confirmed) => true,
            (OrderStatus.Confirmed, OrderStatus.Processing) => true,
            (OrderStatus.Processing, OrderStatus.Shipped) => true,
            (OrderStatus.Shipped, OrderStatus.Delivered) => true,
            _ => false
        };

    public static OrderLifecyclePhase? GetCanonicalPhase(OrderStatus status) =>
        status switch
        {
            OrderStatus.Pending => OrderLifecyclePhase.Pending,
            OrderStatus.Confirmed => OrderLifecyclePhase.Confirmed,
            OrderStatus.Processing => OrderLifecyclePhase.Processing,
            OrderStatus.Shipped => OrderLifecyclePhase.Shipped,
            OrderStatus.Delivered => OrderLifecyclePhase.Delivered,
            _ => null
        };

    public static bool IsExceptionStatus(OrderStatus status) =>
        status is OrderStatus.Cancelled
            or OrderStatus.Rejected
            or OrderStatus.DeliveryFailed
            or OrderStatus.ReturnRequested
            or OrderStatus.Returned;
}

/// <summary>
/// A merchant-owned label for work within one canonical phase. It cannot
/// represent a system exception or define an order transition.
/// </summary>
public sealed class MerchantOrderStatus
{
    private static readonly System.Text.RegularExpressions.Regex KeyPattern =
        new("^[a-z][a-z0-9_]{1,47}$", System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    private MerchantOrderStatus() { }

    public MerchantOrderStatus(
        Guid id,
        Guid storeId,
        string key,
        string arabicLabel,
        string englishLabel,
        OrderLifecyclePhase phase,
        int sortOrder,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty) throw new ArgumentException("Status identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));

        var normalizedKey = (key ?? string.Empty).Trim();
        if (!KeyPattern.IsMatch(normalizedKey))
            throw new ArgumentException("Status key must use lowercase letters, numbers and underscores, and start with a letter.", nameof(key));

        var normalizedArabicLabel = (arabicLabel ?? string.Empty).Trim();
        if (normalizedArabicLabel.Length is < 2 or > 80)
            throw new ArgumentException("Arabic status label must contain between 2 and 80 characters.", nameof(arabicLabel));

        var normalizedEnglishLabel = (englishLabel ?? string.Empty).Trim();
        if (normalizedEnglishLabel.Length is < 2 or > 80)
            throw new ArgumentException("English status label must contain between 2 and 80 characters.", nameof(englishLabel));

        if (!Enum.IsDefined(phase))
            throw new ArgumentOutOfRangeException(nameof(phase), "A custom status must map to a canonical lifecycle phase.");

        if (sortOrder < 0)
            throw new ArgumentOutOfRangeException(nameof(sortOrder), "Sort order cannot be negative.");

        Id = id;
        StoreId = storeId;
        Key = normalizedKey;
        ArabicLabel = normalizedArabicLabel;
        EnglishLabel = normalizedEnglishLabel;
        Phase = phase;
        SortOrder = sortOrder;
        CreatedAt = createdAt;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string Key { get; private set; } = null!;
    public string ArabicLabel { get; private set; } = null!;
    public string EnglishLabel { get; private set; } = null!;
    public OrderLifecyclePhase Phase { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    public void UpdateLabels(string arabicLabel, string englishLabel)
    {
        var normalizedArabicLabel = (arabicLabel ?? string.Empty).Trim();
        if (normalizedArabicLabel.Length is < 2 or > 80)
            throw new ArgumentException("Arabic status label must contain between 2 and 80 characters.", nameof(arabicLabel));

        var normalizedEnglishLabel = (englishLabel ?? string.Empty).Trim();
        if (normalizedEnglishLabel.Length is < 2 or > 80)
            throw new ArgumentException("English status label must contain between 2 and 80 characters.", nameof(englishLabel));

        ArabicLabel = normalizedArabicLabel;
        EnglishLabel = normalizedEnglishLabel;
    }

    public void SetSortOrder(int sortOrder)
    {
        if (sortOrder < 0) throw new ArgumentOutOfRangeException(nameof(sortOrder));
        SortOrder = sortOrder;
    }

    public void Deactivate() => IsActive = false;
}
