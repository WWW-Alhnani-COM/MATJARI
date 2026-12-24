using Matjari.Infrastructure.Tenancy;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class TenantContextTests
{
    [Fact]
    public void TenantContextStartsWithoutTenant()
    {
        var context = new TenantContext();

        Assert.Null(context.TenantId);
    }

    [Fact]
    public void SetTenantRejectsEmptyStoreId()
    {
        var context = new TenantContext();

        Assert.Throws<ArgumentException>(() => context.SetTenant(Guid.Empty));
        Assert.Null(context.TenantId);
    }

    [Fact]
    public void ClearRemovesPreviouslySetTenant()
    {
        var context = new TenantContext();
        var storeId = Guid.NewGuid();

        context.SetTenant(storeId);
        context.Clear();

        Assert.Null(context.TenantId);
    }
}
