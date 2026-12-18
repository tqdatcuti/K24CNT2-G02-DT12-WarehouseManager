// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements");
        builder.HasKey(movement => movement.Id);

        builder.Property(movement => movement.DocumentCode).HasMaxLength(30).IsRequired();
        builder.Property(movement => movement.Quantity).HasPrecision(18, 3);
        builder.Property(movement => movement.BalanceAfter).HasPrecision(18, 3);
        builder.Property(movement => movement.MovementType).HasConversion<int>();
        builder.Property(movement => movement.DocumentType).HasConversion<int>();

        // Sổ biến động là nguồn sự thật: tra cứu lịch sử theo kho, mặt hàng và thời gian.
        builder.HasIndex(movement => new { movement.WarehouseId, movement.ItemId, movement.OccurredAt });

        builder.HasOne(movement => movement.User).WithMany(user => user.Movements)
            .HasForeignKey(movement => movement.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
