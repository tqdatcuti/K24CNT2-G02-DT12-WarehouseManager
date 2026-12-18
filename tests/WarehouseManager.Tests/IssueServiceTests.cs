// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-02/W5-03 – IssueService kiểm tra tồn toàn phiếu, màn hình tồn – lịch sử (tuần 5, nhánh feature/tuan-xuat-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;
using Xunit;

namespace WarehouseManager.Tests;

public class IssueServiceTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly AppDbContext _db;
    private readonly IssueService _service;

    public IssueServiceTests()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_conn).Options;
        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
        // Ba vai trò đã có sẵn nhờ HasData trong RoleConfiguration.
        var warehouse = new Warehouse { Code = "KHO01", Name = "Kho 1" };
        var unit = new Unit { Code = "CAI", Name = "Cái" };
        var category = new Category { Code = "TB", Name = "Thiết bị" };
        var printer = new Item { Code = "TB-01", Name = "Máy in", Category = category, Unit = unit };
        var monitor = new Item { Code = "TB-02", Name = "Màn hình", Category = category, Unit = unit };

        _db.Warehouses.Add(warehouse);
        _db.Units.Add(unit);
        _db.Categories.Add(category);
        _db.Items.AddRange(printer, monitor);
        _db.Users.Add(new User { UserName = "nv", FullName = "Nhân viên", RoleId = 1 });
        _db.Inventories.AddRange(
            new Inventory { Warehouse = warehouse, Item = printer, Quantity = 10 },
            new Inventory { Warehouse = warehouse, Item = monitor, Quantity = 3 });
        _db.SaveChanges();
        _service = new IssueService(_db, new StockLedger(_db));
    }

    private Issue NewIssue(params (int ItemId, decimal Qty)[] lines) => new()
    {
        Code = "PX0001",
        IssueDate = DateTime.Today,
        WarehouseId = 1,
        Recipient = "Phòng Kế toán",
        CreatedBy = 1,
        Lines = lines.Select(l => new IssueLine { ItemId = l.ItemId, Quantity = l.Qty }).ToList(),
    };

    [Fact]
    public async Task Create_WithEnoughStock_Succeeds()
    {
        var (ok, error, _) = await _service.CreateAsync(NewIssue((1, 4)), 1);
        Assert.True(ok, error);
    }

    [Fact]
    public async Task Create_OverStock_IsRejected()
    {
        var (ok, error, _) = await _service.CreateAsync(NewIssue((1, 11)), 1);
        Assert.False(ok);
        Assert.Contains("chỉ còn", error);
    }

    [Fact]
    public async Task Create_ChecksTotalOfWholeDocument()
    {
        var (ok, error, _) = await _service.CreateAsync(NewIssue((1, 6), (1, 6)), 1);
        Assert.False(ok);
        Assert.Contains("cần 12", error);
    }

    [Fact]
    public async Task Confirm_DecreasesInventoryAndWritesMovement()
    {
        var (_, _, id) = await _service.CreateAsync(NewIssue((1, 4)), 1);
        var (ok, error) = await _service.ConfirmAsync(id, 1, null);
        Assert.True(ok, error);
        Assert.Equal(6, _db.Inventories.Single(i => i.ItemId == 1).Quantity);
        var mv = _db.StockMovements.Single();
        Assert.Equal(MovementType.Out, mv.MovementType);
        Assert.Equal(6, mv.BalanceAfter);
    }

    [Fact]
    public async Task Confirm_Twice_DoesNotDoubleDeduct()
    {
        var (_, _, id) = await _service.CreateAsync(NewIssue((1, 4)), 1);
        await _service.ConfirmAsync(id, 1, null);
        var (ok, _) = await _service.ConfirmAsync(id, 1, null);
        Assert.False(ok);
        Assert.Equal(6, _db.Inventories.Single(i => i.ItemId == 1).Quantity);
        Assert.Single(_db.StockMovements);
    }

    [Fact]
    public async Task Available_ReturnsZeroForUnknownPair()
    {
        var stock = new StockQueryService(_db);
        Assert.Equal(0, await stock.AvailableAsync(1, 99));
    }

    public void Dispose()
    {
        _db.Dispose();
        _conn.Dispose();
    }
}
