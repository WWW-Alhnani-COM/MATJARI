using Matjari.Domain.Tenancy;

namespace Matjari.Application.Tenancy;

/// <summary>Tenant resolved and authorized by the API boundary, never trusted from body input.</summary>
public interface ITenantContext
{
    TenantId TenantId { get; }
}
