using System.Security.Claims;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Matjari.API.Endpoints;

/// <summary>Merchant APIs for tenant-owned customer contact channels and delivery pricing regions.</summary>
public static class MerchantStoreSetupEndpoints
{
    public static IEndpointRouteBuilder MapMerchantStoreSetupEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var contacts = endpoints.MapGroup("/api/v1/merchant/stores/{storeId:guid}/contact-methods")
            .WithTags("Merchant Store Setup").RequireAuthorization();
        contacts.MapGet("/", ListContactMethodsAsync).RequireAuthorization("store.read");
        contacts.MapPost("/", CreateContactMethodAsync).RequireAuthorization("store.manage");
        contacts.MapPut("/{methodId:guid}", UpdateContactMethodAsync).RequireAuthorization("store.manage");
        contacts.MapPost("/{methodId:guid}/deactivate", DeactivateContactMethodAsync).RequireAuthorization("store.manage");

        var delivery = endpoints.MapGroup("/api/v1/merchant/stores/{storeId:guid}/delivery-regions")
            .WithTags("Merchant Store Setup").RequireAuthorization();
        delivery.MapGet("/", ListDeliveryRegionsAsync).RequireAuthorization("store.read");
        delivery.MapPost("/", CreateDeliveryRegionAsync).RequireAuthorization("store.manage");
        delivery.MapPut("/{regionId:guid}", UpdateDeliveryRegionAsync).RequireAuthorization("store.manage");
        delivery.MapPost("/{regionId:guid}/deactivate", DeactivateDeliveryRegionAsync).RequireAuthorization("store.manage");
        return endpoints;
    }

    private static async Task<IResult> ListContactMethodsAsync(
        Guid storeId, ClaimsPrincipal principal, StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        return Results.Ok(await executor.ListContactMethodsAsync(userId, storeId, cancellationToken));
    }

    private static async Task<IResult> CreateContactMethodAsync(
        Guid storeId, CreateContactMethodRequest request, HttpContext context, ClaimsPrincipal principal,
        StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var method = await executor.CreateContactMethodAsync(
                userId, storeId, request.MethodType ?? string.Empty, request.Label ?? string.Empty,
                request.Value ?? string.Empty, request.SortOrder, request.IsPrimary,
                context.TraceIdentifier, context.Connection.RemoteIpAddress?.ToString(),
                context.Request.Headers.UserAgent.ToString(), cancellationToken);
            return Results.Created($"/api/v1/merchant/stores/{storeId}/contact-methods/{method.ContactMethodId}", method);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["contactMethod"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "Only one active primary contact method is allowed per store." });
        }
    }

    private static async Task<IResult> UpdateContactMethodAsync(
        Guid storeId, Guid methodId, UpdateContactMethodRequest request, HttpContext context,
        ClaimsPrincipal principal, StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var method = await executor.UpdateContactMethodAsync(
                userId, storeId, methodId, request.Label ?? string.Empty, request.Value ?? string.Empty,
                request.SortOrder, request.IsPrimary, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return method is null ? Results.NotFound() : Results.Ok(method);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["contactMethod"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "Only one active primary contact method is allowed per store." });
        }
    }

    private static async Task<IResult> DeactivateContactMethodAsync(
        Guid storeId, Guid methodId, HttpContext context, ClaimsPrincipal principal,
        StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var deactivated = await executor.DeactivateContactMethodAsync(
            userId, storeId, methodId, context.TraceIdentifier,
            context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
            cancellationToken);
        return deactivated ? Results.NoContent() : Results.NotFound();
    }

    private static async Task<IResult> ListDeliveryRegionsAsync(
        Guid storeId, ClaimsPrincipal principal, StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        return Results.Ok(await executor.ListDeliveryRegionsAsync(userId, storeId, cancellationToken));
    }

    private static async Task<IResult> CreateDeliveryRegionAsync(
        Guid storeId, CreateDeliveryRegionRequest request, HttpContext context,
        ClaimsPrincipal principal, StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var region = await executor.CreateDeliveryRegionAsync(
                userId, storeId, request.RegionKey ?? string.Empty, request.Name ?? string.Empty,
                request.Fee, request.Currency, request.MinDays, request.MaxDays,
                context.TraceIdentifier, context.Connection.RemoteIpAddress?.ToString(),
                context.Request.Headers.UserAgent.ToString(), cancellationToken);
            return Results.Created($"/api/v1/merchant/stores/{storeId}/delivery-regions/{region.DeliveryRegionId}", region);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["deliveryRegion"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "A delivery region with this key already exists in the store." });
        }
    }

    private static async Task<IResult> UpdateDeliveryRegionAsync(
        Guid storeId, Guid regionId, UpdateDeliveryRegionRequest request, HttpContext context,
        ClaimsPrincipal principal, StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var region = await executor.UpdateDeliveryRegionAsync(
                userId, storeId, regionId, request.RegionKey ?? string.Empty,
                request.Name ?? string.Empty, request.Fee, request.Currency,
                request.MinDays, request.MaxDays, context.TraceIdentifier,
                context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
                cancellationToken);
            return region is null ? Results.NotFound() : Results.Ok(region);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["deliveryRegion"] = [exception.Message] });
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Results.Conflict(new { error = "A delivery region with this key already exists in the store." });
        }
    }

    private static async Task<IResult> DeactivateDeliveryRegionAsync(
        Guid storeId, Guid regionId, HttpContext context, ClaimsPrincipal principal,
        StoreSetupExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var deactivated = await executor.DeactivateDeliveryRegionAsync(
            userId, storeId, regionId, context.TraceIdentifier,
            context.Connection.RemoteIpAddress?.ToString(), context.Request.Headers.UserAgent.ToString(),
            cancellationToken);
        return deactivated ? Results.NoContent() : Results.NotFound();
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    public sealed record CreateContactMethodRequest(string? MethodType, string? Label, string? Value, int SortOrder, bool IsPrimary);
    public sealed record UpdateContactMethodRequest(string? Label, string? Value, int SortOrder, bool IsPrimary);
    public sealed record CreateDeliveryRegionRequest(string? RegionKey, string? Name, decimal Fee, string? Currency, short MinDays, short MaxDays);
    public sealed record UpdateDeliveryRegionRequest(string? RegionKey, string? Name, decimal Fee, string? Currency, short MinDays, short MaxDays);
}
