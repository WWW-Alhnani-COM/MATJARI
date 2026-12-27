using Matjari.Infrastructure.Tenancy;

namespace Matjari.API.Endpoints;

public static class PublicStorefrontEndpoints
{
    public static IEndpointRouteBuilder MapPublicStorefrontEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/v1/storefront/{slug}", GetAsync)
            .WithTags("Public Storefront")
            .AllowAnonymous();
        return endpoints;
    }

    private static async Task<IResult> GetAsync(
        string slug, PublicStorefrontExecutor storefrontExecutor, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 80)
            return Results.NotFound();

        var storefront = await storefrontExecutor.GetAsync(slug, cancellationToken);
        return storefront is null
            ? Results.NotFound(new { error = "Storefront was not found or is not published." })
            : Results.Ok(storefront);
    }
}
