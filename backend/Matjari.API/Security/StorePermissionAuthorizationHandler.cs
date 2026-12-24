using System.Security.Claims;
using Matjari.Infrastructure.Tenancy;
using Microsoft.AspNetCore.Authorization;
namespace Matjari.API.Security;
public sealed class StorePermissionAuthorizationHandler(StoreAccessExecutor storeAccessExecutor)
    : AuthorizationHandler<StorePermissionRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context, StorePermissionRequirement requirement)
    {
        if (context.Resource is not HttpContext httpContext ||
            !Guid.TryParse(context.User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId) ||
            !httpContext.Request.RouteValues.TryGetValue("storeId", out var rawStoreId) ||
            !Guid.TryParse(rawStoreId?.ToString(), out var storeId))
            return;

        if (await storeAccessExecutor.HasPermissionAsync(
            userId, storeId, requirement.PermissionKey, httpContext.RequestAborted))
        {
            context.Succeed(requirement);
        }
    }
}
