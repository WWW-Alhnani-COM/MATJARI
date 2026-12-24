using Matjari.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class ActivityCategoryConfiguration : IEntityTypeConfiguration<ActivityCategory>
{
    public void Configure(EntityTypeBuilder<ActivityCategory> builder)
    {
        builder.ToTable("activity_categories", table =>
        {
            table.HasCheckConstraint("ck_activity_categories_level", "level BETWEEN 1 AND 3");
            table.HasCheckConstraint("ck_activity_categories_parent_level", "(level = 1 AND parent_id IS NULL) OR (level IN (2, 3) AND parent_id IS NOT NULL)");
            table.HasCheckConstraint("ck_activity_categories_key", "key ~ '^[a-z0-9]+(-[a-z0-9]+)*");
        });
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
");
        });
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
