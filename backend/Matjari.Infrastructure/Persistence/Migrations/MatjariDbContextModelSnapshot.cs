using Matjari.Domain.Identity;
using Matjari.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
namespace Matjari.Infrastructure.Persistence.Migrations;
[DbContext(typeof(MatjariDbContext))]
public sealed class MatjariDbContextModelSnapshot : ModelSnapshot
{
    public static void BuildSnapshotModel(ModelBuilder modelBuilder) => new MatjariDbContextModelSnapshot().BuildModel(modelBuilder);
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.16").HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
        modelBuilder.Entity<User>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string?>("NormalizedEmail").HasMaxLength(320).HasColumnName("normalized_email").HasColumnType("character varying(320)");
            b.Property<string?>("NormalizedPhone").HasMaxLength(32).HasColumnName("normalized_phone").HasColumnType("character varying(32)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.Property<string?>("PasswordHash").HasMaxLength(512).HasColumnName("password_hash").HasColumnType("character varying(512)");
            b.Property<DateTimeOffset?>("EmailVerifiedAt").HasColumnName("email_verified_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("NormalizedEmail").IsUnique().HasFilter("\"normalized_email\" IS NOT NULL");
            b.HasIndex("NormalizedPhone").IsUnique().HasFilter("\"normalized_phone\" IS NOT NULL");
            b.ToTable("users", t => t.HasCheckConstraint("ck_users_identifier_present", "\"normalized_email\" IS NOT NULL OR \"normalized_phone\" IS NOT NULL"));
        });
        modelBuilder.Entity<AuditEvent>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("ActorUserId").HasColumnName("actor_user_id").HasColumnType("uuid");
            b.Property<string>("Action").IsRequired().HasMaxLength(120).HasColumnName("action").HasColumnType("character varying(120)");
            b.Property<string>("ResourceType").IsRequired().HasMaxLength(80).HasColumnName("resource_type").HasColumnType("character varying(80)");
            b.Property<Guid>("ResourceId").HasColumnName("resource_id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("OccurredAt").HasColumnName("occurred_at").HasColumnType("timestamp with time zone");
            b.Property<string?>("CorrelationId").HasMaxLength(128).HasColumnName("correlation_id").HasColumnType("character varying(128)");
            b.Property<string?>("IpAddress").HasMaxLength(64).HasColumnName("ip_address").HasColumnType("character varying(64)");
            b.Property<string?>("UserAgent").HasMaxLength(512).HasColumnName("user_agent").HasColumnType("character varying(512)");
            b.Property<string>("MetadataJson").IsRequired().HasColumnName("metadata").HasColumnType("jsonb");
            b.HasKey("Id"); b.HasIndex("ActorUserId"); b.HasIndex("StoreId", "OccurredAt"); b.HasIndex("StoreId", "ActorUserId", "OccurredAt");
            b.ToTable("audit_events");
        });
        modelBuilder.Entity<StoreOnboardingStep>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("StepKey").IsRequired().HasMaxLength(64).HasColumnName("step_key").HasColumnType("character varying(64)");
            b.Property<int>("SortOrder").HasColumnName("sort_order").HasColumnType("integer");
            b.Property<string>("Status").IsRequired().HasMaxLength(24).HasColumnName("status").HasColumnType("character varying(24)");
            b.Property<bool>("IsRequired").HasColumnName("is_required").HasColumnType("boolean");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("CompletedAt").HasColumnName("completed_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "StepKey");
            b.HasIndex("StoreId", "SortOrder").IsUnique();
            b.HasIndex("StoreId", "Status");
            b.ToTable("store_onboarding_steps");
        });
        modelBuilder.Entity<ActivityCategory>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<Guid?>("ParentId").HasColumnName("parent_id").HasColumnType("uuid");
            b.Property<string>("Key").IsRequired().HasMaxLength(80).HasColumnName("key").HasColumnType("character varying(80)");
            b.Property<short>("Level").HasColumnName("level").HasColumnType("smallint");
            b.Property<string>("NameAr").IsRequired().HasMaxLength(160).HasColumnName("name_ar").HasColumnType("character varying(160)");
            b.Property<string>("NameEn").IsRequired().HasMaxLength(160).HasColumnName("name_en").HasColumnType("character varying(160)");
            b.Property<string?>("DescriptionAr").HasMaxLength(500).HasColumnName("description_ar").HasColumnType("character varying(500)");
            b.Property<string?>("DescriptionEn").HasMaxLength(500).HasColumnName("description_en").HasColumnType("character varying(500)");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<bool>("IsSelectable").HasColumnName("is_selectable").HasColumnType("boolean");
            b.Property<int>("SortOrder").HasColumnName("sort_order").HasColumnType("integer");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("ParentId");
            b.HasIndex("Key").IsUnique().HasFilter("parent_id IS NULL");
            b.HasIndex("ParentId", "Key").IsUnique().HasFilter("parent_id IS NOT NULL");
            b.HasIndex("Level", "IsActive", "SortOrder");
            b.ToTable("activity_categories", t =>
            {
                t.HasCheckConstraint("ck_activity_categories_level", "level BETWEEN 1 AND 3");
                t.HasCheckConstraint("ck_activity_categories_parent_level", "(level = 1 AND parent_id IS NULL) OR (level IN (2, 3) AND parent_id IS NOT NULL)");
                t.HasCheckConstraint("ck_activity_categories_key", "key ~ '^[a-z0-9]+(-[a-z0-9]+)*
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.Property<string>("TokenHash").IsRequired().HasMaxLength(64).HasColumnName("token_hash").HasColumnType("character varying(64)");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("ExpiresAt").HasColumnName("expires_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("LastSeenAt").HasColumnName("last_seen_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("RevokedAt").HasColumnName("revoked_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("ExpiresAt");
            b.HasIndex("TokenHash").IsUnique();
            b.HasIndex("UserId");
            b.ToTable("user_sessions", t => t.HasCheckConstraint("ck_user_sessions_expiry_after_creation", "\"expires_at\" > \"created_at\""));
        });
        modelBuilder.Entity<Store>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("DefaultCurrency").IsRequired().HasMaxLength(3).HasColumnName("default_currency").HasColumnType("character varying(3)");
            b.Property<string>("DefaultLocale").IsRequired().HasMaxLength(16).HasColumnName("default_locale").HasColumnType("character varying(16)");
            b.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnName("name").HasColumnType("character varying(160)");
            b.Property<string>("Slug").IsRequired().HasMaxLength(80).HasColumnName("slug").HasColumnType("character varying(80)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasIndex("Slug").IsUnique();
            b.ToTable("stores", t => { t.HasCheckConstraint("ck_stores_currency_uppercase", "\"default_currency\" = upper(\"default_currency\")"); t.HasCheckConstraint("ck_stores_slug_lowercase", "\"slug\" = lower(\"slug\")"); });
        });
        modelBuilder.Entity<StoreOwnership>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid"); b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("OwnershipType").IsRequired().HasMaxLength(32).HasColumnName("ownership_type").HasColumnType("character varying(32)");
            b.HasKey("StoreId", "UserId"); b.HasIndex("StoreId").IsUnique().HasFilter("\"ownership_type\" = 'primary'"); b.HasIndex("UserId").IsUnique().HasFilter("\"ownership_type\" = 'primary'");
            b.ToTable("store_ownerships", t => t.HasCheckConstraint("ck_store_ownerships_type", "\"ownership_type\" IN ('primary', 'co_owner')"));
        });
        modelBuilder.Entity<StoreMembership>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("StoreId", "UserId").IsUnique(); b.HasIndex("UserId");
            b.ToTable("store_memberships", t => t.HasCheckConstraint("ck_store_memberships_status", "\"status\" IN ('invited', 'active', 'suspended', 'removed')"));
        });
        modelBuilder.Entity<Role>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("Key").IsRequired().HasMaxLength(80).HasColumnName("key").HasColumnType("character varying(80)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnName("name").HasColumnType("character varying(120)");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Scope").IsRequired().HasMaxLength(32).HasColumnName("scope").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("StoreId", "Key").IsUnique(); b.ToTable("roles");
        });
        modelBuilder.Entity<Permission>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Description").IsRequired().HasMaxLength(300).HasColumnName("description").HasColumnType("character varying(300)");
            b.Property<string>("Key").IsRequired().HasMaxLength(120).HasColumnName("key").HasColumnType("character varying(120)");
            b.HasKey("Id"); b.HasIndex("Key").IsUnique(); b.ToTable("permissions");
        });
        modelBuilder.Entity<MembershipRole>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("MembershipId").HasColumnName("membership_id").HasColumnType("uuid");
            b.Property<Guid>("RoleId").HasColumnName("role_id").HasColumnType("uuid");
            b.HasKey("StoreId", "MembershipId", "RoleId"); b.HasIndex("StoreId", "RoleId"); b.ToTable("membership_roles");
        });
        modelBuilder.Entity<RolePermission>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("RoleId").HasColumnName("role_id").HasColumnType("uuid");
            b.Property<Guid>("PermissionId").HasColumnName("permission_id").HasColumnType("uuid");
            b.HasKey("StoreId", "RoleId", "PermissionId"); b.HasIndex("PermissionId"); b.ToTable("role_permissions");
        });
        modelBuilder.Entity<StoreDomain>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Hostname").IsRequired().HasMaxLength(253).HasColumnName("hostname").HasColumnType("character varying(253)");
            b.Property<string>("SslStatus").IsRequired().HasMaxLength(32).HasColumnName("ssl_status").HasColumnType("character varying(32)");
            b.Property<string>("VerificationStatus").IsRequired().HasMaxLength(32).HasColumnName("verification_status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("Hostname").IsUnique();
            b.ToTable("store_domains", t => { t.HasCheckConstraint("ck_store_domains_hostname_lowercase", "\"hostname\" = lower(\"hostname\")"); t.HasCheckConstraint("ck_store_domains_ssl_status", "\"ssl_status\" IN ('pending', 'active', 'failed', 'not_configured')"); t.HasCheckConstraint("ck_store_domains_verification_status", "\"verification_status\" IN ('pending', 'verified', 'failed')"); });
        });
        modelBuilder.Entity<AuditEvent>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<AuditEvent>().HasOne<User>().WithMany().HasForeignKey("ActorUserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOnboardingStep>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<ActivityCategory>().HasOne<ActivityCategory>().WithMany().HasForeignKey("ParentId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<UserSession>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOwnership>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOwnership>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreMembership>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreMembership>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<Role>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<MembershipRole>().HasOne<StoreMembership>().WithMany().HasForeignKey("StoreId", "MembershipId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<MembershipRole>().HasOne<Role>().WithMany().HasForeignKey("StoreId", "RoleId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<RolePermission>().HasOne<Role>().WithMany().HasForeignKey("StoreId", "RoleId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<RolePermission>().HasOne<Permission>().WithMany().HasForeignKey("PermissionId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDomain>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
    }
}
");
                t.HasCheckConstraint("ck_activity_categories_names", "length(btrim(name_ar)) > 0 AND length(btrim(name_en)) > 0");
            });
        });
        modelBuilder.Entity<UserSession>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.Property<string>("TokenHash").IsRequired().HasMaxLength(64).HasColumnName("token_hash").HasColumnType("character varying(64)");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("ExpiresAt").HasColumnName("expires_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("LastSeenAt").HasColumnName("last_seen_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset?>("RevokedAt").HasColumnName("revoked_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("ExpiresAt");
            b.HasIndex("TokenHash").IsUnique();
            b.HasIndex("UserId");
            b.ToTable("user_sessions", t => t.HasCheckConstraint("ck_user_sessions_expiry_after_creation", "\"expires_at\" > \"created_at\""));
        });
        modelBuilder.Entity<Store>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("DefaultCurrency").IsRequired().HasMaxLength(3).HasColumnName("default_currency").HasColumnType("character varying(3)");
            b.Property<string>("DefaultLocale").IsRequired().HasMaxLength(16).HasColumnName("default_locale").HasColumnType("character varying(16)");
            b.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnName("name").HasColumnType("character varying(160)");
            b.Property<string>("Slug").IsRequired().HasMaxLength(80).HasColumnName("slug").HasColumnType("character varying(80)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasIndex("Slug").IsUnique();
            b.ToTable("stores", t => { t.HasCheckConstraint("ck_stores_currency_uppercase", "\"default_currency\" = upper(\"default_currency\")"); t.HasCheckConstraint("ck_stores_slug_lowercase", "\"slug\" = lower(\"slug\")"); });
        });
        modelBuilder.Entity<StoreOwnership>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid"); b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("OwnershipType").IsRequired().HasMaxLength(32).HasColumnName("ownership_type").HasColumnType("character varying(32)");
            b.HasKey("StoreId", "UserId"); b.HasIndex("StoreId").IsUnique().HasFilter("\"ownership_type\" = 'primary'"); b.HasIndex("UserId").IsUnique().HasFilter("\"ownership_type\" = 'primary'");
            b.ToTable("store_ownerships", t => t.HasCheckConstraint("ck_store_ownerships_type", "\"ownership_type\" IN ('primary', 'co_owner')"));
        });
        modelBuilder.Entity<StoreMembership>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.Property<Guid>("UserId").HasColumnName("user_id").HasColumnType("uuid");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("StoreId", "UserId").IsUnique(); b.HasIndex("UserId");
            b.ToTable("store_memberships", t => t.HasCheckConstraint("ck_store_memberships_status", "\"status\" IN ('invited', 'active', 'suspended', 'removed')"));
        });
        modelBuilder.Entity<Role>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<string>("Key").IsRequired().HasMaxLength(80).HasColumnName("key").HasColumnType("character varying(80)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnName("name").HasColumnType("character varying(120)");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Scope").IsRequired().HasMaxLength(32).HasColumnName("scope").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("StoreId", "Key").IsUnique(); b.ToTable("roles");
        });
        modelBuilder.Entity<Permission>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Description").IsRequired().HasMaxLength(300).HasColumnName("description").HasColumnType("character varying(300)");
            b.Property<string>("Key").IsRequired().HasMaxLength(120).HasColumnName("key").HasColumnType("character varying(120)");
            b.HasKey("Id"); b.HasIndex("Key").IsUnique(); b.ToTable("permissions");
        });
        modelBuilder.Entity<MembershipRole>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("MembershipId").HasColumnName("membership_id").HasColumnType("uuid");
            b.Property<Guid>("RoleId").HasColumnName("role_id").HasColumnType("uuid");
            b.HasKey("StoreId", "MembershipId", "RoleId"); b.HasIndex("StoreId", "RoleId"); b.ToTable("membership_roles");
        });
        modelBuilder.Entity<RolePermission>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("RoleId").HasColumnName("role_id").HasColumnType("uuid");
            b.Property<Guid>("PermissionId").HasColumnName("permission_id").HasColumnType("uuid");
            b.HasKey("StoreId", "RoleId", "PermissionId"); b.HasIndex("PermissionId"); b.ToTable("role_permissions");
        });
        modelBuilder.Entity<StoreDomain>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<string>("Hostname").IsRequired().HasMaxLength(253).HasColumnName("hostname").HasColumnType("character varying(253)");
            b.Property<string>("SslStatus").IsRequired().HasMaxLength(32).HasColumnName("ssl_status").HasColumnType("character varying(32)");
            b.Property<string>("VerificationStatus").IsRequired().HasMaxLength(32).HasColumnName("verification_status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasAlternateKey("StoreId", "Id"); b.HasIndex("Hostname").IsUnique();
            b.ToTable("store_domains", t => { t.HasCheckConstraint("ck_store_domains_hostname_lowercase", "\"hostname\" = lower(\"hostname\")"); t.HasCheckConstraint("ck_store_domains_ssl_status", "\"ssl_status\" IN ('pending', 'active', 'failed', 'not_configured')"); t.HasCheckConstraint("ck_store_domains_verification_status", "\"verification_status\" IN ('pending', 'verified', 'failed')"); });
        });
        modelBuilder.Entity<AuditEvent>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<AuditEvent>().HasOne<User>().WithMany().HasForeignKey("ActorUserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOnboardingStep>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<UserSession>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOwnership>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreOwnership>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreMembership>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreMembership>().HasOne<User>().WithMany().HasForeignKey("UserId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<Role>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<MembershipRole>().HasOne<StoreMembership>().WithMany().HasForeignKey("StoreId", "MembershipId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<MembershipRole>().HasOne<Role>().WithMany().HasForeignKey("StoreId", "RoleId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<RolePermission>().HasOne<Role>().WithMany().HasForeignKey("StoreId", "RoleId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<RolePermission>().HasOne<Permission>().WithMany().HasForeignKey("PermissionId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDomain>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
    }
}
