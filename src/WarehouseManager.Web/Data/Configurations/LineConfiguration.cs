// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class LineConfiguration :
    IEntityTypeConfiguration<ReceiptLine>,
    IEntityTypeConfiguration<IssueLine>,
    IEntityTypeConfiguration<StocktakeLine>
{
    public void Configure(EntityTypeBuilder<ReceiptLine> builder)
    {
        builder.ToTable("ReceiptLines");
        builder.HasKey(line => line.Id);

        builder.Property(line => line.Quantity).HasPrecision(18, 3);
        builder.Property(line => line.UnitPrice).HasPrecision(18, 2);

        builder.HasOne(line => line.Receipt).WithMany(receipt => receipt.Lines)
            .HasForeignKey(line => line.ReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(line => line.Item).WithMany()
            .HasForeignKey(line => line.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<IssueLine> builder)
    {
        builder.ToTable("IssueLines");
        builder.HasKey(line => line.Id);

        builder.Property(line => line.Quantity).HasPrecision(18, 3);

        builder.HasOne(line => line.Issue).WithMany(issue => issue.Lines)
            .HasForeignKey(line => line.IssueId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(line => line.Item).WithMany()
            .HasForeignKey(line => line.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<StocktakeLine> builder)
    {
        builder.ToTable("StocktakeLines");
        builder.HasKey(line => line.Id);

        builder.Property(line => line.SystemQty).HasPrecision(18, 3);
        builder.Property(line => line.ActualQty).HasPrecision(18, 3);
        builder.Ignore(line => line.DiffQty);

        builder.HasOne(line => line.Stocktake).WithMany(stocktake => stocktake.Lines)
            .HasForeignKey(line => line.StocktakeId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(line => line.Item).WithMany()
            .HasForeignKey(line => line.ItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
