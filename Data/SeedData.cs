// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Data;

public static class SeedData
{
    public static async Task Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        // Roles
        var roles = new[] { "Admin", "QuanLyKho", "NhanVienKho" };
        foreach (var r in roles)
        {
            if (!await roleMgr.RoleExistsAsync(r))
                await roleMgr.CreateAsync(new IdentityRole(r));
        }

        // Admin user
        const string adminEmail = "admin@warehouse.local";
        const string adminPass = "Admin@123";

        var adminUser = await userMgr.FindByEmailAsync(adminEmail);
        if (adminUser is null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            await userMgr.CreateAsync(adminUser, adminPass);
            await userMgr.AddToRoleAsync(adminUser, "Admin");
        }

        // Manager user
        const string managerEmail = "manager@warehouse.local";
        const string managerPass = "Manager@123";

        var managerUser = await userMgr.FindByEmailAsync(managerEmail);
        if (managerUser is null)
        {
            managerUser = new IdentityUser { UserName = managerEmail, Email = managerEmail, EmailConfirmed = true };
            await userMgr.CreateAsync(managerUser, managerPass);
            await userMgr.AddToRoleAsync(managerUser, "QuanLyKho");
        }

        // Staff user
        const string staffEmail = "staff@warehouse.local";
        const string staffPass = "Staff@123";

        var staffUser = await userMgr.FindByEmailAsync(staffEmail);
        if (staffUser is null)
        {
            staffUser = new IdentityUser { UserName = staffEmail, Email = staffEmail, EmailConfirmed = true };
            await userMgr.CreateAsync(staffUser, staffPass);
            await userMgr.AddToRoleAsync(staffUser, "NhanVienKho");
        }

        // Seed master data
        if (!await db.Warehouses.AnyAsync())
        {
            var wh1 = new Warehouse { Code = "KHO01", Name = "Kho chính Hà Nội", Address = "Số 1, Đại Cổ Việt, Hai Bà Trưng, Hà Nội", IsDefault = true, IsActive = true };
            var wh2 = new Warehouse { Code = "KHO02", Name = "Kho phân phối TP.HCM", Address = "Số 10, Nguyễn Văn Linh, Quận 7, TP.HCM", IsDefault = false, IsActive = true };
            var wh3 = new Warehouse { Code = "KHO03", Name = "Kho nguyên vật liệu", Address = "KCN VSIP, Bình Dương", IsDefault = false, IsActive = true };
            db.Warehouses.AddRange(wh1, wh2, wh3);
        }

        if (!await db.Categories.AnyAsync())
        {
            var cats = new[]
            {
                new Category { Code = "VT", Name = "Vật tư sản xuất", Description = "Nguyên vật liệu, phụ kiện sản xuất" },
                new Category { Code = "TP", Name = "Thành phẩm", Description = "Sản phẩm hoàn thành" },
                new Category { Code = "BTP", Name = "Bán thành phẩm", Description = "Sản phẩm trong quá trình sản xuất" },
                new Category { Code = "CC", Name = "Công cụ dụng cụ", Description = "Công cụ, máy móc, thiết bị" },
                new Category { Code = "HH", Name = "Hàng hóa", Description = "Hàng mua bán, không sản xuất" },
            };
            db.Categories.AddRange(cats);
        }

        if (!await db.Units.AnyAsync())
        {
            var units = new[]
            {
                new Unit { Code = "CAI", Name = "Cái" },
                new Unit { Code = "KG", Name = "Kilogam" },
                new Unit { Code = "M", Name = "Mét" },
                new Unit { Code = "M2", Name = "Mét vuông" },
                new Unit { Code = "M3", Name = "Mét khối" },
                new Unit { Code = "HOP", Name = "Hộp" },
                new Unit { Code = "THUNG", Name = "Thùng" },
                new Unit { Code = "CUON", Name = "Cuộn" },
                new Unit { Code = "BOC", Name = "Bọc" },
                new Unit { Code = "SET", Name = "Bộ" },
            };
            db.Units.AddRange(units);
        }

        if (!await db.Partners.AnyAsync())
        {
            var partners = new[]
            {
                new Partner { Name = "Công ty TNHH ABC", Phone = "0243888888", Address = "Hà Nội", Email = "abc@company.vn", Kind = PartnerKind.Supplier },
                new Partner { Name = "Công ty Cổ phần XYZ", Phone = "0283999999", Address = "TP.HCM", Email = "xyz@corp.vn", Kind = PartnerKind.Supplier },
                new Partner { Name = "Khách lẻ vãng lai", Phone = "", Address = "", Email = "", Kind = PartnerKind.Customer },
                new Partner { Name = "Công ty Đầu tư DEF", Phone = "0243777777", Address = "Hà Nội", Email = "def@inv.vn", Kind = PartnerKind.Both },
            };
            db.Partners.AddRange(partners);
        }

        await db.SaveChangesAsync();

        if (!await db.Items.AnyAsync())
        {
            var cats = await db.Categories.AsNoTracking().ToDictionaryAsync(c => c.Code, c => c.Id);
            var units = await db.Units.AsNoTracking().ToDictionaryAsync(u => u.Code, u => u.Id);

            var items = new[]
            {
                new Item { Code = "VT001", Name = "Thép hình hộp 50x50", CategoryId = cats["VT"], UnitId = units["KG"], MinStock = 1000, IsActive = true },
                new Item { Code = "VT002", Name = "Sơn epoxy 2 thành phần", CategoryId = cats["VT"], UnitId = units["KG"], MinStock = 200, IsActive = true },
                new Item { Code = "VT003", Name = "Bộ biến tần 5.5kW", CategoryId = cats["CC"], UnitId = units["CAI"], MinStock = 5, IsActive = true },
                new Item { Code = "VT004", Name = "Cảm biến nhiệt độ PT100", CategoryId = cats["CC"], UnitId = units["CAI"], MinStock = 20, IsActive = true },
                new Item { Code = "TP001", Name = "Máy bơm nước công nghiệp 10HP", CategoryId = cats["TP"], UnitId = units["CAI"], MinStock = 3, IsActive = true },
                new Item { Code = "TP002", Name = "Bộ lọc nước RO 500L/h", CategoryId = cats["TP"], UnitId = units["CAI"], MinStock = 2, IsActive = true },
                new Item { Code = "BTP001", Name = "Khung máy bơm gia công", CategoryId = cats["BTP"], UnitId = units["CAI"], MinStock = 10, IsActive = true },
                new Item { Code = "HH001", Name = "Ống PVC DN100", CategoryId = cats["HH"], UnitId = units["M"], MinStock = 500, IsActive = true },
                new Item { Code = "HH002", Name = "Van một chiều DN50", CategoryId = cats["HH"], UnitId = units["CAI"], MinStock = 50, IsActive = true },
                new Item { Code = "HH003", Name = "Bình chứa nước inox 1000L", CategoryId = cats["HH"], UnitId = units["CAI"], MinStock = 5, IsActive = true },
            };
            db.Items.AddRange(items);
        }

        await db.SaveChangesAsync();
    }
}