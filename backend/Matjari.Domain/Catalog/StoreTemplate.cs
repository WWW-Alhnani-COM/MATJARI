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
}
