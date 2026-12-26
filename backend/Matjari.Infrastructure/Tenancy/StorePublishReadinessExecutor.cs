using System.Text.Json;
using System.Text.RegularExpressions;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>
/// Evaluates publication readiness from persisted store data. Onboarding checklist
/// flags are intentionally not trusted as proof that a requirement has been met.
/// </summary>
public sealed class StorePublishReadinessExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<StorePublishReadiness?> GetReadinessAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read",
            (db, ct) => BuildReadinessAsync(db, storeId, ct), cancellationToken);

    public Task<StorePublicationResult?> PublishAsync(
        Guid userId,
        Guid storeId,
        string? correlationId,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            // Serialize publication attempts for the same store inside this transaction.
            await db.Database.ExecuteSqlInterpolatedAsync(
                $"SELECT pg_advisory_xact_lock(hashtextextended({storeId.ToString()}, 0))", ct);

            var store = await db.Stores.SingleOrDefaultAsync(ct);
            if (store is null) return null;

            var readiness = await BuildReadinessAsync(db, storeId, ct);
            if (readiness is null) return null;
            if (!readiness.CanPublish)
                throw new StoreNotReadyException(readiness);

            var now = DateTimeOffset.UtcNow;
            store.MarkPublished();
            db.AuditEvents.Add(new AuditEvent(
                Guid.NewGuid(), storeId, userId, "store.published", "store", storeId,
                now, correlationId, ipAddress, userAgent,
                JsonSerializer.Serialize(new { previousStatus = "draft", status = "active" })));
            await db.SaveChangesAsync(ct);

            return new StorePublicationResult(storeId, store.Slug, store.Status, now, readiness.Checks);
        }, cancellationToken);

    private static async Task<StorePublishReadiness?> BuildReadinessAsync(
        Matjari.Infrastructure.Persistence.MatjariDbContext db,
        Guid storeId,
        CancellationToken cancellationToken)
    {
        var store = await db.Stores.AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);
        if (store is null) return null;

        var activityReady = store.ActivityCategoryId is Guid activityId &&
            await db.ActivityCategories.AsNoTracking().AnyAsync(
                item => item.Id == activityId && item.IsActive && item.IsSelectable,
                cancellationToken);

        var design = await db.StoreDesigns.AsNoTracking()
            .SingleOrDefaultAsync(item => item.StoreId == storeId, cancellationToken);
        var templateReady = design is not null &&
            await db.StoreTemplates.AsNoTracking().AnyAsync(
                item => item.Id == design.TemplateId && item.IsActive,
                cancellationToken);

        var firstProductReady = await db.Products.AsNoTracking()
            .AnyAsync(product => product.Status == "active", cancellationToken);
        var contactReady = await db.StoreContactMethods.AsNoTracking()
            .AnyAsync(method => method.IsActive, cancellationToken);
        var deliveryReady = await db.StoreDeliveryRegions.AsNoTracking()
            .AnyAsync(region => region.IsActive, cancellationToken);

        var visualIdentityReady = false;
        var visualIdentityReason = "Set valid brand and accent colors in the visual identity settings.";
        if (design is not null)
        {
            try
            {
                using var document = JsonDocument.Parse(design.DesignConfigJson);
                if (document.RootElement.TryGetProperty("overrides", out var overrides) &&
                    overrides.ValueKind == JsonValueKind.Object &&
                    overrides.TryGetProperty("brandColor", out var brandColor) &&
                    overrides.TryGetProperty("accentColor", out var accentColor) &&
                    brandColor.ValueKind == JsonValueKind.String &&
                    accentColor.ValueKind == JsonValueKind.String &&
                    Regex.IsMatch(brandColor.GetString() ?? string.Empty, "^#[0-9A-F]{6}$") &&
                    Regex.IsMatch(accentColor.GetString() ?? string.Empty, "^#[0-9A-F]{6}$"))
                {
                    visualIdentityReady = true;
                    visualIdentityReason = "Validated brand and accent colors are saved.";
                }
            }
            catch (JsonException)
            {
                visualIdentityReason = "The saved visual identity configuration is invalid JSON.";
            }
        }

        var checks = new List<StorePublishReadinessCheck>
        {
            new("store_status", "Store status", store.Status == "draft",
                store.Status == "draft" ? "The store is still a draft and can be published." : "Only draft stores can be published."),
            new("activity", "Business activity", activityReady,
                activityReady ? "An active, selectable business activity is assigned." : "Select a valid active business activity."),
            new("store_identity", "Store identity", store.Name.Trim().Length is >= 2 and <= 160,
                store.Name.Trim().Length is >= 2 and <= 160 ? "The store name is valid." : "Provide a valid store name."),
            new("template", "Store template", templateReady,
                templateReady ? "An active store template is assigned." : "Choose an active store template."),
            new("visual_identity", "Visual identity", visualIdentityReady, visualIdentityReason),
            new("first_product", "First product", firstProductReady,
                firstProductReady ? "At least one active product is saved." : "Add and activate at least one product."),
            new("contact", "Contact methods", contactReady,
                contactReady ? "At least one active customer contact method is saved." : "Add at least one active contact method."),
            new("delivery", "Delivery settings", deliveryReady,
                deliveryReady ? "At least one active delivery region and fee is saved." : "Add at least one active delivery region and shipping fee."),
            new("preview", "Store preview", false,
                "A persisted preview validation workflow is not implemented yet.")
        };

        return new StorePublishReadiness(
            storeId,
            store.Status,
            store.Slug,
            store.Status == "draft" && checks.All(check => check.IsReady),
            checks);
    }
}

public sealed record StorePublishReadiness(
    Guid StoreId,
    string StoreStatus,
    string StoreSlug,
    bool CanPublish,
    IReadOnlyList<StorePublishReadinessCheck> Checks);

public sealed record StorePublishReadinessCheck(
    string Key,
    string Label,
    bool IsReady,
    string Message);

public sealed class StoreNotReadyException(StorePublishReadiness readiness)
    : InvalidOperationException("The store does not meet all publication requirements.")
{
    public StorePublishReadiness Readiness { get; } = readiness;
}

public sealed record StorePublicationResult(
    Guid StoreId,
    string StoreSlug,
    string Status,
    DateTimeOffset PublishedAt,
    IReadOnlyList<StorePublishReadinessCheck> Checks);
