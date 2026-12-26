using Matjari.Domain.Catalog;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class StorePreviewSessionConfiguration : IEntityTypeConfiguration<StorePreviewSession>
{
    public void Configure(EntityTypeBuilder<StorePreviewSession> builder)
    {
        builder.ToTable("store_preview_sessions", table =>
        {
            table.HasCheckConstraint("ck_store_preview_sessions_fingerprint", "configuration_fingerprint ~ '^[0-9a-f]{64}$'");
            table.HasCheckConstraint("ck_store_preview_sessions_expiry", "expires_at > created_at");
        });
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.ConfigurationFingerprint).HasColumnName("configuration_fingerprint").HasMaxLength(64).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.ExpiresAt).HasColumnName("expires_at").IsRequired();
        builder.HasIndex(x => new { x.StoreId, x.ConfigurationFingerprint, x.ExpiresAt }).IsDescending(false, false, true);
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}
