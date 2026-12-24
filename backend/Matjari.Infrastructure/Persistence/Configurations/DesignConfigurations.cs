using Matjari.Domain.Catalog;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class StoreTemplateConfiguration : IEntityTypeConfiguration<StoreTemplate>
{
    public void Configure(EntityTypeBuilder<StoreTemplate> builder)
    {
        builder.ToTable("store_templates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Key).HasColumnName("key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.NameAr).HasColumnName("name_ar").HasMaxLength(160).IsRequired();
        builder.Property(x => x.NameEn).HasColumnName("name_en").HasMaxLength(160).IsRequired();
        builder.Property(x => x.DescriptionAr).HasColumnName("description_ar").HasMaxLength(500);
        builder.Property(x => x.DescriptionEn).HasColumnName("description_en").HasMaxLength(500);
        builder.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
        builder.Property(x => x.IsMaster).HasColumnName("is_master").IsRequired();
        builder.Property(x => x.DefinitionJson).HasColumnName("definition").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.HasIndex(x => x.Key).IsUnique();
        builder.HasIndex(x => x.IsMaster).IsUnique().HasFilter("is_master = true");
        builder.HasIndex(x => new { x.IsActive, x.IsMaster });
    }
}

internal sealed class StoreDesignConfiguration : IEntityTypeConfiguration<StoreDesign>
{
    public void Configure(EntityTypeBuilder<StoreDesign> builder)
    {
        builder.ToTable("store_designs", table => table.HasCheckConstraint("ck_store_designs_version", "version >= 1"));
        builder.HasKey(x => x.StoreId);
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.TemplateId).HasColumnName("template_id");
        builder.Property(x => x.ActivityProfileKey).HasColumnName("activity_profile_key").HasMaxLength(80).IsRequired();
        builder.Property(x => x.DesignConfigJson).HasColumnName("design_config").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Version).HasColumnName("version");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.HasIndex(x => x.TemplateId);
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StoreTemplate>().WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.Restrict);
    }
}
