// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class IssueConfiguration : IEntityTypeConfiguration<Issue>
{
    public void Configure(EntityTypeBuilder<Issue> builder)
    {
        builder.ToTable("Issues");
        builder.HasKey(issue => issue.Id);

        builder.Property(issue => issue.Code).HasMaxLength(30).IsRequired();
        builder.Property(issue => issue.Recipient).HasMaxLength(150).IsRequired();
        builder.Property(issue => issue.Purpose).HasMaxLength(250);
        builder.Property(issue => issue.Status).HasConversion<int>();
        builder.HasIndex(issue => issue.Code).IsUnique();

        builder.HasOne(issue => issue.Warehouse).WithMany(warehouse => warehouse.Issues)
            .HasForeignKey(issue => issue.WarehouseId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
