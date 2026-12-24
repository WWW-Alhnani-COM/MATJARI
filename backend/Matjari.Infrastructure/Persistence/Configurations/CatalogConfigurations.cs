using Matjari.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class ActivityCategoryConfiguration : IEntityTypeConfiguration<ActivityCategory>
{
    public void Configure(EntityTypeBuilder<ActivityCategory> builder)
    {
        builder.ToTable("activity_categories");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.ParentId).HasColumnName("parent_id");
        builder.Property(x => x.Key).HasColumnName("key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Level).HasColumnName("level");
        builder.Property(x => x.NameAr).HasColumnName("name_ar").HasMaxLength(160).IsRequired();
        builder.Property(x => x.NameEn).HasColumnName("name_en").HasMaxLength(160).IsRequired();
        builder.Property(x => x.DescriptionAr).HasColumnName("description_ar").HasMaxLength(500);
        builder.Property(x => x.DescriptionEn).HasColumnName("description_en").HasMaxLength(500);
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.IsSelectable).HasColumnName("is_selectable").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.HasIndex(x => x.Key).IsUnique().HasFilter("parent_id IS NULL");
        builder.HasIndex(x => new { x.ParentId, x.Key }).IsUnique().HasFilter("parent_id IS NOT NULL");
        builder.HasIndex(x => new { x.Level, x.IsActive, x.SortOrder });
        builder.HasOne<ActivityCategory>().WithMany().HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
    }
}


internal sealed class StoreActivitySelectionConfiguration : IEntityTypeConfiguration<StoreActivitySelection>
{
    public void Configure(EntityTypeBuilder<StoreActivitySelection> builder)
    {
        builder.ToTable("store_activity_selections");
        builder.HasKey(x => x.StoreId);
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.ActivityCategoryId).HasColumnName("activity_category_id");
        builder.Property(x => x.SelectedAt).HasColumnName("selected_at").IsRequired();
        builder.HasIndex(x => x.ActivityCategoryId);
        builder.HasOne<Matjari.Domain.Identity.Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ActivityCategory>().WithMany().HasForeignKey(x => x.ActivityCategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
