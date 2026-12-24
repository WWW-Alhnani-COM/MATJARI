namespace Matjari.Application.Tenancy;
/// <summary>Mutable request-scoped tenant context controlled only by trusted API boundary components.</summary>
public interface ITenantContextAccessor : ITenantContext
{
    void SetTenant(Guid storeId);
    void Clear();
}
