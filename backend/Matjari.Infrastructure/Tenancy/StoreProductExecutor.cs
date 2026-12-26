using System.Text.Json;
using Matjari.Domain.Commerce;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>Tenant-safe product catalogue operations used by the merchant workspace.</summary>
public sealed class StoreProductExecutor(StoreAccessExecutor accessExecutor)
{
    public Task<IReadOnlyList<StoreProductView>> ListAsync(
        Guid userId, Guid storeId, string? status, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.read", async (db, ct) =>
        {
            var query = db.Products.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(product => product.Status == status);
            var products = await query.OrderByDescending(product => product.CreatedAt)
                .ThenBy(product => product.Name)
                .ToListAsync(ct);
            return (IReadOnlyList<StoreProductView>)products.Select(ToView).ToList();
        }, cancellationToken);

    public Task<StoreProductView> CreateAsync(
        Guid userId, Guid storeId, string slug, string name, string? description,
        decimal price, decimal? compareAtPrice, string? currency, string? sku,
        string attributesJson, string status, string? correlationId, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var defaultCurrency = await db.Stores.AsNoTracking()
                .Select(store => store.DefaultCurrency).SingleAsync(ct);
            var now = DateTimeOffset.UtcNow;
            var product = StoreProduct.Create(
                Guid.NewGuid(), storeId, slug, name, description, price, compareAtPrice,
                string.IsNullOrWhiteSpace(currency) ? defaultCurrency : currency,
                sku, attributesJson, status, now);
            db.Products.Add(product);
            if (product.Status == "active")
                await CompleteFirstProductStepAsync(db, now, ct);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "product.created", product.Id, now,
                correlationId, ipAddress, userAgent, new { product.Slug, product.Status }));
            await db.SaveChangesAsync(ct);
            return ToView(product);
        }, cancellationToken);

    public Task<StoreProductView?> UpdateAsync(
        Guid userId, Guid storeId, Guid productId, string slug, string name,
        string? description, decimal price, decimal? compareAtPrice, string? currency,
        string? sku, string attributesJson, string? correlationId, string? ipAddress,
        string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var product = await db.Products.SingleOrDefaultAsync(item => item.Id == productId, ct);
            if (product is null) return null;
            var defaultCurrency = await db.Stores.AsNoTracking()
                .Select(store => store.DefaultCurrency).SingleAsync(ct);
            var now = DateTimeOffset.UtcNow;
            product.Update(slug, name, description, price, compareAtPrice,
                string.IsNullOrWhiteSpace(currency) ? defaultCurrency : currency,
                sku, attributesJson, now);
            if (product.Status == "active")
                await CompleteFirstProductStepAsync(db, now, ct);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "product.updated", product.Id, now,
                correlationId, ipAddress, userAgent, new { product.Slug, product.Status }));
            await db.SaveChangesAsync(ct);
            return ToView(product);
        }, cancellationToken);

    public Task<StoreProductView?> ActivateAsync(
        Guid userId, Guid storeId, Guid productId, string? correlationId,
        string? ipAddress, string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var product = await db.Products.SingleOrDefaultAsync(item => item.Id == productId, ct);
            if (product is null) return null;
            var now = DateTimeOffset.UtcNow;
            product.Activate(now);
            await CompleteFirstProductStepAsync(db, now, ct);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "product.activated", product.Id, now,
                correlationId, ipAddress, userAgent, new { product.Slug }));
            await db.SaveChangesAsync(ct);
            return ToView(product);
        }, cancellationToken);

    public Task<bool> ArchiveAsync(
        Guid userId, Guid storeId, Guid productId, string? correlationId,
        string? ipAddress, string? userAgent, CancellationToken cancellationToken = default) =>
        accessExecutor.ExecuteAsync(userId, storeId, "store.manage", async (db, ct) =>
        {
            var product = await db.Products.SingleOrDefaultAsync(item => item.Id == productId, ct);
            if (product is null) return false;
            var now = DateTimeOffset.UtcNow;
            product.Archive(now);
            db.AuditEvents.Add(CreateAudit(userId, storeId, "product.archived", product.Id, now,
                correlationId, ipAddress, userAgent, new { product.Slug }));
            await db.SaveChangesAsync(ct);
            return true;
        }, cancellationToken);

    private static async Task CompleteFirstProductStepAsync(
        Matjari.Infrastructure.Persistence.MatjariDbContext db,
        DateTimeOffset now, CancellationToken cancellationToken)
    {
        var step = await db.StoreOnboardingSteps.SingleOrDefaultAsync(
            item => item.StepKey == "first_product", cancellationToken);
        if (step is null)
            throw new InvalidOperationException("The first product onboarding step is missing.");
        step.MarkCompleted(now);
    }

    private static AuditEvent CreateAudit(
        Guid userId, Guid storeId, string action, Guid productId, DateTimeOffset now,
        string? correlationId, string? ipAddress, string? userAgent, object metadata) =>
        new(Guid.NewGuid(), storeId, userId, action, "product", productId, now,
            correlationId, ipAddress, userAgent, JsonSerializer.Serialize(metadata));

    private static StoreProductView ToView(StoreProduct product)
    {
        using var document = JsonDocument.Parse(product.AttributesJson);
        return new StoreProductView(
            product.Id, product.Slug, product.Name, product.Description,
            product.Price, product.CompareAtPrice, product.Currency, product.Sku,
            document.RootElement.Clone(), product.Status, product.CreatedAt, product.UpdatedAt);
    }
}

public sealed record StoreProductView(
    Guid ProductId, string Slug, string Name, string? Description,
    decimal Price, decimal? CompareAtPrice, string Currency, string? Sku,
    JsonElement Attributes, string Status, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
