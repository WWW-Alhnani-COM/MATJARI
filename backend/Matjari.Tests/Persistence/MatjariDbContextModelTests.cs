using Matjari.Domain.Identity;
using Matjari.Domain.Catalog;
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
    [Fact]
    public void ActivityTaxonomyIsGlobalHierarchicalAndUniquelyKeyed()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var entity = context.Model.FindEntityType(typeof(ActivityCategory));
        Assert.NotNull(entity);
        Assert.Empty(entity!.GetDeclaredQueryFilters());

        var parentForeignKey = Assert.Single(
            entity.GetForeignKeys(),
            candidate => candidate.PrincipalEntityType.ClrType == typeof(ActivityCategory));
        Assert.Equal(new[] { "ParentId" }, parentForeignKey.Properties.Select(property => property.Name));
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(new[] { "Key" }) &&
            index.GetFilter() == "parent_id IS NULL");
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(new[] { "ParentId", "Key" }) &&
            index.GetFilter() == "parent_id IS NOT NULL");
    }

    [Fact]
    public void StoreActivitySelectionIsOptionalAndReferencesGlobalTaxonomy()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var entity = context.Model.FindEntityType(typeof(Store));
        Assert.NotNull(entity);
        Assert.Contains(entity!.GetProperties(), property =>
            property.Name == "ActivityCategoryId" && property.IsNullable);
        var foreignKey = Assert.Single(entity.GetForeignKeys(),
            candidate => candidate.PrincipalEntityType.ClrType == typeof(ActivityCategory));
        Assert.Equal(new[] { "ActivityCategoryId" }, foreignKey.Properties.Select(property => property.Name));
        Assert.Contains(entity.GetIndexes(), index =>
            index.Properties.Select(property => property.Name).SequenceEqual(new[] { "ActivityCategoryId" }));
    }

    [Fact]
    public void StoreDescriptionIsOptionalAndBounded()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var entity = context.Model.FindEntityType(typeof(Store));
        var description = entity!.FindProperty("Description");
        Assert.NotNull(description);
        Assert.True(description!.IsNullable);
        Assert.Equal(1000, description.GetMaxLength());
    }

    [Fact]
    public void MasterTemplateIsGlobalAndStoreDesignIsTenantScoped()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var template = context.Model.FindEntityType(typeof(StoreTemplate));
        var design = context.Model.FindEntityType(typeof(StoreDesign));
        Assert.NotNull(template);
        Assert.NotNull(design);
        Assert.Empty(template!.GetDeclaredQueryFilters());
        Assert.NotEmpty(design!.GetDeclaredQueryFilters());
        Assert.Contains(template.GetIndexes(), index => index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(new[] { "IsMaster" }) &&
            index.GetFilter() == "is_master = true");
        Assert.Contains(design.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(StoreTemplate));
        Assert.Contains(design.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(Store));
    }

    [Fact]
    public void MasterTemplateIsGlobalAndStoreDesignIsTenantScoped()
    {
        var options = new DbContextOptionsBuilder<MatjariDbContext>()
            .UseNpgsql("Host=localhost;Database=matjari;Username=matjari;Password=local-development-only")
            .Options;

        using var context = new MatjariDbContext(options, new TenantContext());
        var template = context.Model.FindEntityType(typeof(StoreTemplate));
        var design = context.Model.FindEntityType(typeof(StoreDesign));
        Assert.NotNull(template);
        Assert.NotNull(design);
        Assert.Empty(template!.GetDeclaredQueryFilters());
        Assert.NotEmpty(design!.GetDeclaredQueryFilters());
        Assert.Contains(template.GetIndexes(), index => index.IsUnique &&
            index.Properties.Select(property => property.Name).SequenceEqual(new[] { "IsMaster" }) &&
            index.GetFilter() == "is_master = true");
        Assert.Contains(design.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(StoreTemplate));
        Assert.Contains(design.GetForeignKeys(), foreignKey =>
            foreignKey.PrincipalEntityType.ClrType == typeof(Store));
    }

}
