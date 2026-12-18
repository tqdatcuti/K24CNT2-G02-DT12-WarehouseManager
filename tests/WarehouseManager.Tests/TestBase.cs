// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W7-01/W7-02 – 46 ca kiểm thử, rà soát bảo mật, đóng lỗi mức Cao (tuần 7, nhánh feature/tuan-kiem-thu)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Tests;

/// <summary>Tạo CSDL SQLite trong bộ nhớ cho từng ca kiểm thử.</summary>
public abstract class TestBase : IDisposable
{
    private readonly SqliteConnection _conn;
    protected readonly AppDbContext Db;

    protected TestBase()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options;
        Db = new AppDbContext(options);
        Db.Database.EnsureCreated();
        Seed();
        Db.SaveChanges();
    }

    private void Seed()
    {
        // Ba vai trò Admin/QuanLyKho/NhanVienKho đã được gieo sẵn trong RoleConfiguration.
        var warehouse = new Warehouse { Code = "KHO01", Name = "Kho 1" };
        var unit = new Unit { Code = "CAI", Name = "Cái" };
        var category = new Category { Code = "TB", Name = "Thiết bị" };
        var printer = new Item { Code = "TB-01", Name = "Máy in", Category = category, Unit = unit, MinStock = 2 };
        var monitor = new Item { Code = "TB-02", Name = "Màn hình", Category = category, Unit = unit, MinStock = 5 };

        Db.Warehouses.Add(warehouse);
        Db.Units.Add(unit);
        Db.Categories.Add(category);
        Db.Items.AddRange(printer, monitor);
        Db.Inventories.AddRange(
            new Inventory { Warehouse = warehouse, Item = printer, Quantity = 5 },
            new Inventory { Warehouse = warehouse, Item = monitor, Quantity = 1 });
        Db.Users.AddRange(
            new User { UserName = "admin", FullName = "Quản trị", RoleId = 1 },
            new User { UserName = "quanly", FullName = "Quản lý", RoleId = 2 },
            new User { UserName = "nhanvien", FullName = "Nhân viên", RoleId = 3 });
    }

    public void Dispose()
    {
        Db.Dispose();
        _conn.Dispose();
    }
}
