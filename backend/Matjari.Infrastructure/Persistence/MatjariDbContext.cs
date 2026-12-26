using Matjari.Application.Tenancy;
using Matjari.Domain.Identity;
using Matjari.Domain.Catalog;
using Matjari.Domain.Commerce;
using Microsoft.EntityFrameworkCore;
namespace Matjari.Infrastructure.Persistence;
public sealed class MatjariDbContext(DbContextOptions<MatjariDbContext> options, ITenantContext tenantContext) : DbContext(options)
{
    private Guid CurrentTenantId => tenantContext.TenantId?.Value ?? Guid.Empty;
    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<Store> Stores => Set<Store>();
    public DbSet<StoreOwnership> StoreOwnerships => Set<StoreOwnership>();
    public DbSet<StoreMembership> StoreMemberships => Set<StoreMembership>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<MembershipRole> MembershipRoles => Set<MembershipRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<StoreDomain> StoreDomains => Set<StoreDomain>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<StoreOnboardingStep> StoreOnboardingSteps => Set<StoreOnboardingStep>();
    public DbSet<ActivityCategory> ActivityCategories => Set<ActivityCategory>();
    public DbSet<StoreTemplate> StoreTemplates => Set<StoreTemplate>();
    public DbSet<StoreDesign> StoreDesigns => Set<StoreDesign>();
    public DbSet<MerchantOrderStatus> MerchantOrderStatuses => Set<MerchantOrderStatus>();
    public DbSet<OrderRecord> Orders => Set<OrderRecord>();
    public DbSet<OrderStatusHistoryRecord> OrderStatusHistory => Set<OrderStatusHistoryRecord>();
    public DbSet<StoreProduct> Products => Set<StoreProduct>();
    public DbSet<StoreContactMethod> StoreContactMethods => Set<StoreContactMethod>();
    public DbSet<StoreDeliveryRegion> StoreDeliveryRegions => Set<StoreDeliveryRegion>();
    public DbSet<StorePreviewSession> StorePreviewSessions => Set<StorePreviewSession>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MatjariDbContext).Assembly);
        // Query filters are guardrails only. RLS and server authorization remain mandatory.
        // Domain resolution/platform administration must use narrowly scoped, explicitly authorized operations.
        modelBuilder.Entity<Store>().HasQueryFilter(entity => entity.Id == CurrentTenantId);
        modelBuilder.Entity<StoreOwnership>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreMembership>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<Role>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<MembershipRole>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<RolePermission>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreDomain>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<AuditEvent>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreOnboardingStep>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreDesign>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<MerchantOrderStatus>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<OrderRecord>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreProduct>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreContactMethod>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StoreDeliveryRegion>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        modelBuilder.Entity<StorePreviewSession>().HasQueryFilter(entity => entity.StoreId == CurrentTenantId);
        base.OnModelCreating(modelBuilder);
    }
}
