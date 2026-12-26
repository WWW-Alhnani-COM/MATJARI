using Matjari.Domain.Identity;
using Matjari.Domain.Catalog;
using Matjari.Domain.Commerce;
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
        modelBuilder.Entity<MerchantOrderStatus>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Key").IsRequired().HasMaxLength(50).HasColumnName("key").HasColumnType("character varying(50)");
            b.Property<string>("ArabicLabel").IsRequired().HasMaxLength(80).HasColumnName("arabic_label").HasColumnType("character varying(80)");
            b.Property<string>("EnglishLabel").IsRequired().HasMaxLength(80).HasColumnName("english_label").HasColumnType("character varying(80)");
            b.Property<OrderLifecyclePhase>("Phase").HasConversion<short>().HasColumnName("phase").HasColumnType("smallint");
            b.Property<int>("SortOrder").HasColumnName("sort_order").HasColumnType("integer");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "Key").IsUnique();
            b.HasIndex("StoreId", "Phase", "SortOrder");
            b.ToTable("merchant_order_statuses");
        });
        modelBuilder.Entity<OrderRecord>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<OrderStatus>("Status").HasConversion<string>().IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.Property<Guid?>("MerchantStatusId").HasColumnName("merchant_status_id").HasColumnType("uuid");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "CreatedAt");
            b.HasIndex("StoreId", "Status", "CreatedAt");
            b.HasIndex("StoreId", "MerchantStatusId").HasFilter("merchant_status_id IS NOT NULL");
            b.ToTable("orders");
        });
        modelBuilder.Entity<OrderStatusHistoryRecord>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<Guid>("OrderId").HasColumnName("order_id").HasColumnType("uuid");
            b.Property<OrderStatus?>("FromStatus").HasConversion<string>().HasMaxLength(32).HasColumnName("from_status").HasColumnType("character varying(32)");
            b.Property<OrderStatus>("ToStatus").HasConversion<string>().IsRequired().HasMaxLength(32).HasColumnName("to_status").HasColumnType("character varying(32)");
            b.Property<Guid?>("MerchantStatusId").HasColumnName("merchant_status_id").HasColumnType("uuid");
            b.Property<Guid?>("ActorUserId").HasColumnName("actor_user_id").HasColumnType("uuid");
            b.Property<Guid?>("RequestKey").HasColumnName("request_key").HasColumnType("uuid");
            b.Property<DateTimeOffset>("OccurredAt").HasColumnName("occurred_at").HasColumnType("timestamp with time zone");
            b.Property<string?>("Note").HasMaxLength(500).HasColumnName("note").HasColumnType("character varying(500)");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "OrderId", "OccurredAt");
            b.HasIndex("StoreId", "OccurredAt");
            b.HasIndex("ActorUserId");
            b.HasIndex("StoreId", "MerchantStatusId");
            b.HasIndex("StoreId", "OrderId", "RequestKey").IsUnique().HasFilter("request_key IS NOT NULL");
            b.ToTable("order_status_history");
        });
        modelBuilder.Entity<StoreProduct>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Slug").IsRequired().HasMaxLength(120).HasColumnName("slug").HasColumnType("character varying(120)");
            b.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnName("name").HasColumnType("character varying(160)");
            b.Property<string?>("Description").HasMaxLength(4000).HasColumnName("description").HasColumnType("character varying(4000)");
            b.Property<decimal>("Price").HasPrecision(18, 2).HasColumnName("price").HasColumnType("numeric(18,2)");
            b.Property<decimal?>("CompareAtPrice").HasPrecision(18, 2).HasColumnName("compare_at_price").HasColumnType("numeric(18,2)");
            b.Property<string>("Currency").IsRequired().HasMaxLength(3).HasColumnName("currency").HasColumnType("character varying(3)");
            b.Property<string?>("Sku").HasMaxLength(64).HasColumnName("sku").HasColumnType("character varying(64)");
            b.Property<string>("AttributesJson").IsRequired().HasColumnName("attributes").HasColumnType("jsonb");
            b.Property<string>("Status").IsRequired().HasMaxLength(16).HasColumnName("status").HasColumnType("character varying(16)");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "Slug").IsUnique();
            b.HasIndex("StoreId", "Sku").IsUnique().HasFilter("sku IS NOT NULL");
            b.HasIndex("StoreId", "Status", "CreatedAt");
            b.ToTable("products", t =>
            {
                t.HasCheckConstraint("ck_products_slug_lowercase", "slug = lower(slug)");
                t.HasCheckConstraint("ck_products_price_nonnegative", "price >= 0");
                t.HasCheckConstraint("ck_products_compare_at_price", "compare_at_price IS NULL OR compare_at_price >= price");
                t.HasCheckConstraint("ck_products_currency_uppercase", "currency = upper(currency)");
                t.HasCheckConstraint("ck_products_status", "status IN ('draft', 'active', 'archived')");
                t.HasCheckConstraint("ck_products_attributes_object", "jsonb_typeof(attributes) = 'object'");
            });
        });
        modelBuilder.Entity<StoreContactMethod>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("MethodType").IsRequired().HasMaxLength(24).HasColumnName("method_type").HasColumnType("character varying(24)");
            b.Property<string>("Label").IsRequired().HasMaxLength(80).HasColumnName("label").HasColumnType("character varying(80)");
            b.Property<string>("Value").IsRequired().HasMaxLength(500).HasColumnName("value").HasColumnType("character varying(500)");
            b.Property<int>("SortOrder").HasColumnName("sort_order").HasColumnType("integer");
            b.Property<bool>("IsPrimary").HasColumnName("is_primary").HasColumnType("boolean");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "SortOrder");
            b.HasIndex("StoreId").IsUnique().HasFilter("is_primary = true AND is_active = true");
            b.ToTable("store_contact_methods", t =>
            {
                t.HasCheckConstraint("ck_store_contact_methods_type", "method_type IN ('whatsapp','phone','email','instagram','facebook','tiktok','snapchat','telegram','website','x')");
                t.HasCheckConstraint("ck_store_contact_methods_label", "length(btrim(label)) BETWEEN 1 AND 80");
                t.HasCheckConstraint("ck_store_contact_methods_value", "length(btrim(value)) BETWEEN 2 AND 500");
                t.HasCheckConstraint("ck_store_contact_methods_sort_order", "sort_order BETWEEN 0 AND 10000");
            });
        });
        modelBuilder.Entity<StoreDeliveryRegion>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("RegionKey").IsRequired().HasMaxLength(80).HasColumnName("region_key").HasColumnType("character varying(80)");
            b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnName("name").HasColumnType("character varying(120)");
            b.Property<decimal>("Fee").HasPrecision(18, 2).HasColumnName("fee").HasColumnType("numeric(18,2)");
            b.Property<string>("Currency").IsRequired().HasMaxLength(3).HasColumnName("currency").HasColumnType("character varying(3)");
            b.Property<short>("MinDays").HasColumnName("min_days").HasColumnType("smallint");
            b.Property<short>("MaxDays").HasColumnName("max_days").HasColumnType("smallint");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "RegionKey").IsUnique();
            b.HasIndex("StoreId", "IsActive");
            b.ToTable("store_delivery_regions", t =>
            {
                t.HasCheckConstraint("ck_store_delivery_regions_key_lowercase", "region_key = lower(region_key)");
                t.HasCheckConstraint("ck_store_delivery_regions_fee_nonnegative", "fee >= 0");
                t.HasCheckConstraint("ck_store_delivery_regions_currency_uppercase", "currency = upper(currency)");
                t.HasCheckConstraint("ck_store_delivery_regions_estimated_days", "min_days BETWEEN 0 AND 90 AND max_days BETWEEN min_days AND 90");
                t.HasCheckConstraint("ck_store_delivery_regions_name", "length(btrim(name)) BETWEEN 2 AND 120");
            });
        });
        modelBuilder.Entity<StorePreviewSession>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("Id").HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("ConfigurationFingerprint").IsRequired().HasMaxLength(64).HasColumnName("configuration_fingerprint").HasColumnType("character varying(64)");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("ExpiresAt").HasColumnName("expires_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId", "Id");
            b.HasIndex("StoreId", "ConfigurationFingerprint", "ExpiresAt");
            b.ToTable("store_preview_sessions", t =>
            {
                t.HasCheckConstraint("ck_store_preview_sessions_fingerprint", "configuration_fingerprint ~ '^[0-9a-f]{64}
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
            b.HasIndex("Key").IsUnique().HasFilter("parent_id IS NULL");
            b.HasIndex("ParentId", "Key").IsUnique().HasFilter("parent_id IS NOT NULL");
            b.HasIndex("Level", "IsActive", "SortOrder");
            b.ToTable("activity_categories");
        });
        modelBuilder.Entity<StoreTemplate>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Key").IsRequired().HasMaxLength(80).HasColumnName("key").HasColumnType("character varying(80)");
            b.Property<string>("NameAr").IsRequired().HasMaxLength(160).HasColumnName("name_ar").HasColumnType("character varying(160)");
            b.Property<string>("NameEn").IsRequired().HasMaxLength(160).HasColumnName("name_en").HasColumnType("character varying(160)");
            b.Property<string?>("DescriptionAr").HasMaxLength(500).HasColumnName("description_ar").HasColumnType("character varying(500)");
            b.Property<string?>("DescriptionEn").HasMaxLength(500).HasColumnName("description_en").HasColumnType("character varying(500)");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<bool>("IsMaster").HasColumnName("is_master").HasColumnType("boolean");
            b.Property<string>("DefinitionJson").IsRequired().HasColumnName("definition").HasColumnType("jsonb");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("Key").IsUnique();
            b.HasIndex("IsMaster").IsUnique().HasFilter("is_master = true");
            b.HasIndex("IsActive", "IsMaster");
            b.ToTable("store_templates");
        });
        modelBuilder.Entity<StoreDesign>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("TemplateId").HasColumnName("template_id").HasColumnType("uuid");
            b.Property<string>("ActivityProfileKey").IsRequired().HasMaxLength(80).HasColumnName("activity_profile_key").HasColumnType("character varying(80)");
            b.Property<string>("DesignConfigJson").IsRequired().HasColumnName("design_config").HasColumnType("jsonb");
            b.Property<int>("Version").HasColumnName("version").HasColumnType("integer");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId");
            b.HasIndex("TemplateId");
            b.ToTable("store_designs", t => t.HasCheckConstraint("ck_store_designs_version", "version >= 1"));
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
            b.Property<Guid?>("ActivityCategoryId").HasColumnName("activity_category_id").HasColumnType("uuid");
            b.Property<string?>("Description").HasMaxLength(1000).HasColumnName("description").HasColumnType("character varying(1000)");
            b.Property<string>("DefaultCurrency").IsRequired().HasMaxLength(3).HasColumnName("default_currency").HasColumnType("character varying(3)");
            b.Property<string>("DefaultLocale").IsRequired().HasMaxLength(16).HasColumnName("default_locale").HasColumnType("character varying(16)");
            b.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnName("name").HasColumnType("character varying(160)");
            b.Property<string>("Slug").IsRequired().HasMaxLength(80).HasColumnName("slug").HasColumnType("character varying(80)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasIndex("Slug").IsUnique(); b.HasIndex("ActivityCategoryId");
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
        modelBuilder.Entity<StoreProduct>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StorePreviewSession>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        
        modelBuilder.Entity<StoreContactMethod>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDeliveryRegion>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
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
        modelBuilder.Entity<Store>().HasOne<Matjari.Domain.Catalog.ActivityCategory>().WithMany().HasForeignKey("ActivityCategoryId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MerchantOrderStatus>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderRecord>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderRecord>().HasOne<MerchantOrderStatus>().WithMany().HasForeignKey("StoreId", "MerchantStatusId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<OrderRecord>().WithMany().HasForeignKey("StoreId", "OrderId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<MerchantOrderStatus>().WithMany().HasForeignKey("StoreId", "MerchantStatusId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<User>().WithMany().HasForeignKey("ActorUserId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StoreDesign>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDesign>().HasOne<StoreTemplate>().WithMany().HasForeignKey("TemplateId").OnDelete(DeleteBehavior.Restrict).IsRequired();
    }
}
");
                t.HasCheckConstraint("ck_store_preview_sessions_expiry", "expires_at > created_at");
            });
        });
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
            b.HasIndex("Key").IsUnique().HasFilter("parent_id IS NULL");
            b.HasIndex("ParentId", "Key").IsUnique().HasFilter("parent_id IS NOT NULL");
            b.HasIndex("Level", "IsActive", "SortOrder");
            b.ToTable("activity_categories");
        });
        modelBuilder.Entity<StoreTemplate>(b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnName("id").HasColumnType("uuid");
            b.Property<string>("Key").IsRequired().HasMaxLength(80).HasColumnName("key").HasColumnType("character varying(80)");
            b.Property<string>("NameAr").IsRequired().HasMaxLength(160).HasColumnName("name_ar").HasColumnType("character varying(160)");
            b.Property<string>("NameEn").IsRequired().HasMaxLength(160).HasColumnName("name_en").HasColumnType("character varying(160)");
            b.Property<string?>("DescriptionAr").HasMaxLength(500).HasColumnName("description_ar").HasColumnType("character varying(500)");
            b.Property<string?>("DescriptionEn").HasMaxLength(500).HasColumnName("description_en").HasColumnType("character varying(500)");
            b.Property<bool>("IsActive").HasColumnName("is_active").HasColumnType("boolean");
            b.Property<bool>("IsMaster").HasColumnName("is_master").HasColumnType("boolean");
            b.Property<string>("DefinitionJson").IsRequired().HasColumnName("definition").HasColumnType("jsonb");
            b.Property<DateTimeOffset>("CreatedAt").HasColumnName("created_at").HasColumnType("timestamp with time zone");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("Id");
            b.HasIndex("Key").IsUnique();
            b.HasIndex("IsMaster").IsUnique().HasFilter("is_master = true");
            b.HasIndex("IsActive", "IsMaster");
            b.ToTable("store_templates");
        });
        modelBuilder.Entity<StoreDesign>(b =>
        {
            b.Property<Guid>("StoreId").HasColumnName("store_id").HasColumnType("uuid");
            b.Property<Guid>("TemplateId").HasColumnName("template_id").HasColumnType("uuid");
            b.Property<string>("ActivityProfileKey").IsRequired().HasMaxLength(80).HasColumnName("activity_profile_key").HasColumnType("character varying(80)");
            b.Property<string>("DesignConfigJson").IsRequired().HasColumnName("design_config").HasColumnType("jsonb");
            b.Property<int>("Version").HasColumnName("version").HasColumnType("integer");
            b.Property<DateTimeOffset>("UpdatedAt").HasColumnName("updated_at").HasColumnType("timestamp with time zone");
            b.HasKey("StoreId");
            b.HasIndex("TemplateId");
            b.ToTable("store_designs", t => t.HasCheckConstraint("ck_store_designs_version", "version >= 1"));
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
            b.Property<Guid?>("ActivityCategoryId").HasColumnName("activity_category_id").HasColumnType("uuid");
            b.Property<string?>("Description").HasMaxLength(1000).HasColumnName("description").HasColumnType("character varying(1000)");
            b.Property<string>("DefaultCurrency").IsRequired().HasMaxLength(3).HasColumnName("default_currency").HasColumnType("character varying(3)");
            b.Property<string>("DefaultLocale").IsRequired().HasMaxLength(16).HasColumnName("default_locale").HasColumnType("character varying(16)");
            b.Property<string>("Name").IsRequired().HasMaxLength(160).HasColumnName("name").HasColumnType("character varying(160)");
            b.Property<string>("Slug").IsRequired().HasMaxLength(80).HasColumnName("slug").HasColumnType("character varying(80)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnName("status").HasColumnType("character varying(32)");
            b.HasKey("Id"); b.HasIndex("Slug").IsUnique(); b.HasIndex("ActivityCategoryId");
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
        modelBuilder.Entity<StoreProduct>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        
        modelBuilder.Entity<StoreContactMethod>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDeliveryRegion>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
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
        modelBuilder.Entity<Store>().HasOne<Matjari.Domain.Catalog.ActivityCategory>().WithMany().HasForeignKey("ActivityCategoryId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<MerchantOrderStatus>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderRecord>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderRecord>().HasOne<MerchantOrderStatus>().WithMany().HasForeignKey("StoreId", "MerchantStatusId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<OrderRecord>().WithMany().HasForeignKey("StoreId", "OrderId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<MerchantOrderStatus>().WithMany().HasForeignKey("StoreId", "MerchantStatusId").HasPrincipalKey("StoreId", "Id").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderStatusHistoryRecord>().HasOne<User>().WithMany().HasForeignKey("ActorUserId").OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<StoreDesign>().HasOne<Store>().WithMany().HasForeignKey("StoreId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        modelBuilder.Entity<StoreDesign>().HasOne<StoreTemplate>().WithMany().HasForeignKey("TemplateId").OnDelete(DeleteBehavior.Restrict).IsRequired();
    }
}
