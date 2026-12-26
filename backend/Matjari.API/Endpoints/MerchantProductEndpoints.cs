using System.Security.Claims;
using System.Text.Json;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Matjari.API.Endpoints;

/// <summary>Merchant-facing product catalogue API; every operation is scoped to the authenticated store tenant.</summary>
public static class MerchantProductEndpoints
{
    public static IEndpointRouteBuilder MapMerchantProductEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/merchant/stores/{storeId:guid}/products")
            .WithTags("Merchant Products").RequireAuthorization();
        group.MapGet("/", ListAsync).RequireAuthorization("store.read");
        group.MapPost("/", CreateAsync).RequireAuthorization("store.manage");
        group.MapPut("/{productId:guid}", UpdateAsync).RequireAuthorization("store.manage");
        group.MapPost("/{productId:guid}/activate", ActivateAsync).RequireAuthorization("store.manage");
        group.MapPost("/{productId:guid}/archive", ArchiveAsync).RequireAuthorization("store.manage");
        return endpoints;
    }

    private static async Task<IResult> ListAsync(
        Guid storeId, string? status, ClaimsPrincipal principal,
        StoreProductExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        if (!string.IsNullOrWhiteSpace(status) && status is not ("draft" or "active" or "archived"))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["Status must be draft, active, or archived."] });
        var products = await executor.ListAsync(userId, storeId, status, cancellationToken);
        return Results.Ok(products);
    }

    private static async Task<IResult> CreateAsync(
        Guid storeId, CreateProductRequest request, HttpContext context, ClaimsPrincipal principal,
        StoreProductExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var status = string.IsNullOrWhiteSpace(request.Status) ? "active" : request.Status.Trim().ToLowerInvariant();
        if (status is not ("draft" or "active"))
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = ["New products can be draft or active."] });
        try
        {
            var product = await executor.CreateAsync(
                userId, storeId, request.Slug ?? string.Empty, request.Name ?? string.Empty,
                request.Description, request.Price, request.CompareAtPrice, request.Currency,
                request.Sku, GetAttributesJson(request.Attributes), status, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return Results.Created($"/api/v1/merchant/stores/{storeId}/products/{product.ProductId}", product);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["product"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "A product with this slug or SKU already exists in this store." });
        }
    }

    private static async Task<IResult> UpdateAsync(
        Guid storeId, Guid productId, UpdateProductRequest request, HttpContext context,
        ClaimsPrincipal principal, StoreProductExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var product = await executor.UpdateAsync(
                userId, storeId, productId, request.Slug ?? string.Empty, request.Name ?? string.Empty,
                request.Description, request.Price, request.CompareAtPrice, request.Currency,
                request.Sku, GetAttributesJson(request.Attributes), context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return product is null ? Results.NotFound() : Results.Ok(product);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["product"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "A product with this slug or SKU already exists in this store." });
        }
    }

    private static async Task<IResult> ActivateAsync(
        Guid storeId, Guid productId, HttpContext context, ClaimsPrincipal principal,
        StoreProductExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var product = await executor.ActivateAsync(
                userId, storeId, productId, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return product is null ? Results.NotFound() : Results.Ok(product);
        }
        catch (InvalidOperationException exception)
        {
            return Results.Conflict(new { error = exception.Message });
        }
    }

    private static async Task<IResult> ArchiveAsync(
        Guid storeId, Guid productId, HttpContext context, ClaimsPrincipal principal,
        StoreProductExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var archived = await executor.ArchiveAsync(
            userId, storeId, productId, context.TraceIdentifier,
            context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
            cancellationToken);
        return archived ? Results.NoContent() : Results.NotFound();
    }

    private static string GetAttributesJson(JsonElement attributes) =>
        attributes.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null ? "{}" : attributes.GetRawText();

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    public sealed record CreateProductRequest(
        string? Slug, string? Name, string? Description, decimal Price,
        decimal? CompareAtPrice, string? Currency, string? Sku,
        JsonElement Attributes, string? Status);

    public sealed record UpdateProductRequest(
        string? Slug, string? Name, string? Description, decimal Price,
        decimal? CompareAtPrice, string? Currency, string? Sku,
        JsonElement Attributes);
}
