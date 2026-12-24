namespace Matjari.Domain.Catalog;

public sealed class ActivityCategory
{
    private ActivityCategory() { }

    public ActivityCategory(
        Guid id, Guid? parentId, string key, short level,
        string nameAr, string nameEn, string? descriptionAr, string? descriptionEn,
        bool isActive, bool isSelectable, int sortOrder, DateTimeOffset now)
    {
        Id = id; ParentId = parentId; Key = key; Level = level;
        NameAr = nameAr; NameEn = nameEn; DescriptionAr = descriptionAr; DescriptionEn = descriptionEn;
        IsActive = isActive; IsSelectable = isSelectable; SortOrder = sortOrder;
        CreatedAt = now; UpdatedAt = now;
    }

    public Guid Id { get; private set; }
    public Guid? ParentId { get; private set; }
    public string Key { get; private set; } = null!;
    public short Level { get; private set; }
    public string NameAr { get; private set; } = null!;
    public string NameEn { get; private set; } = null!;
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }
    public bool IsActive { get; private set; }
    public bool IsSelectable { get; private set; }
    public int SortOrder { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
}
