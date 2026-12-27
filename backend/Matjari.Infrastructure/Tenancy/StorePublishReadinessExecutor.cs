using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Matjari.Domain.Catalog;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>
/// Evaluates publication readiness from persisted store data. Merchant-controlled
/// onboarding step flags are never treated as proof that a requirement is satisfied.
/// </summary>
public sealed class StorePublishReadinessExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<StorePublishReadiness?> GetReadinessAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read",
            (db, ct) => BuildReadinessAsync(db, storeId, ct), cancellationToken);

    public Task<StorePreviewResult?> GetPreviewAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var snapshot = await BuildPreviewSnapshotAsync(db, ct);
            if (snapshot is null) return null;
            var now = DateTimeOffset.UtcNow;
            var session = await db.StorePreviewSessions.AsNoTracking()
                .Where(item => item.ConfigurationFingerprint == snapshot.Fingerprint && item.ExpiresAt > now)
                .OrderByDescending(item => item.CreatedAt)
                .FirstOrDefaultAsync(ct);
            return session is null ? null : ToPreviewResult(session, snapshot);
        }, cancellationToken);

    public Task<StorePreviewResult?> CreatePreviewAsync(
        Guid userId, Guid storeId, string? correlationId, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var readiness = await BuildReadinessAsync(db, storeId, ct);
            if (readiness is null) return null;
            if (readiness.Checks.Any(check => check.Key != "preview" && check.IsRequired && !check.IsReady))
                throw new StoreNotReadyException(readiness);

            var snapshot = await BuildPreviewSnapshotAsync(db, ct);
            if (snapshot is null) return null;

            var now = DateTimeOffset.UtcNow;
            var session = StorePreviewSession.Create(
                Guid.NewGuid(), storeId, snapshot.Fingerprint, now, now.AddHours(24));
            db.StorePreviewSessions.Add(session);

            var step = await db.StoreOnboardingSteps.SingleOrDefaultAsync(
                item => item.StepKey == "preview", ct);
            if (step is null) throw new InvalidOperationException("The preview onboarding step is missing.");
            step.MarkCompleted(now);

            db.AuditEvents.Add(new AuditEvent(
                Guid.NewGuid(), storeId, userId, "store.preview_created", "store_preview",
                session.Id, now, correlationId, ipAddress, userAgent,
                JsonSerializer.Serialize(new
                {
                    session.ConfigurationFingerprint,
                    session.ExpiresAt,
                    productCount = snapshot.Products.Count,
                    contactMethodCount = snapshot.ContactMethods.Count,
                    deliveryRegionCount = snapshot.DeliveryRegions.Count
                })));
            await db.SaveChangesAsync(ct);
            return ToPreviewResult(session, snapshot);
        }, cancellationToken);

    public Task<StorePublicationResult?> PublishAsync(
        Guid userId,
        Guid storeId,
        string? correlationId,
        string? ipAddress,
        string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var store = await db.Stores.SingleOrDefaultAsync(ct);
            if (store is null) return null;

            var readiness = await BuildReadinessAsync(db, storeId, ct);
            if (readiness is null) return null;
            if (!readiness.CanPublish)
                throw new StoreNotReadyException(readiness);

            var now = DateTimeOffset.UtcNow;
            store.MarkPublished();
            var publishStep = await db.StoreOnboardingSteps.SingleOrDefaultAsync(
                item => item.StepKey == "publish", ct);
            if (publishStep is null)
                throw new InvalidOperationException("The publish onboarding step is missing.");
            publishStep.MarkCompleted(now);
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
        var store = await db.Stores.AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        if (store is null) return null;

        var activityReady = store.ActivityCategoryId is Guid activityId &&
            await db.ActivityCategories.AsNoTracking().AnyAsync(
                item => item.Id == activityId && item.IsActive &&
                    ((item.Level == 1 && item.ParentId == null) || item.IsSelectable),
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

        var previewSnapshot = await BuildPreviewSnapshotAsync(db, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var previewReady = previewSnapshot is not null &&
            await db.StorePreviewSessions.AsNoTracking().AnyAsync(
                session => session.ConfigurationFingerprint == previewSnapshot.Fingerprint &&
                           session.ExpiresAt > now,
                cancellationToken);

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
                contactReady ? "At least one active customer contact method is saved." : "Recommended: add at least one active contact method.", false),
            new("delivery", "Delivery settings", deliveryReady,
                deliveryReady ? "At least one active delivery region and fee is saved." : "Recommended: add at least one active delivery region and shipping fee.", false),
            new("preview", "Store preview", previewReady,
                previewReady ? "A current preview of the saved store configuration has been reviewed." : "Generate and review a preview after completing the other setup requirements.")
        };

        return new StorePublishReadiness(
            storeId,
            store.Status,
            store.Slug,
            store.Status == "draft" && checks.Where(check => check.IsRequired).All(check => check.IsReady),
            checks);
    }

    private static async Task<StorePreviewSnapshot?> BuildPreviewSnapshotAsync(
        Matjari.Infrastructure.Persistence.MatjariDbContext db,
        CancellationToken cancellationToken)
    {
        var store = await db.Stores.AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        if (store is null) return null;

        var design = await db.StoreDesigns.AsNoTracking()
            .SingleOrDefaultAsync(item => item.StoreId == store.Id, cancellationToken);
        var template = design is null ? null : await db.StoreTemplates.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == design.TemplateId, cancellationToken);

        var products = await db.Products.AsNoTracking()
            .Where(item => item.Status == "active")
            .OrderBy(item => item.Id)
            .Select(item => new StorePreviewProduct(item.Id, item.Slug, item.Name, item.Description, item.Price, item.Currency, item.AttributesJson))
            .ToListAsync(cancellationToken);
        var contactMethods = await db.StoreContactMethods.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderByDescending(item => item.IsPrimary).ThenBy(item => item.SortOrder).ThenBy(item => item.Id)
            .Select(item => new StorePreviewContact(item.Id, item.MethodType, item.Label, item.Value, item.IsPrimary))
            .ToListAsync(cancellationToken);
        var deliveryRegions = await db.StoreDeliveryRegions.AsNoTracking()
            .Where(item => item.IsActive)
            .OrderBy(item => item.RegionKey)
            .Select(item => new StorePreviewDelivery(item.Id, item.RegionKey, item.Name,
                item.Fee, item.Currency, item.MinDays, item.MaxDays))
            .ToListAsync(cancellationToken);

        var fingerprintPayload = JsonSerializer.SerializeToUtf8Bytes(new
        {
            store.Id,
            store.Slug,
            store.Name,
            store.Description,
            store.DefaultCurrency,
            store.DefaultLocale,
            store.ActivityCategoryId,
            template = template is null ? null : new
            {
                template.Id,
                template.Key,
                template.DefinitionJson,
                template.UpdatedAt
            },
            design = design is null ? null : new
            {
                design.TemplateId,
                design.ActivityProfileKey,
                design.DesignConfigJson,
                design.Version,
                design.UpdatedAt
            },
            products,
            contactMethods,
            deliveryRegions
        });
        var fingerprint = Convert.ToHexString(SHA256.HashData(fingerprintPayload)).ToLowerInvariant();
        return new StorePreviewSnapshot(fingerprint, store.Name, store.Slug, template?.Key,
            products, contactMethods, deliveryRegions);
    }

    private static StorePreviewResult ToPreviewResult(
        StorePreviewSession session, StorePreviewSnapshot snapshot) =>
        new(session.Id, snapshot.StoreName, snapshot.StoreSlug, snapshot.TemplateKey,
            session.ConfigurationFingerprint, session.CreatedAt, session.ExpiresAt,
            snapshot.Products, snapshot.ContactMethods, snapshot.DeliveryRegions);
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
    string Message,
    bool IsRequired = true);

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

public sealed record StorePreviewProduct(Guid ProductId, string Slug, string Name, string? Description, decimal Price, string Currency, string AttributesJson);
public sealed record StorePreviewContact(Guid ContactMethodId, string MethodType, string Label, string Value, bool IsPrimary);
public sealed record StorePreviewDelivery(Guid DeliveryRegionId, string RegionKey, string Name,
    decimal Fee, string Currency, short MinDays, short MaxDays);
public sealed record StorePreviewResult(
    Guid PreviewId, string StoreName, string StoreSlug, string? TemplateKey,
    string ConfigurationFingerprint, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt,
    IReadOnlyList<StorePreviewProduct> Products,
    IReadOnlyList<StorePreviewContact> ContactMethods,
    IReadOnlyList<StorePreviewDelivery> DeliveryRegions);

internal sealed record StorePreviewSnapshot(
    string Fingerprint, string StoreName, string StoreSlug, string? TemplateKey,
    IReadOnlyList<StorePreviewProduct> Products,
    IReadOnlyList<StorePreviewContact> ContactMethods,
    IReadOnlyList<StorePreviewDelivery> DeliveryRegions);
