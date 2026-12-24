using Matjari.Application.Tenancy;
namespace Matjari.API.Middleware;
/// <summary>Establishes a request tenant only from a verified, TLS-active host mapping.</summary>
public sealed class StoreHostResolutionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IStoreHostResolver resolver, ITenantContextAccessor tenantContext)
    {
        tenantContext.Clear();
        var path = context.Request.Path;
        if (path.StartsWithSegments("/health") || path.StartsWithSegments("/api/v1/auth"))
        {
            await next(context);
            return;
        }
        var storeId = await resolver.ResolveStoreIdAsync(context.Request.Host.Host, context.RequestAborted);
        if (storeId.HasValue) tenantContext.SetTenant(storeId.Value);
        try { await next(context); }
        finally { tenantContext.Clear(); }
    }
}
