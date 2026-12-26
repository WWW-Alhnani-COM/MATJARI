using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class StoreContactMethodConfiguration : IEntityTypeConfiguration<StoreContactMethod>
{
    public void Configure(EntityTypeBuilder<StoreContactMethod> builder)
    {
        builder.ToTable("store_contact_methods", table =>
        {
            table.HasCheckConstraint("ck_store_contact_methods_type", "method_type IN ('whatsapp','phone','email','instagram','facebook','tiktok','snapchat','telegram','website','x')");
            table.HasCheckConstraint("ck_store_contact_methods_label", "length(btrim(label)) BETWEEN 1 AND 80");
            table.HasCheckConstraint("ck_store_contact_methods_value", "length(btrim(value)) BETWEEN 2 AND 500");
            table.HasCheckConstraint("ck_store_contact_methods_sort_order", "sort_order BETWEEN 0 AND 10000");
        });
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.MethodType).HasColumnName("method_type").HasMaxLength(24).IsRequired();
        builder.Property(x => x.Label).HasColumnName("label").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Value).HasColumnName("value").HasMaxLength(500).IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.IsPrimary).HasColumnName("is_primary");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(x => new { x.StoreId, x.SortOrder });
        builder.HasIndex(x => x.StoreId).IsUnique().HasFilter("is_primary = true AND is_active = true");
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class StoreDeliveryRegionConfiguration : IEntityTypeConfiguration<StoreDeliveryRegion>
{
    public void Configure(EntityTypeBuilder<StoreDeliveryRegion> builder)
    {
        builder.ToTable("store_delivery_regions", table =>
        {
            table.HasCheckConstraint("ck_store_delivery_regions_key_lowercase", "region_key = lower(region_key)");
            table.HasCheckConstraint("ck_store_delivery_regions_fee_nonnegative", "fee >= 0");
            table.HasCheckConstraint("ck_store_delivery_regions_currency_uppercase", "currency = upper(currency)");
            table.HasCheckConstraint("ck_store_delivery_regions_estimated_days", "min_days BETWEEN 0 AND 90 AND max_days BETWEEN min_days AND 90");
            table.HasCheckConstraint("ck_store_delivery_regions_name", "length(btrim(name)) BETWEEN 2 AND 120");
        });
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.RegionKey).HasColumnName("region_key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Fee).HasColumnName("fee").HasPrecision(18, 2);
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.MinDays).HasColumnName("min_days");
        builder.Property(x => x.MaxDays).HasColumnName("max_days");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(x => new { x.StoreId, x.RegionKey }).IsUnique();
        builder.HasIndex(x => new { x.StoreId, x.IsActive });
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}
