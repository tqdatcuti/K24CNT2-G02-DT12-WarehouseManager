// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("Inventories");
        builder.HasKey(inventory => inventory.Id);

        builder.Property(inventory => inventory.Quantity).HasPrecision(18, 3);

        // Mỗi cặp (kho, mặt hàng) chỉ có một dòng tồn – ràng buộc duy nhất BR-03.
        builder.HasIndex(inventory => new { inventory.WarehouseId, inventory.ItemId }).IsUnique();

        builder.HasOne(inventory => inventory.Warehouse).WithMany(warehouse => warehouse.Inventories)
            .HasForeignKey(inventory => inventory.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(inventory => inventory.Item).WithMany(item => item.Inventories)
            .HasForeignKey(inventory => inventory.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
