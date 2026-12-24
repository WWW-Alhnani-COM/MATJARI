using Matjari.Domain.Identity;
using Matjari.Infrastructure.Persistence;
using Matjari.Infrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Matjari.Tests.Persistence;

public sealed class MatjariDbContextModelTests
{
    [Fact]
    public void MembershipRoleUsesCompositeMembershipForeignKey()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var entity = context.Model.FindEntityType(typeof(MembershipRole));
        Assert.NotNull(entity);

        var foreignKey = Assert.Single(
            entity!.GetForeignKeys(),
            candidate => candidate.PrincipalEntityType.ClrType == typeof(StoreMembership));

        Assert.Equal(new[] { "StoreId", "MembershipId" }, foreignKey.Properties.Select(property => property.Name));
        Assert.Equal(new[] { "StoreId", "Id" }, foreignKey.PrincipalKey.Properties.Select(property => property.Name));
    }

    [Fact]
    public void TenantOwnedEntitiesHaveGlobalQueryFilters()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());

        Assert.NotEmpty(context.Model.FindEntityType(typeof(Store))!.GetDeclaredQueryFilters());
        Assert.NotEmpty(context.Model.FindEntityType(typeof(StoreMembership))!.GetDeclaredQueryFilters());
        Assert.NotEmpty(context.Model.FindEntityType(typeof(StoreDomain))!.GetDeclaredQueryFilters());
        Assert.NotEmpty(context.Model.FindEntityType(typeof(StoreOnboardingStep))!.GetDeclaredQueryFilters());
        Assert.NotEmpty(context.Model.FindEntityType(typeof(Role))!.GetDeclaredQueryFilters());
    }
}
