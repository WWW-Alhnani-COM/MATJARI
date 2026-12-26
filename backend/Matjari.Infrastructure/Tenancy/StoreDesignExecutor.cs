using System.Text.Json;
using Matjari.Domain.Catalog;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

public sealed class StoreDesignExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<StoreDesignView?> GetAsync(
        Guid userId, Guid storeId, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var design = await db.StoreDesigns.AsNoTracking()
                .SingleOrDefaultAsync(item => item.StoreId == storeId, ct);
            if (design is null) return null;

            var template = await db.StoreTemplates.AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == design.TemplateId && item.IsActive, ct);
            if (template is null) return null;

            using var definitionDocument = JsonDocument.Parse(template.DefinitionJson);
            using var configDocument = JsonDocument.Parse(design.DesignConfigJson);
            return new StoreDesignView(
                template.Key, template.NameAr, template.NameEn,
                design.ActivityProfileKey, design.Version,
                definitionDocument.RootElement.Clone(),
                configDocument.RootElement.Clone());
        }, cancellationToken);

    public Task<StoreDesignView?> SetVisualIdentityAsync(
        Guid userId, Guid storeId, string brandColor, string accentColor,
        string? fontFamily, string? logoUrl, string? coverImageUrl,
        string? correlationId, string? ipAddress, string? userAgent,
        CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var design = await db.StoreDesigns.SingleOrDefaultAsync(item => item.StoreId == storeId, ct);
            if (design is null) return null;
            var now = DateTimeOffset.UtcNow;
            design.SetVisualIdentity(brandColor, accentColor, fontFamily, logoUrl, coverImageUrl, now);

            var step = await db.StoreOnboardingSteps.SingleOrDefaultAsync(
                item => item.StepKey == "visual_identity", ct);
            if (step is null) throw new InvalidOperationException("The visual identity onboarding step is missing.");
            step.MarkCompleted(now);
            db.AuditEvents.Add(new AuditEvent(
                Guid.NewGuid(), storeId, userId, "store.visual_identity_updated", "store_design", storeId,
                now, correlationId, ipAddress, userAgent,
                JsonSerializer.Serialize(new { design.Version })));
            await db.SaveChangesAsync(ct);

            var template = await db.StoreTemplates.AsNoTracking()
                .SingleOrDefaultAsync(item => item.Id == design.TemplateId && item.IsActive, ct);
            if (template is null) return null;
            using var definitionDocument = JsonDocument.Parse(template.DefinitionJson);
            using var configDocument = JsonDocument.Parse(design.DesignConfigJson);
            return new StoreDesignView(
                template.Key, template.NameAr, template.NameEn, design.ActivityProfileKey,
                design.Version, definitionDocument.RootElement.Clone(), configDocument.RootElement.Clone());
        }, cancellationToken);

    public sealed record StoreDesignView(
        string TemplateKey, string NameAr, string NameEn,
        string ActivityProfileKey, int Version,
        JsonElement TemplateDefinition, JsonElement DesignConfig);
}
