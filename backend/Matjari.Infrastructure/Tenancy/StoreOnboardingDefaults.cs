using Matjari.Domain.Identity;

namespace Matjari.Infrastructure.Tenancy;

public static class StoreOnboardingDefaults
{
    public static IReadOnlyList<StoreOnboardingStep> Create(Guid storeId, DateTimeOffset now) =>
    [
        new(storeId, "store_created", 0, "completed", true, now, now),
        new(storeId, "activity", 1, "pending", true, now),
        new(storeId, "store_identity", 2, "pending", true, now),
        new(storeId, "template", 3, "pending", true, now),
        new(storeId, "visual_identity", 4, "pending", true, now),
        new(storeId, "first_product", 5, "pending", true, now),
        new(storeId, "contact", 6, "pending", false, now),
        new(storeId, "delivery", 7, "pending", false, now),
        new(storeId, "preview", 8, "pending", true, now),
        new(storeId, "publish", 9, "pending", true, now)
    ];
}
