using Matjari.Domain.Tenancy;
using Xunit;

namespace Matjari.Tests.Tenancy;

public sealed class TenantIdTests
{
    [Fact]
    public void From_RejectsEmptyGuid()
    {
        Assert.Throws<ArgumentException>(() => TenantId.From(Guid.Empty));
    }

    [Fact]
    public void From_PreservesNonEmptyGuid()
    {
        var expected = Guid.NewGuid();
        var tenantId = TenantId.From(expected);
        Assert.Equal(expected, tenantId.Value);
    }
}
