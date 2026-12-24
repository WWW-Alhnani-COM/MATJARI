using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Matjari.Infrastructure.Persistence.Configurations;
internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users", table => table.HasCheckConstraint("ck_users_identifier_present", "\"normalized_email\" IS NOT NULL OR \"normalized_phone\" IS NOT NULL"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.NormalizedEmail).HasColumnName("normalized_email").HasMaxLength(320);
        builder.Property(x => x.NormalizedPhone).HasColumnName("normalized_phone").HasMaxLength(32);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(32).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(512);
        builder.Property(x => x.EmailVerifiedAt).HasColumnName("email_verified_at");
        builder.HasIndex(x => x.NormalizedEmail).IsUnique().HasFilter("\"normalized_email\" IS NOT NULL");
        builder.HasIndex(x => x.NormalizedPhone).IsUnique().HasFilter("\"normalized_phone\" IS NOT NULL");
    }
}
internal sealed class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("stores", table => { table.HasCheckConstraint("ck_stores_slug_lowercase", "\"slug\" = lower(\"slug\")"); table.HasCheckConstraint("ck_stores_currency_uppercase", "\"default_currency\" = upper(\"default_currency\")"); });
        builder.HasKey(x => x.Id); builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(1000);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(32).IsRequired();
        builder.Property(x => x.DefaultCurrency).HasColumnName("default_currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.DefaultLocale).HasColumnName("default_locale").HasMaxLength(16).IsRequired();
        builder.Property(x => x.ActivityCategoryId).HasColumnName("activity_category_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired(); builder.HasIndex(x => x.Slug).IsUnique();
        builder.HasOne<Matjari.Domain.Catalog.ActivityCategory>().WithMany().HasForeignKey(x => x.ActivityCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class StoreOwnershipConfiguration : IEntityTypeConfiguration<StoreOwnership>
{
    public void Configure(EntityTypeBuilder<StoreOwnership> builder)
    {
        builder.ToTable("store_ownerships", table => table.HasCheckConstraint("ck_store_ownerships_type", "\"ownership_type\" IN ('primary', 'co_owner')"));
        builder.HasKey(x => new { x.StoreId, x.UserId }); builder.Property(x => x.StoreId).HasColumnName("store_id"); builder.Property(x => x.UserId).HasColumnName("user_id");
        builder.Property(x => x.OwnershipType).HasColumnName("ownership_type").HasMaxLength(32).IsRequired(); builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.HasIndex(x => x.StoreId).IsUnique().HasFilter("\"ownership_type\" = 'primary'");
        builder.HasIndex(x => x.UserId).IsUnique().HasFilter("\"ownership_type\" = 'primary'");
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class StoreMembershipConfiguration : IEntityTypeConfiguration<StoreMembership>
{
    public void Configure(EntityTypeBuilder<StoreMembership> builder)
    {
        builder.ToTable("store_memberships", table => table.HasCheckConstraint("ck_store_memberships_status", "\"status\" IN ('invited', 'active', 'suspended', 'removed')"));
        builder.HasKey(x => x.Id); builder.Property(x => x.Id).HasColumnName("id"); builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.UserId).HasColumnName("user_id"); builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(32).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired(); builder.HasAlternateKey(x => new { x.StoreId, x.Id });
        builder.HasIndex(x => new { x.StoreId, x.UserId }).IsUnique();
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("roles"); builder.HasKey(x => x.Id); builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id"); builder.Property(x => x.Key).HasColumnName("key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired(); builder.Property(x => x.Scope).HasColumnName("scope").HasMaxLength(32).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired(); builder.HasAlternateKey(x => new { x.StoreId, x.Id });
        builder.HasIndex(x => new { x.StoreId, x.Key }).IsUnique();
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("permissions"); builder.HasKey(x => x.Id); builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Key).HasColumnName("key").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(300).IsRequired(); builder.HasIndex(x => x.Key).IsUnique();
    }
}
internal sealed class MembershipRoleConfiguration : IEntityTypeConfiguration<MembershipRole>
{
    public void Configure(EntityTypeBuilder<MembershipRole> builder)
    {
        builder.ToTable("membership_roles"); builder.HasKey(x => new { x.StoreId, x.MembershipId, x.RoleId });
        builder.Property(x => x.StoreId).HasColumnName("store_id"); builder.Property(x => x.MembershipId).HasColumnName("membership_id"); builder.Property(x => x.RoleId).HasColumnName("role_id");
        builder.HasOne<StoreMembership>().WithMany().HasForeignKey(x => new { x.StoreId, x.MembershipId }).HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Role>().WithMany().HasForeignKey(x => new { x.StoreId, x.RoleId }).HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("role_permissions"); builder.HasKey(x => new { x.StoreId, x.RoleId, x.PermissionId });
        builder.Property(x => x.StoreId).HasColumnName("store_id"); builder.Property(x => x.RoleId).HasColumnName("role_id"); builder.Property(x => x.PermissionId).HasColumnName("permission_id");
        builder.HasOne<Role>().WithMany().HasForeignKey(x => new { x.StoreId, x.RoleId }).HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Permission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class StoreDomainConfiguration : IEntityTypeConfiguration<StoreDomain>
{
    public void Configure(EntityTypeBuilder<StoreDomain> builder)
    {
        builder.ToTable("store_domains", table => { table.HasCheckConstraint("ck_store_domains_hostname_lowercase", "\"hostname\" = lower(\"hostname\")"); table.HasCheckConstraint("ck_store_domains_verification_status", "\"verification_status\" IN ('pending', 'verified', 'failed')"); table.HasCheckConstraint("ck_store_domains_ssl_status", "\"ssl_status\" IN ('pending', 'active', 'failed', 'not_configured')"); });
        builder.HasKey(x => x.Id); builder.Property(x => x.Id).HasColumnName("id"); builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.Hostname).HasColumnName("hostname").HasMaxLength(253).IsRequired();
        builder.Property(x => x.VerificationStatus).HasColumnName("verification_status").HasMaxLength(32).IsRequired();
        builder.Property(x => x.SslStatus).HasColumnName("ssl_status").HasMaxLength(32).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired(); builder.HasAlternateKey(x => new { x.StoreId, x.Id }); builder.HasIndex(x => x.Hostname).IsUnique();
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class AuditEventConfiguration : IEntityTypeConfiguration<AuditEvent>
{
 public void Configure(EntityTypeBuilder<AuditEvent> builder)
 {
  builder.ToTable("audit_events"); builder.HasKey(x => x.Id);
  builder.Property(x => x.Id).HasColumnName("id"); builder.Property(x => x.StoreId).HasColumnName("store_id");
  builder.Property(x => x.ActorUserId).HasColumnName("actor_user_id");
  builder.Property(x => x.Action).HasColumnName("action").HasMaxLength(120).IsRequired();
  builder.Property(x => x.ResourceType).HasColumnName("resource_type").HasMaxLength(80).IsRequired();
  builder.Property(x => x.ResourceId).HasColumnName("resource_id"); builder.Property(x => x.OccurredAt).HasColumnName("occurred_at").IsRequired();
  builder.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasMaxLength(128);
  builder.Property(x => x.IpAddress).HasColumnName("ip_address").HasMaxLength(64);
  builder.Property(x => x.UserAgent).HasColumnName("user_agent").HasMaxLength(512);
  builder.Property(x => x.MetadataJson).HasColumnName("metadata").HasColumnType("jsonb").IsRequired();
  builder.HasIndex(x => new { x.StoreId, x.OccurredAt }); builder.HasIndex(x => new { x.StoreId, x.ActorUserId, x.OccurredAt }); builder.HasIndex(x => x.ActorUserId);
  builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
  builder.HasOne<User>().WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.Restrict);
 }
}

internal sealed class StoreOnboardingStepConfiguration : IEntityTypeConfiguration<StoreOnboardingStep>
{
    public void Configure(EntityTypeBuilder<StoreOnboardingStep> builder)
    {
        builder.ToTable("store_onboarding_steps");
        builder.HasKey(x => new { x.StoreId, x.StepKey });
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.StepKey).HasColumnName("step_key").HasMaxLength(64).IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(24).IsRequired();
        builder.Property(x => x.IsRequired).HasColumnName("is_required");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at");
        builder.HasIndex(x => new { x.StoreId, x.SortOrder }).IsUnique();
        builder.HasIndex(x => new { x.StoreId, x.Status });
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}
