using System.Net.Mail;
using System.Text.RegularExpressions;

namespace Matjari.Domain.Identity;

/// <summary>Merchant-managed contact channel shown to customers on the storefront.</summary>
public sealed class StoreContactMethod
{
    private StoreContactMethod() { }

    private StoreContactMethod(
        Guid id, Guid storeId, string methodType, string label, string value,
        int sortOrder, bool isPrimary, bool isActive, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id; StoreId = storeId; MethodType = methodType; Label = label; Value = value;
        SortOrder = sortOrder; IsPrimary = isPrimary; IsActive = isActive;
        CreatedAt = createdAt; UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string MethodType { get; private set; } = null!;
    public string Label { get; private set; } = null!;
    public string Value { get; private set; } = null!;
    public int SortOrder { get; private set; }
    public bool IsPrimary { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static StoreContactMethod Create(
        Guid id, Guid storeId, string methodType, string label, string value,
        int sortOrder, bool isPrimary, DateTimeOffset now)
    {
        if (id == Guid.Empty) throw new ArgumentException("Contact method identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        var normalizedType = NormalizeType(methodType);
        var normalizedLabel = NormalizeLabel(label);
        var normalizedValue = NormalizeValue(normalizedType, value);
        ValidateSortOrder(sortOrder);
        return new StoreContactMethod(id, storeId, normalizedType, normalizedLabel,
            normalizedValue, sortOrder, isPrimary, true, now, now);
    }

    public void Update(string label, string value, int sortOrder, bool isPrimary, DateTimeOffset now)
    {
        Label = NormalizeLabel(label);
        Value = NormalizeValue(MethodType, value);
        ValidateSortOrder(sortOrder);
        SortOrder = sortOrder;
        IsPrimary = isPrimary;
        IsActive = true;
        UpdatedAt = now;
    }

    public void Deactivate(DateTimeOffset now)
    {
        IsActive = false;
        IsPrimary = false;
        UpdatedAt = now;
    }

    private static string NormalizeType(string value)
    {
        var type = (value ?? string.Empty).Trim().ToLowerInvariant();
        if (type is not ("whatsapp" or "phone" or "email" or "instagram" or "facebook" or "tiktok" or "snapchat" or "telegram" or "website" or "x"))
            throw new ArgumentException("Unsupported contact method type.", nameof(value));
        return type;
    }

    private static string NormalizeLabel(string value)
    {
        var label = (value ?? string.Empty).Trim();
        if (label.Length is < 1 or > 80)
            throw new ArgumentException("Contact label must contain between 1 and 80 characters.", nameof(value));
        return label;
    }

    private static string NormalizeValue(string type, string value)
    {
        var normalized = (value ?? string.Empty).Trim();
        if (normalized.Length is < 2 or > 500)
            throw new ArgumentException("Contact value must contain between 2 and 500 characters.", nameof(value));
        if (type == "email")
        {
            try { _ = new MailAddress(normalized); }
            catch (FormatException exception) { throw new ArgumentException("Enter a valid email address.", nameof(value), exception); }
        }
        else if (type is "whatsapp" or "phone")
        {
            if (!Regex.IsMatch(normalized, @"^\+?[0-9][0-9\s()\-]{5,24}$"))
                throw new ArgumentException("Enter a valid phone number including the country code when applicable.", nameof(value));
        }
        else if (!Uri.TryCreate(normalized, UriKind.Absolute, out var uri) ||
                 uri.Scheme is not ("https" or "http") || string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new ArgumentException("Enter a complete HTTP or HTTPS profile URL.", nameof(value));
        }
        return normalized;
    }

    private static void ValidateSortOrder(int sortOrder)
    {
        if (sortOrder is < 0 or > 10000)
            throw new ArgumentOutOfRangeException(nameof(sortOrder), "Contact sort order must be between 0 and 10000.");
    }
}

/// <summary>Merchant-managed delivery region and its customer-facing shipping fee.</summary>
public sealed class StoreDeliveryRegion
{
    private StoreDeliveryRegion() { }

    private StoreDeliveryRegion(
        Guid id, Guid storeId, string regionKey, string name, decimal fee, string currency,
        short minDays, short maxDays, bool isActive, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id; StoreId = storeId; RegionKey = regionKey; Name = name; Fee = fee; Currency = currency;
        MinDays = minDays; MaxDays = maxDays; IsActive = isActive; CreatedAt = createdAt; UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string RegionKey { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public decimal Fee { get; private set; }
    public string Currency { get; private set; } = null!;
    public short MinDays { get; private set; }
    public short MaxDays { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static StoreDeliveryRegion Create(
        Guid id, Guid storeId, string regionKey, string name, decimal fee, string currency,
        short minDays, short maxDays, DateTimeOffset now)
    {
        if (id == Guid.Empty) throw new ArgumentException("Delivery region identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        ValidateDays(minDays, maxDays);
        return new StoreDeliveryRegion(id, storeId, NormalizeKey(regionKey), NormalizeName(name),
            NormalizeFee(fee), NormalizeCurrency(currency), minDays, maxDays, true, now, now);
    }

    public void Update(
        string regionKey, string name, decimal fee, string currency,
        short minDays, short maxDays, DateTimeOffset now)
    {
        RegionKey = NormalizeKey(regionKey);
        Name = NormalizeName(name);
        Fee = NormalizeFee(fee);
        Currency = NormalizeCurrency(currency);
        ValidateDays(minDays, maxDays);
        MinDays = minDays;
        MaxDays = maxDays;
        IsActive = true;
        UpdatedAt = now;
    }

    public void Deactivate(DateTimeOffset now)
    {
        IsActive = false;
        UpdatedAt = now;
    }

    private static string NormalizeKey(string value)
    {
        var key = (value ?? string.Empty).Trim().ToLowerInvariant();
        if (key.Length is < 2 or > 80 || !Regex.IsMatch(key, "^[a-z0-9]+(?:-[a-z0-9]+)*$"))
            throw new ArgumentException("Region key must be 2–80 lowercase letters/numbers with optional hyphens.", nameof(value));
        return key;
    }

    private static string NormalizeName(string value)
    {
        var name = (value ?? string.Empty).Trim();
        if (name.Length is < 2 or > 120)
            throw new ArgumentException("Region name must contain between 2 and 120 characters.", nameof(value));
        return name;
    }

    private static decimal NormalizeFee(decimal fee)
    {
        if (fee < 0 || fee > 9999999999999999.99m)
            throw new ArgumentOutOfRangeException(nameof(fee), "Delivery fee must be a non-negative supported amount.");
        return fee;
    }

    private static string NormalizeCurrency(string value)
    {
        var currency = (value ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(currency, "^[A-Z]{3}$"))
            throw new ArgumentException("Currency must be a three-letter code.", nameof(value));
        return currency;
    }

    private static void ValidateDays(short minDays, short maxDays)
    {
        if (minDays is < 0 or > 90 || maxDays is < 0 or > 90 || maxDays < minDays)
            throw new ArgumentOutOfRangeException(nameof(maxDays), "Delivery estimates must be between 0 and 90 days, with maxDays >= minDays.");
    }
}
