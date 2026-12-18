// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class StocktakeConfiguration : IEntityTypeConfiguration<Stocktake>
{
    public void Configure(EntityTypeBuilder<Stocktake> builder)
    {
        builder.ToTable("Stocktakes");
        builder.HasKey(stocktake => stocktake.Id);

        builder.Property(stocktake => stocktake.Code).HasMaxLength(30).IsRequired();
        builder.Property(stocktake => stocktake.Note).HasMaxLength(500);
        builder.Property(stocktake => stocktake.Status).HasConversion<int>();
        builder.HasIndex(stocktake => stocktake.Code).IsUnique();

        builder.HasOne(stocktake => stocktake.Warehouse).WithMany(warehouse => warehouse.Stocktakes)
            .HasForeignKey(stocktake => stocktake.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
