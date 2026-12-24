using Matjari.Application.Tenancy;
using Matjari.Domain.Tenancy;

namespace Matjari.Infrastructure.Tenancy;

/// <summary>
/// Request-scoped tenant context. The API sets it only after resolving a verified
/// store host and validating the actor's membership and permissions.
/// </summary>
public sealed class TenantContext : ITenantContextAccessor
{
    public TenantId? TenantId { get; private set; }

    public void SetTenant(Guid storeId)
    {
        TenantId = Matjari.Domain.Tenancy.TenantId.From(storeId);
    }

    public void Clear()
    {
        TenantId = null;
    }
}
