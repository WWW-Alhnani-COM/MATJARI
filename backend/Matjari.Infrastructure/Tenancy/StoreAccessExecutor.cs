using Matjari.Application.Tenancy;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Matjari.Infrastructure.Tenancy;
/// <summary>
/// Validates account status, store status, primary ownership or active membership permission,
/// then performs tenant data work in the same transaction that sets the PostgreSQL RLS context.
/// </summary>
public sealed class StoreAccessExecutor(
    MatjariDbContext dbContext,
    ITenantContextAccessor tenantContext,
    TenantTransactionExecutor transactionExecutor)
{
    public async Task<bool> HasPermissionAsync(
        Guid userId, Guid storeId, string permissionKey, CancellationToken cancellationToken = default)
    {
        ValidateArguments(userId, storeId, permissionKey);
        tenantContext.SetTenant(storeId);
        try
        {
            return await transactionExecutor.ExecuteAsync(
                ct => HasPermissionWithinTenantAsync(userId, permissionKey, ct), cancellationToken);
        }
        finally
        {
            tenantContext.Clear();
        }
    }

    public async Task<TResult> ExecuteAsync<TResult>(
        Guid userId,
        Guid storeId,
        string permissionKey,
        Func<MatjariDbContext, CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ValidateArguments(userId, storeId, permissionKey);
        ArgumentNullException.ThrowIfNull(operation);
        tenantContext.SetTenant(storeId);
        try
        {
            return await transactionExecutor.ExecuteAsync(async ct =>
            {
                if (permissionKey == "store.manage")
                {
                    // Serialize store configuration writes with publication and permission changes
                    // before authorization is evaluated, preventing stale permission checks.
                    await dbContext.Database.ExecuteSqlInterpolatedAsync(
                        $"SELECT pg_advisory_xact_lock(hashtextextended({storeId.ToString()}, 0))", ct);
                }
                if (!await HasPermissionWithinTenantAsync(userId, permissionKey, ct))
                    throw new StoreAccessDeniedException();
                return await operation(dbContext, ct);
            }, cancellationToken);
        }
        finally
        {
            tenantContext.Clear();
        }
    }

    private async Task<bool> HasPermissionWithinTenantAsync(
        Guid userId, string permissionKey, CancellationToken cancellationToken)
    {
        var activeUser = await dbContext.Users.AsNoTracking()
            .AnyAsync(user => user.Id == userId && user.Status == "active", cancellationToken);
        if (!activeUser) return false;

        var activeStore = await dbContext.Stores.AsNoTracking()
            .AnyAsync(store => store.Status == "draft" || store.Status == "active", cancellationToken);
        if (!activeStore) return false;

        var isPrimaryOwner = await dbContext.StoreOwnerships.AsNoTracking()
            .AnyAsync(owner => owner.UserId == userId && owner.OwnershipType == "primary", cancellationToken);
        if (isPrimaryOwner) return true;

        var permissionQuery =
            from membership in dbContext.StoreMemberships.AsNoTracking()
            join membershipRole in dbContext.MembershipRoles.AsNoTracking()
                on new { membership.StoreId, MembershipId = membership.Id }
                equals new { membershipRole.StoreId, membershipRole.MembershipId }
            join role in dbContext.Roles.AsNoTracking()
                on new { membershipRole.StoreId, membershipRole.RoleId }
                equals new { role.StoreId, RoleId = role.Id }
            join rolePermission in dbContext.RolePermissions.AsNoTracking()
                on new { role.StoreId, RoleId = role.Id }
                equals new { rolePermission.StoreId, rolePermission.RoleId }
            join permission in dbContext.Permissions.AsNoTracking()
                on rolePermission.PermissionId equals permission.Id
            where membership.UserId == userId &&
                membership.Status == "active" &&
                role.Scope == "store" &&
                permission.Key == permissionKey
            select membership.Id;

        return await permissionQuery.AnyAsync(cancellationToken);
    }

    private static void ValidateArguments(Guid userId, Guid storeId, string permissionKey)
    {
        if (userId == Guid.Empty) throw new ArgumentException("User identifier is required.", nameof(userId));
        if (storeId == Guid.Empty) throw new ArgumentException("Store identifier is required.", nameof(storeId));
        ArgumentException.ThrowIfNullOrWhiteSpace(permissionKey);
    }
}
