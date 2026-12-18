// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
{
    public void Configure(EntityTypeBuilder<Receipt> builder)
    {
        builder.ToTable("Receipts");
        builder.HasKey(receipt => receipt.Id);

        builder.Property(receipt => receipt.Code).HasMaxLength(30).IsRequired();
        builder.Property(receipt => receipt.Note).HasMaxLength(500);
        builder.Property(receipt => receipt.Status).HasConversion<int>();
        builder.HasIndex(receipt => receipt.Code).IsUnique();

        builder.HasOne(receipt => receipt.Warehouse).WithMany(warehouse => warehouse.Receipts)
            .HasForeignKey(receipt => receipt.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(receipt => receipt.Partner).WithMany(partner => partner.Receipts)
            .HasForeignKey(receipt => receipt.PartnerId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
