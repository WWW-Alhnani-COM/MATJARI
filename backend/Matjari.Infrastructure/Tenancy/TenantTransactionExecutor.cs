using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>
/// Runs tenant-owned database work inside a transaction after setting PostgreSQL's
/// transaction-local tenant context used by RLS policies.
/// </summary>
public sealed class TenantTransactionExecutor(
    MatjariDbContext dbContext,
    Matjari.Application.Tenancy.ITenantContext tenantContext)
{
    public async Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);

        var tenantId = tenantContext.TenantId
            ?? throw new InvalidOperationException("Tenant context is required for tenant-scoped database work.");

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            $"SELECT set_config('app.current_tenant_id', {tenantId.Value.ToString()}, true)",
            cancellationToken);

        var result = await operation(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
