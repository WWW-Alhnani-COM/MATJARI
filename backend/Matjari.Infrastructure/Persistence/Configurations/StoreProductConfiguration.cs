using Matjari.Domain.Commerce;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class StoreProductConfiguration : IEntityTypeConfiguration<StoreProduct>
{
    public void Configure(EntityTypeBuilder<StoreProduct> builder)
    {
        builder.ToTable("products", table =>
        {
            table.HasCheckConstraint("ck_products_slug_lowercase", "slug = lower(slug)");
            table.HasCheckConstraint("ck_products_price_nonnegative", "price >= 0");
            table.HasCheckConstraint("ck_products_compare_at_price", "compare_at_price IS NULL OR compare_at_price >= price");
            table.HasCheckConstraint("ck_products_currency_uppercase", "currency = upper(currency)");
            table.HasCheckConstraint("ck_products_status", "status IN ('draft', 'active', 'archived')");
            table.HasCheckConstraint("ck_products_attributes_object", "jsonb_typeof(attributes) = 'object'");
        });
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.Slug).HasColumnName("slug").HasMaxLength(120).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(4000);
        builder.Property(x => x.Price).HasColumnName("price").HasPrecision(18, 2);
        builder.Property(x => x.CompareAtPrice).HasColumnName("compare_at_price").HasPrecision(18, 2);
        builder.Property(x => x.Currency).HasColumnName("currency").HasMaxLength(3).IsRequired();
        builder.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(64);
        builder.Property(x => x.AttributesJson).HasColumnName("attributes").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(16).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.HasIndex(x => new { x.StoreId, x.Slug }).IsUnique();
        builder.HasIndex(x => new { x.StoreId, x.Sku }).IsUnique().HasFilter("sku IS NOT NULL");
        builder.HasIndex(x => new { x.StoreId, x.Status, x.CreatedAt }).IsDescending(false, false, true);
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}
