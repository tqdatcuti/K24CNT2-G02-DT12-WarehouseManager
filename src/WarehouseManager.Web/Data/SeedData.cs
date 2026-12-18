// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Data;

/// <summary>Nạp dữ liệu tối thiểu để hệ thống chạy được ngay sau khi tạo CSDL.</summary>
public static class SeedData
{
    public static async Task RunAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        await db.Database.MigrateAsync();

        if (!await db.Users.AnyAsync())
        {
            var admin = new User
            {
                UserName = "admin",
                FullName = "Quản trị viên hệ thống",
                RoleId = 1,
                IsActive = true,
            };
            admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
            db.Users.Add(admin);

            var manager = new User
            {
                UserName = "quanly",
                FullName = "Nguyễn Thị Quản Lý",
                RoleId = 2,
                IsActive = true,
            };
            manager.PasswordHash = hasher.HashPassword(manager, "QuanLy@123");
            db.Users.Add(manager);

            var staff = new User
            {
                UserName = "nhanvien",
                FullName = "Trần Văn Nhân Viên",
                RoleId = 3,
                IsActive = true,
            };
            staff.PasswordHash = hasher.HashPassword(staff, "NhanVien@123");
            db.Users.Add(staff);
            await db.SaveChangesAsync();
        }

        if (!await db.Warehouses.AnyAsync())
        {
            db.Warehouses.AddRange(
                new Warehouse { Code = "KHO01", Name = "Kho trung tâm", Address = "Tòa A", IsDefault = true },
                new Warehouse { Code = "KHO02", Name = "Kho văn phòng", Address = "Tòa B" });
            db.Units.AddRange(
                new Unit { Code = "CAI", Name = "Cái" },
                new Unit { Code = "KG", Name = "Kilôgam" },
                new Unit { Code = "MET", Name = "Mét" });
            db.Categories.AddRange(
                new Category { Code = "VPP", Name = "Văn phòng phẩm" },
                new Category { Code = "TB", Name = "Thiết bị" },
                new Category { Code = "NVL", Name = "Nguyên vật liệu" });
            await db.SaveChangesAsync();

            db.Items.AddRange(
                new Item { Code = "VPP-001", Name = "Giấy A4", CategoryId = 1, UnitId = 1, MinStock = 20 },
                new Item { Code = "VPP-002", Name = "Bút bi xanh", CategoryId = 1, UnitId = 1, MinStock = 50 },
                new Item { Code = "TB-001", Name = "Máy in laser", CategoryId = 2, UnitId = 1, MinStock = 2 },
                new Item { Code = "NVL-001", Name = "Dây điện 2.5", CategoryId = 3, UnitId = 3, MinStock = 100 });
            await db.SaveChangesAsync();
        }
    }
}
