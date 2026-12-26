using System.Text.Json;
using System.Text.RegularExpressions;

namespace Matjari.Domain.Commerce;

/// <summary>
/// Tenant-owned catalog item. Category-specific attributes are persisted as a JSON object
/// so the catalog can evolve by business activity without adding columns per category.
/// </summary>
public sealed class StoreProduct
{
    private StoreProduct() { }

    private StoreProduct(
        Guid id, Guid storeId, string slug, string name, string? description,
        decimal price, decimal? compareAtPrice, string currency, string? sku,
        string attributesJson, string status, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id;
        StoreId = storeId;
        Slug = slug;
        Name = name;
        Description = description;
        Price = price;
        CompareAtPrice = compareAtPrice;
        Currency = currency;
        Sku = sku;
        AttributesJson = attributesJson;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public Guid StoreId { get; private set; }
    public string Slug { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public decimal? CompareAtPrice { get; private set; }
    public string Currency { get; private set; } = null!;
    public string? Sku { get; private set; }
    public string AttributesJson { get; private set; } = "{}";
    public string Status { get; private set; } = "draft";
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static StoreProduct Create(
        Guid id, Guid storeId, string slug, string name, string? description,
        decimal price, decimal? compareAtPrice, string currency, string? sku,
        string attributesJson, string status, DateTimeOffset now)
    {
        if (id == Guid.Empty) throw new ArgumentException("Product identifier is required.", nameof(id));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        var normalizedSlug = NormalizeSlug(slug);
        var normalizedName = NormalizeName(name);
        var normalizedDescription = NormalizeDescription(description);
        ValidatePrice(price, compareAtPrice);
        var normalizedCurrency = NormalizeCurrency(currency);
        var normalizedSku = NormalizeSku(sku);
        var normalizedAttributes = NormalizeAttributes(attributesJson);
        if (status is not ("draft" or "active"))
            throw new ArgumentException("Product status must be draft or active.", nameof(status));

        return new StoreProduct(id, storeId, normalizedSlug, normalizedName, normalizedDescription,
            price, compareAtPrice, normalizedCurrency, normalizedSku, normalizedAttributes,
            status, now, now);
    }

    public void Update(
        string slug, string name, string? description,
        decimal price, decimal? compareAtPrice, string currency, string? sku,
        string attributesJson, DateTimeOffset now)
    {
        Slug = NormalizeSlug(slug);
        Name = NormalizeName(name);
        Description = NormalizeDescription(description);
        ValidatePrice(price, compareAtPrice);
        Price = price;
        CompareAtPrice = compareAtPrice;
        Currency = NormalizeCurrency(currency);
        Sku = NormalizeSku(sku);
        AttributesJson = NormalizeAttributes(attributesJson);
        UpdatedAt = now;
    }

    public void Activate(DateTimeOffset now)
    {
        if (Status == "archived")
            throw new InvalidOperationException("Archived products cannot be activated.");
        Status = "active";
        UpdatedAt = now;
    }

    public void Archive(DateTimeOffset now)
    {
        Status = "archived";
        UpdatedAt = now;
    }

    private static string NormalizeSlug(string value)
    {
        var slug = (value ?? string.Empty).Trim().ToLowerInvariant();
        if (slug.Length is < 2 or > 120 || !Regex.IsMatch(slug, "^[a-z0-9]+(?:-[a-z0-9]+)*$"))
            throw new ArgumentException("Product slug must be 2–120 lowercase letters/numbers with optional hyphens.", nameof(value));
        return slug;
    }

    private static string NormalizeName(string value)
    {
        var name = (value ?? string.Empty).Trim();
        if (name.Length is < 2 or > 160)
            throw new ArgumentException("Product name must contain between 2 and 160 characters.", nameof(value));
        return name;
    }

    private static string? NormalizeDescription(string? value)
    {
        var description = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (description?.Length > 4000)
            throw new ArgumentException("Product description cannot exceed 4000 characters.", nameof(value));
        return description;
    }

    private static void ValidatePrice(decimal price, decimal? compareAtPrice)
    {
        if (price < 0 || price > 9999999999999999.99m)
            throw new ArgumentOutOfRangeException(nameof(price), "Product price must be a non-negative supported amount.");
        if (compareAtPrice is not null && (compareAtPrice < price || compareAtPrice > 9999999999999999.99m))
            throw new ArgumentOutOfRangeException(nameof(compareAtPrice), "Compare-at price must be greater than or equal to the product price.");
    }

    private static string NormalizeCurrency(string value)
    {
        var currency = (value ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(currency, "^[A-Z]{3}$"))
            throw new ArgumentException("Currency must be a three-letter code.", nameof(value));
        return currency;
    }

    private static string? NormalizeSku(string? value)
    {
        var sku = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (sku?.Length > 64)
            throw new ArgumentException("SKU cannot exceed 64 characters.", nameof(value));
        return sku;
    }

    private static string NormalizeAttributes(string value)
    {
        var json = string.IsNullOrWhiteSpace(value) ? "{}" : value;
        try
        {
            using var document = JsonDocument.Parse(json);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("Product attributes must be a JSON object.", nameof(value));
            return json;
        }
        catch (JsonException exception)
        {
            throw new ArgumentException("Product attributes must contain valid JSON.", nameof(value), exception);
        }
    }
}
