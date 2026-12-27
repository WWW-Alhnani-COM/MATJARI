using System.Text.Json;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>
/// Reads only customer-facing records for a published store. PostgreSQL RLS is the
/// security boundary; IgnoreQueryFilters only removes the in-process tenant guardrail.
/// </summary>
public sealed class PublicStorefrontExecutor(MatjariDbContext db)
{
    public async Task<PublicStorefrontView?> GetAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = (slug ?? string.Empty).Trim().ToLowerInvariant();
        if (normalizedSlug.Length is < 3 or > 80) return null;

        var store = await db.Stores.IgnoreQueryFilters().AsNoTracking()
            .Where(item => item.Slug == normalizedSlug && item.Status == "active")
            .Select(item => new
            {
                item.Id,
                item.Slug,
                item.Name,
                item.Description,
                item.DefaultCurrency,
                item.DefaultLocale,
                item.ActivityCategoryId
            })
            .SingleOrDefaultAsync(cancellationToken);
        if (store is null) return null;

        var activityName = store.ActivityCategoryId is Guid activityId
            ? await db.ActivityCategories.AsNoTracking()
                .Where(item => item.Id == activityId && item.IsActive)
                .Select(item => item.NameAr)
                .SingleOrDefaultAsync(cancellationToken)
            : null;

        var design = await db.StoreDesigns.IgnoreQueryFilters().AsNoTracking()
            .Where(item => item.StoreId == store.Id)
            .Select(item => new { item.TemplateId, item.DesignConfigJson })
            .SingleOrDefaultAsync(cancellationToken);

        var template = design is null ? null : await db.StoreTemplates.AsNoTracking()
            .Where(item => item.Id == design.TemplateId && item.IsActive)
            .Select(item => new { item.NameAr })
            .SingleOrDefaultAsync(cancellationToken);

        var products = await db.Products.IgnoreQueryFilters().AsNoTracking()
            .Where(item => item.StoreId == store.Id && item.Status == "active")
            .OrderBy(item => item.CreatedAt)
            .ThenBy(item => item.Id)
            .Take(100)
            .Select(item => new PublicStorefrontProduct(item.Id, item.Slug, item.Name,
                item.Description, item.Price, item.Currency, item.CompareAtPrice))
            .ToListAsync(cancellationToken);

        var contacts = await db.StoreContactMethods.IgnoreQueryFilters().AsNoTracking()
            .Where(item => item.StoreId == store.Id && item.IsActive)
            .OrderByDescending(item => item.IsPrimary)
            .ThenBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .Take(20)
            .Select(item => new PublicStorefrontContact(item.MethodType, item.Label, item.Value, item.IsPrimary))
            .ToListAsync(cancellationToken);

        var delivery = await db.StoreDeliveryRegions.IgnoreQueryFilters().AsNoTracking()
            .Where(item => item.StoreId == store.Id && item.IsActive)
            .OrderBy(item => item.RegionKey)
            .Take(100)
            .Select(item => new PublicStorefrontDelivery(item.RegionKey, item.Name,
                item.Fee, item.Currency, item.MinDays, item.MaxDays))
            .ToListAsync(cancellationToken);

        var visualIdentity = ReadVisualIdentity(design?.DesignConfigJson);
        return new PublicStorefrontView(
            store.Slug, store.Name, store.Description, store.DefaultCurrency, store.DefaultLocale,
            activityName, template?.NameAr, visualIdentity.BrandColor, visualIdentity.AccentColor,
            visualIdentity.FontFamily, visualIdentity.LogoUrl, visualIdentity.CoverImageUrl,
            products, contacts, delivery);
    }

    private static StorefrontVisualIdentity ReadVisualIdentity(string? configuration)
    {
        const string defaultBrand = "#111111";
        const string defaultAccent = "#D11A32";
        if (string.IsNullOrWhiteSpace(configuration))
            return new(defaultBrand, defaultAccent, "Cairo", null, null);

        try
        {
            using var document = JsonDocument.Parse(configuration);
            if (!document.RootElement.TryGetProperty("overrides", out var overrides) ||
                overrides.ValueKind != JsonValueKind.Object)
                return new(defaultBrand, defaultAccent, "Cairo", null, null);

            return new(
                ReadString(overrides, "brandColor") ?? defaultBrand,
                ReadString(overrides, "accentColor") ?? defaultAccent,
                ReadString(overrides, "fontFamily") ?? "Cairo",
                ReadString(overrides, "logoUrl"),
                ReadString(overrides, "coverImageUrl"));
        }
        catch (JsonException)
        {
            return new(defaultBrand, defaultAccent, "Cairo", null, null);
        }
    }

    private static string? ReadString(JsonElement source, string propertyName) =>
        source.TryGetProperty(propertyName, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}

public sealed record PublicStorefrontView(
    string Slug, string Name, string? Description, string Currency, string Locale,
    string? ActivityName, string? TemplateName, string BrandColor, string AccentColor,
    string FontFamily, string? LogoUrl, string? CoverImageUrl,
    IReadOnlyList<PublicStorefrontProduct> Products,
    IReadOnlyList<PublicStorefrontContact> Contacts,
    IReadOnlyList<PublicStorefrontDelivery> DeliveryRegions);

public sealed record PublicStorefrontProduct(
    Guid ProductId, string Slug, string Name, string? Description,
    decimal Price, string Currency, decimal? CompareAtPrice);

public sealed record PublicStorefrontContact(string MethodType, string Label, string Value, bool IsPrimary);

public sealed record PublicStorefrontDelivery(
    string RegionKey, string Name, decimal Fee, string Currency, short MinDays, short MaxDays);

internal sealed record StorefrontVisualIdentity(
    string BrandColor, string AccentColor, string FontFamily, string? LogoUrl, string? CoverImageUrl);
