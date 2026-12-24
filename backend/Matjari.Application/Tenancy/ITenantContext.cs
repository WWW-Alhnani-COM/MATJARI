using Matjari.Domain.Tenancy;

namespace Matjari.Application.Tenancy;

/// <summary>
/// Tenant resolved and authorized by the API boundary. A null value means no tenant
/// has been established; tenant-scoped persistence must fail closed in that state.
/// </summary>
public interface ITenantContext
{
    TenantId? TenantId { get; }
}
