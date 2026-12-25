using System.Security.Claims;
using Matjari.Domain.Commerce;
using Matjari.Infrastructure.Commerce;

namespace Matjari.API.Endpoints;

public static class MerchantOrderEndpoints
{
    public static IEndpointRouteBuilder MapMerchantOrderEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/merchant/stores/{storeId:guid}/orders")
            .WithTags("Merchant Orders").RequireAuthorization();
        group.MapGet("/", ListAsync).RequireAuthorization("orders.read");
        group.MapGet("/{orderId:guid}", GetAsync).RequireAuthorization("orders.read");
        group.MapGet("/{orderId:guid}/history", GetHistoryAsync).RequireAuthorization("orders.read");
        group.MapPost("/{orderId:guid}/transitions", TransitionAsync).RequireAuthorization("orders.manage");

        var statuses = endpoints.MapGroup("/api/v1/merchant/stores/{storeId:guid}/order-statuses")
            .WithTags("Merchant Order Statuses").RequireAuthorization();
        statuses.MapGet("/", ListStatusesAsync).RequireAuthorization("orders.read");
        statuses.MapPost("/", CreateStatusAsync).RequireAuthorization("orders.manage");
        statuses.MapPut("/{statusId:guid}", UpdateStatusAsync).RequireAuthorization("orders.manage");
        statuses.MapDelete("/{statusId:guid}", DeactivateStatusAsync).RequireAuthorization("orders.manage");
        return endpoints;
    }

    private static async Task<IResult> ListAsync(
        Guid storeId, int? page, int? pageSize, OrderStatus? status, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var currentPage = page ?? 1;
        var currentPageSize = pageSize ?? 25;
        if (currentPage < 1 || currentPageSize is < 1 or > 100 ||
            (long)(currentPage - 1) * currentPageSize > int.MaxValue)
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["pagination"] = ["Page must be positive, pageSize must be between 1 and 100, and the resulting offset must be supported."]
            });
        var items = await executor.ListAsync(userId, storeId, currentPage, currentPageSize, status, cancellationToken);
        return Results.Ok(new { page = currentPage, pageSize = currentPageSize, items });
    }

    private static async Task<IResult> GetAsync(
        Guid storeId, Guid orderId, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var order = await executor.GetAsync(userId, storeId, orderId, cancellationToken);
        return order is null ? Results.NotFound() : Results.Ok(order);
    }

    private static async Task<IResult> GetHistoryAsync(
        Guid storeId, Guid orderId, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var history = await executor.GetHistoryAsync(userId, storeId, orderId, cancellationToken);
        return history is null ? Results.NotFound() : Results.Ok(history);
    }

    private static async Task<IResult> TransitionAsync(
        Guid storeId, Guid orderId, TransitionOrderRequest request, HttpContext context,
        ClaimsPrincipal principal, OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        if (request.RequestKey == Guid.Empty)
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["requestKey"] = ["A non-empty idempotency requestKey is required."]
            });
        if (!Enum.IsDefined(request.Status))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["status"] = ["Select a supported order status."]
            });
        if (request.Note?.Length > 500)
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["note"] = ["The reason cannot exceed 500 characters."]
            });
        try
        {
            var result = await executor.TransitionAsync(userId, storeId, orderId,
                request.Status, request.MerchantStatusId, request.RequestKey, request.Note, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        }
        catch (InvalidOrderStatusException exception)
        {
            return Results.Conflict(new { error = exception.Message, traceId = context.TraceIdentifier });
        }
        catch (OrderIdempotencyConflictException exception)
        {
            return Results.Conflict(new { error = exception.Message, traceId = context.TraceIdentifier });
        }
    }

    private static async Task<IResult> ListStatusesAsync(
        Guid storeId, ClaimsPrincipal principal, OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        return Results.Ok(await executor.ListMerchantStatusesAsync(userId, storeId, cancellationToken));
    }

    private static async Task<IResult> CreateStatusAsync(
        Guid storeId, CreateMerchantStatusRequest request, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        if (!Enum.IsDefined(request.Phase))
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["phase"] = ["Select a canonical lifecycle phase."]
            });
        try
        {
            var status = await executor.CreateMerchantStatusAsync(userId, storeId,
                request.Key, request.ArabicLabel, request.EnglishLabel,
                request.Phase, request.SortOrder, cancellationToken);
            return Results.Created($"/api/v1/merchant/stores/{storeId}/order-statuses/{status.StatusId}", status);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = [exception.Message] });
        }
    }

    private static async Task<IResult> UpdateStatusAsync(
        Guid storeId, Guid statusId, UpdateMerchantStatusRequest request, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        try
        {
            var status = await executor.UpdateMerchantStatusAsync(userId, storeId, statusId,
                request.ArabicLabel, request.EnglishLabel, request.SortOrder, cancellationToken);
            return status is null ? Results.NotFound() : Results.Ok(status);
        }
        catch (ArgumentException exception)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["status"] = [exception.Message] });
        }
    }

    private static async Task<IResult> DeactivateStatusAsync(
        Guid storeId, Guid statusId, ClaimsPrincipal principal,
        OrderLifecycleExecutor executor, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(principal, out var userId)) return Results.Unauthorized();
        var deactivated = await executor.DeactivateMerchantStatusAsync(userId, storeId, statusId, cancellationToken);
        return deactivated ? Results.NoContent() : Results.NotFound();
    }

    private static bool TryGetUserId(ClaimsPrincipal principal, out Guid userId) =>
        Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    public sealed record TransitionOrderRequest(
        OrderStatus Status, Guid? MerchantStatusId, Guid RequestKey, string? Note);
    public sealed record CreateMerchantStatusRequest(
        string Key, string ArabicLabel, string EnglishLabel, OrderLifecyclePhase Phase, int SortOrder);
    public sealed record UpdateMerchantStatusRequest(string ArabicLabel, string EnglishLabel, int SortOrder);
}
