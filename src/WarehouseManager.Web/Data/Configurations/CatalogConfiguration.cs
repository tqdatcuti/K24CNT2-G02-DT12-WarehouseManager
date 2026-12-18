// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class CatalogConfiguration :
    IEntityTypeConfiguration<Warehouse>,
    IEntityTypeConfiguration<Category>,
    IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");
        builder.HasKey(warehouse => warehouse.Id);

        builder.Property(warehouse => warehouse.Code).HasMaxLength(20).IsRequired();
        builder.Property(warehouse => warehouse.Name).HasMaxLength(150).IsRequired();
        builder.Property(warehouse => warehouse.Address).HasMaxLength(250);
        builder.HasIndex(warehouse => warehouse.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(category => category.Id);

        builder.Property(category => category.Code).HasMaxLength(20).IsRequired();
        builder.Property(category => category.Name).HasMaxLength(150).IsRequired();
        builder.HasIndex(category => category.Code).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("Units");
        builder.HasKey(unit => unit.Id);

        builder.Property(unit => unit.Code).HasMaxLength(20).IsRequired();
        builder.Property(unit => unit.Name).HasMaxLength(50).IsRequired();
        builder.HasIndex(unit => unit.Code).IsUnique();
    }
}
