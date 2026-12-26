using Matjari.Domain.Commerce;
using Matjari.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Matjari.Infrastructure.Persistence.Configurations;

internal sealed class MerchantOrderStatusConfiguration : IEntityTypeConfiguration<MerchantOrderStatus>
{
    public void Configure(EntityTypeBuilder<MerchantOrderStatus> builder)
    {
        builder.ToTable("merchant_order_statuses");
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.Key).HasColumnName("key").HasMaxLength(50).IsRequired();
        builder.Property(x => x.ArabicLabel).HasColumnName("arabic_label").HasMaxLength(80).IsRequired();
        builder.Property(x => x.EnglishLabel).HasColumnName("english_label").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Phase).HasColumnName("phase").HasConversion<short>().IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.IsActive).HasColumnName("is_active");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.HasIndex(x => new { x.StoreId, x.Key }).IsUnique();
        builder.HasIndex(x => new { x.StoreId, x.Phase, x.SortOrder });
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrderRecordConfiguration : IEntityTypeConfiguration<OrderRecord>
{
    public void Configure(EntityTypeBuilder<OrderRecord> builder)
    {
        builder.ToTable("orders");
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.MerchantStatusId).HasColumnName("merchant_status_id");
        builder.Property(x => x.CreatedAt).HasColumnName("created_at");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(x => new { x.StoreId, x.CreatedAt });
        builder.HasIndex(x => new { x.StoreId, x.Status, x.CreatedAt }).IsDescending(false, false, true);
        builder.HasIndex(x => new { x.StoreId, x.MerchantStatusId })
            .HasFilter("merchant_status_id IS NOT NULL");
        builder.HasOne<Store>().WithMany().HasForeignKey(x => x.StoreId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MerchantOrderStatus>().WithMany()
            .HasForeignKey(x => new { x.StoreId, x.MerchantStatusId })
            .HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OrderStatusHistoryRecordConfiguration : IEntityTypeConfiguration<OrderStatusHistoryRecord>
{
    public void Configure(EntityTypeBuilder<OrderStatusHistoryRecord> builder)
    {
        builder.ToTable("order_status_history");
        builder.HasKey(x => new { x.StoreId, x.Id });
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.StoreId).HasColumnName("store_id");
        builder.Property(x => x.OrderId).HasColumnName("order_id");
        builder.Property(x => x.FromStatus).HasColumnName("from_status").HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.ToStatus).HasColumnName("to_status").HasConversion<string>().HasMaxLength(32);
        builder.Property(x => x.MerchantStatusId).HasColumnName("merchant_status_id");
        builder.Property(x => x.ActorUserId).HasColumnName("actor_user_id");
        builder.Property(x => x.RequestKey).HasColumnName("request_key");
        builder.Property(x => x.OccurredAt).HasColumnName("occurred_at");
        builder.Property(x => x.Note).HasColumnName("note").HasMaxLength(500);
        builder.HasIndex(x => new { x.StoreId, x.OrderId, x.OccurredAt });
        builder.HasIndex(x => new { x.StoreId, x.OccurredAt });
        builder.HasIndex(x => new { x.StoreId, x.OrderId, x.RequestKey })
            .IsUnique()
            .HasFilter("request_key IS NOT NULL");
        builder.HasOne<OrderRecord>().WithMany()
            .HasForeignKey(x => new { x.StoreId, x.OrderId })
            .HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<MerchantOrderStatus>().WithMany()
            .HasForeignKey(x => new { x.StoreId, x.MerchantStatusId })
            .HasPrincipalKey(x => new { x.StoreId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(x => x.ActorUserId).OnDelete(DeleteBehavior.Restrict);
    }
}
