// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("Items");
        builder.HasKey(item => item.Id);

        builder.Property(item => item.Code).HasMaxLength(30).IsRequired();
        builder.Property(item => item.Name).HasMaxLength(200).IsRequired();
        builder.Property(item => item.MinStock).HasPrecision(18, 3);
        builder.HasIndex(item => item.Code).IsUnique();

        builder.HasOne(item => item.Category).WithMany(category => category.Items)
            .HasForeignKey(item => item.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.Unit).WithMany(unit => unit.Items)
            .HasForeignKey(item => item.UnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
