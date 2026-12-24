using System.Text.Json;
using Matjari.Domain.Catalog;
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

    public sealed record StoreDesignView(
        string TemplateKey, string NameAr, string NameEn,
        string ActivityProfileKey, int Version,
        JsonElement TemplateDefinition, JsonElement DesignConfig);
}
