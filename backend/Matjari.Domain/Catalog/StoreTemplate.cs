using System.Text.Json;
using System.Text.RegularExpressions;

namespace Matjari.Domain.Catalog;

public sealed class StoreTemplate
{
    private StoreTemplate() { }

    public StoreTemplate(
        Guid id, string key, string nameAr, string nameEn,
        string? descriptionAr, string? descriptionEn,
        bool isActive, bool isMaster, string definitionJson,
        DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        Id = id; Key = key; NameAr = nameAr; NameEn = nameEn;
        DescriptionAr = descriptionAr; DescriptionEn = descriptionEn;
        IsActive = isActive; IsMaster = isMaster; DefinitionJson = definitionJson;
        CreatedAt = createdAt; UpdatedAt = updatedAt;
    }

    public Guid Id { get; private set; }
    public string Key { get; private set; } = null!;
    public string NameAr { get; private set; } = null!;
    public string NameEn { get; private set; } = null!;
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsMaster { get; private set; }
    public string DefinitionJson { get; private set; } = null!;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
}

public sealed class StoreDesign
{
    private StoreDesign() { }

    public StoreDesign(Guid storeId, Guid templateId, string activityProfileKey, string designConfigJson, int version, DateTimeOffset updatedAt)
    {
        StoreId = storeId; TemplateId = templateId; ActivityProfileKey = activityProfileKey;
        DesignConfigJson = designConfigJson; Version = version; UpdatedAt = updatedAt;
    }

    public Guid StoreId { get; private set; }
    public Guid TemplateId { get; private set; }
    public string ActivityProfileKey { get; private set; } = null!;
    public string DesignConfigJson { get; private set; } = null!;
    public int Version { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void SetProfile(Guid templateId, string activityProfileKey, DateTimeOffset updatedAt)
    {
        if (templateId == Guid.Empty) throw new ArgumentException("Template is required.", nameof(templateId));
        ArgumentException.ThrowIfNullOrWhiteSpace(activityProfileKey);
        if (TemplateId != templateId || ActivityProfileKey != activityProfileKey)
        {
            TemplateId = templateId;
            ActivityProfileKey = activityProfileKey;
            Version++;
            UpdatedAt = updatedAt;
        }
    }

    public void SetVisualIdentity(
        string brandColor, string accentColor, string? fontFamily,
        string? logoUrl, string? coverImageUrl, DateTimeOffset updatedAt)
    {
        var normalizedBrandColor = NormalizeColor(brandColor, nameof(brandColor));
        var normalizedAccentColor = NormalizeColor(accentColor, nameof(accentColor));
        var normalizedFont = string.IsNullOrWhiteSpace(fontFamily) ? null : fontFamily.Trim();
        if (normalizedFont is not null &&
            normalizedFont is not ("Cairo" or "Tajawal" or "IBM Plex Sans Arabic" or "Inter"))
            throw new ArgumentException("Choose a supported store font family.", nameof(fontFamily));
        var normalizedLogoUrl = NormalizeOptionalUrl(logoUrl, nameof(logoUrl));
        var normalizedCoverUrl = NormalizeOptionalUrl(coverImageUrl, nameof(coverImageUrl));
        var configuration = JsonSerializer.Serialize(new
        {
            overrides = new
            {
                brandColor = normalizedBrandColor,
                accentColor = normalizedAccentColor,
                fontFamily = normalizedFont,
                logoUrl = normalizedLogoUrl,
                coverImageUrl = normalizedCoverUrl
            }
        });
        if (DesignConfigJson != configuration)
        {
            DesignConfigJson = configuration;
            Version++;
            UpdatedAt = updatedAt;
        }
    }

    private static string NormalizeColor(string value, string parameterName)
    {
        var color = (value ?? string.Empty).Trim().ToUpperInvariant();
        if (!Regex.IsMatch(color, "^#[0-9A-F]{6}$"))
            throw new ArgumentException("Colors must use the #RRGGBB hexadecimal format.", parameterName);
        return color;
    }

    private static string? NormalizeOptionalUrl(string? value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var normalized = value.Trim();
        if (!Uri.TryCreate(normalized, UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("https" or "http") || string.IsNullOrWhiteSpace(uri.Host))
            throw new ArgumentException("Logo and cover image must use a complete HTTP or HTTPS URL.", parameterName);
        return normalized;
    }
}
