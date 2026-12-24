using Matjari.Application.Tenancy;
using Matjari.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
namespace Matjari.Infrastructure.Tenancy;
/// <summary>
/// Uses the narrow PostgreSQL verified-host SELECT policy to map a public host before
/// a tenant context exists. It never trusts a caller-supplied store identifier.
/// </summary>
public sealed class StoreHostResolver(MatjariDbContext dbContext) : IStoreHostResolver
{
    public async Task<Guid?> ResolveStoreIdAsync(string? host, CancellationToken cancellationToken = default)
    {
        if (!StoreHostnameNormalizer.TryNormalize(host, out var normalizedHost)) return null;
        return await dbContext.StoreDomains
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(domain => domain.Hostname == normalizedHost &&
                domain.VerificationStatus == "verified" &&
                domain.SslStatus == "active")
            .Select(domain => (Guid?)domain.StoreId)
            .SingleOrDefaultAsync(cancellationToken);
    }
}
