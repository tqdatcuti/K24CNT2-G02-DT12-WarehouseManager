// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-01 – xác thực cookie, ba vai trò, chặn truy cập trái quyền ở máy chủ (tuần 3, nhánh feature/tuan-xac-thuc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Data;

/// <summary>Bảo đảm ba vai trò và tài khoản demo luôn tồn tại.</summary>
public static class DbSeeder
{
    public static readonly (string Code, string Name)[] Roles =
    {
        ("Admin", "Quản trị viên"),
        ("QuanLyKho", "Quản lý kho"),
        ("NhanVienKho", "Nhân viên kho"),
    };

    public static async Task RunAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();

        try
        {
            await context.Database.MigrateAsync();
        }
        catch (Exception exception)
        {
            // Không có SQL Server trên máy thì vẫn cho chạy app để xem giao diện,
            // nhưng các trang cần dữ liệu sẽ báo lỗi rõ ràng.
            Console.WriteLine("Không nâng cấp được cơ sở dữ liệu: " + exception.Message);
            return;
        }

        foreach (var (code, name) in Roles)
        {
            if (!await context.Roles.AnyAsync(role => role.Code == code))
            {
                context.Roles.Add(new Role { Code = code, Name = name });
            }
        }
        await context.SaveChangesAsync();

        var demos = new[]
        {
            ("admin", "Quản trị viên hệ thống", "Admin", "Admin@123"),
            ("quanly", "Nguyễn Thị Quản Lý", "QuanLyKho", "QuanLy@123"),
            ("nhanvien", "Trần Văn Nhân Viên", "NhanVienKho", "NhanVien@123"),
        };

        foreach (var (userName, fullName, roleCode, password) in demos)
        {
            if (await context.Users.AnyAsync(user => user.UserName == userName))
            {
                continue;
            }
            var role = await context.Roles.SingleAsync(item => item.Code == roleCode);
            var user = new User
            {
                UserName = userName,
                FullName = fullName,
                RoleId = role.Id,
                IsActive = true,
            };
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            context.Users.Add(user);
        }
        await context.SaveChangesAsync();

        // Bản đầy đủ WarehouseManager-Full: nạp thêm dữ liệu demo để chạy thử ngay,
        // chỉ khi chưa có kho nào (chạy lại app không sinh dữ liệu trùng).
        await SeedDemoAsync(context);
    }

    /// <summary>Danh mục mẫu + phiếu nhập đầu kỳ đã xác nhận kèm tồn và sổ biến động khớp nhau.</summary>
    private static async Task SeedDemoAsync(AppDbContext context)
    {
        if (await context.Warehouses.AnyAsync())
        {
            return;
        }

        var khoTrungTam = new Warehouse { Code = "KHO01", Name = "Kho trung tâm", Address = "Tòa A", IsDefault = true };
        var khoVanPhong = new Warehouse { Code = "KHO02", Name = "Kho văn phòng", Address = "Tòa B" };
        context.Warehouses.AddRange(khoTrungTam, khoVanPhong);

        var catVpp = new Category { Code = "VPP", Name = "Văn phòng phẩm" };
        var catTb = new Category { Code = "TB", Name = "Thiết bị" };
        var catNvl = new Category { Code = "NVL", Name = "Nguyên vật liệu" };
        context.Categories.AddRange(catVpp, catTb, catNvl);

        var unitCai = new Unit { Code = "CAI", Name = "Cái" };
        var unitQuyen = new Unit { Code = "QUYEN", Name = "Quyển" };
        var unitRam = new Unit { Code = "RAM", Name = "Ram" };
        var unitHop = new Unit { Code = "HOP", Name = "Hộp" };
        var unitMet = new Unit { Code = "MET", Name = "Mét" };
        context.Units.AddRange(unitCai, unitQuyen, unitRam, unitHop, unitMet);

        var supplier = new Partner
        {
            Name = "Công ty Văn phòng phẩm Hồng Hà",
            Phone = "024 3825 1234",
            Address = "Hà Nội",
            Kind = PartnerKind.Supplier,
        };
        context.Partners.AddRange(
            supplier,
            new Partner { Name = "Công ty Thiết bị Minh Phát", Phone = "028 3822 5678", Address = "TP. Hồ Chí Minh", Kind = PartnerKind.Supplier },
            new Partner { Name = "Phòng Hành chính", Phone = "024 3855 0000", Address = "Tòa A", Kind = PartnerKind.Customer });
        await context.SaveChangesAsync();

        var opening = new[]
        {
            (new Item { Code = "VPP-001", Name = "Giấy A4", Category = catVpp, Unit = unitRam, MinStock = 20 }, 200m, 65000m),
            (new Item { Code = "VPP-002", Name = "Bút bi xanh", Category = catVpp, Unit = unitCai, MinStock = 50 }, 500m, 4000m),
            (new Item { Code = "TB-001", Name = "Máy in laser", Category = catTb, Unit = unitCai, MinStock = 2 }, 5m, 3500000m),
            (new Item { Code = "TB-002", Name = "Chuột không dây", Category = catTb, Unit = unitCai, MinStock = 10 }, 60m, 180000m),
            (new Item { Code = "NVL-001", Name = "Dây điện 2.5", Category = catNvl, Unit = unitMet, MinStock = 100 }, 300m, 12000m),
            (new Item { Code = "VPP-003", Name = "Sổ ghi chép A5", Category = catVpp, Unit = unitQuyen, MinStock = 30 }, 150m, 25000m),
            (new Item { Code = "VPP-004", Name = "Kẹp giấy", Category = catVpp, Unit = unitHop, MinStock = 20 }, 80m, 15000m),
            (new Item { Code = "TB-003", Name = "Bàn phím cơ", Category = catTb, Unit = unitCai, MinStock = 5 }, 25m, 450000m),
        };
        foreach (var (item, _, _) in opening)
        {
            context.Items.Add(item);
        }
        await context.SaveChangesAsync();

        var admin = await context.Users.SingleAsync(u => u.UserName == "admin");
        var manager = await context.Users.SingleAsync(u => u.UserName == "quanly");
        var confirmedAt = DateTime.UtcNow;
        var receipt = new Receipt
        {
            Code = "PN-DEMO-001",
            ReceiptDate = DateTime.Today,
            Warehouse = khoTrungTam,
            Partner = supplier,
            Status = DocumentStatus.Confirmed,
            Note = "Nhập đầu kỳ (dữ liệu demo)",
            CreatedBy = admin.Id,
            ConfirmedBy = manager.Id,
            ConfirmedAt = confirmedAt,
        };
        context.Receipts.Add(receipt);
        await context.SaveChangesAsync();

        foreach (var (item, quantity, unitPrice) in opening)
        {
            context.ReceiptLines.Add(new ReceiptLine
            {
                ReceiptId = receipt.Id,
                ItemId = item.Id,
                Quantity = quantity,
                UnitPrice = unitPrice,
            });
            context.Inventories.Add(new Inventory
            {
                WarehouseId = khoTrungTam.Id,
                ItemId = item.Id,
                Quantity = quantity,
            });
            context.StockMovements.Add(new StockMovement
            {
                WarehouseId = khoTrungTam.Id,
                ItemId = item.Id,
                MovementType = MovementType.In,
                DocumentType = DocumentType.Receipt,
                DocumentId = receipt.Id,
                DocumentCode = receipt.Code,
                Quantity = quantity,
                BalanceAfter = quantity,
                UserId = admin.Id,
                OccurredAt = confirmedAt,
            });
        }
        await context.SaveChangesAsync();
    }
}
