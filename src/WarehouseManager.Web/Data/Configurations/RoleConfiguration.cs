// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.HasKey(role => role.Id);

        builder.Property(role => role.Code).HasMaxLength(20).IsRequired();
        builder.Property(role => role.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(role => role.Code).IsUnique();

        // Ba vai trò cố định được gieo sẵn để đăng nhập ngay sau khi tạo CSDL.
        builder.HasData(
            new Role { Id = 1, Code = "Admin", Name = "Quản trị viên" },
            new Role { Id = 2, Code = "QuanLyKho", Name = "Quản lý kho" },
            new Role { Id = 3, Code = "NhanVienKho", Name = "Nhân viên kho" });
    }
}
