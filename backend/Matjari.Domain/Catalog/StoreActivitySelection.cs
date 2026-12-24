namespace Matjari.Domain.Catalog;

public sealed class StoreActivitySelection
{
    private StoreActivitySelection() { }

    public StoreActivitySelection(Guid storeId, Guid activityCategoryId, DateTimeOffset selectedAt)
    {
        StoreId = storeId;
        ActivityCategoryId = activityCategoryId;
        SelectedAt = selectedAt;
    }

    public Guid StoreId { get; private set; }
    public Guid ActivityCategoryId { get; private set; }
    public DateTimeOffset SelectedAt { get; private set; }

    public void ChangeActivity(Guid activityCategoryId, DateTimeOffset selectedAt)
    {
        ActivityCategoryId = activityCategoryId;
        SelectedAt = selectedAt;
    }
}
