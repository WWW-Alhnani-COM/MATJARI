using System.Security.Claims;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
namespace Matjari.API.Endpoints;
public static class MerchantStoreEndpoints
{
    public static IEndpointRouteBuilder MapMerchantStoreEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/merchant/stores/{storeId:guid}/overview", GetOverviewAsync)
            .WithTags("Merchant Stores")
            .RequireAuthorization("store.read");
        return endpoints;
    }

    private static async Task<IResult> GetOverviewAsync(
        Guid storeId, ClaimsPrincipal principal, StoreAccessExecutor accessExecutor, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var userId))
            return Results.Unauthorized();

        try
        {
            var overview = await accessExecutor.ExecuteAsync(
                userId,
                storeId,
                "store.read",
                (db, ct) => db.Stores.AsNoTracking()
                    .Where(store => store.Status == "active")
                    .Select(store => new StoreOverviewResponse(
                        store.Id, store.Slug, store.Name, store.Status, store.DefaultCurrency, store.DefaultLocale))
                    .SingleOrDefaultAsync(ct),
                cancellationToken);
            return overview is null ? Results.NotFound() : Results.Ok(overview);
        }
        catch (StoreAccessDeniedException)
        {
            return Results.Forbid();
        }
    }

    public sealed record StoreOverviewResponse(
        Guid StoreId, string Slug, string Name, string Status, string DefaultCurrency, string DefaultLocale);
}
