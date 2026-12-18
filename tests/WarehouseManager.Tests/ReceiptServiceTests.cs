// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-02/W4-03 – ReceiptService, StockLedger, chống xác nhận lặp (tuần 4, nhánh feature/tuan-nhap-tong)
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

public class ReceiptServiceTests : IDisposable
{
    private readonly SqliteConnection _conn;
    private readonly AppDbContext _db;
    private readonly ReceiptService _service;
    private readonly int _warehouseId;
    private readonly int _itemId;

    public ReceiptServiceTests()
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
        var item = new Item { Code = "TB-01", Name = "Máy in", Category = category, Unit = unit };

        _db.Warehouses.Add(warehouse);
        _db.Units.Add(unit);
        _db.Categories.Add(category);
        _db.Items.Add(item);
        _db.Users.Add(new User { UserName = "nv", FullName = "Nhân viên", RoleId = 1 });
        _db.SaveChanges();
        _warehouseId = warehouse.Id;
        _itemId = item.Id;
        _service = new ReceiptService(_db, new StockLedger(_db));
    }

    private Receipt NewReceipt(decimal qty = 5) => new()
    {
        Code = "PN0001",
        ReceiptDate = DateTime.Today,
        WarehouseId = _warehouseId,
        CreatedBy = 1,
        Lines = { new ReceiptLine { ItemId = _itemId, Quantity = qty, UnitPrice = 1000 } },
    };

    [Fact]
    public async Task Create_ReturnsDraft()
    {
        var (ok, error, id) = await _service.CreateAsync(NewReceipt(), 1);
        Assert.True(ok, error);
        Assert.Equal(DocumentStatus.Draft, _db.Receipts.Single(r => r.Id == id).Status);
    }

    [Fact]
    public async Task Create_RejectsDuplicateCode()
    {
        await _service.CreateAsync(NewReceipt(), 1);
        var (ok, error, _) = await _service.CreateAsync(NewReceipt(), 1);
        Assert.False(ok);
        Assert.Contains("đã tồn tại", error);
    }

    [Fact]
    public async Task Confirm_IncreasesInventoryAndWritesMovement()
    {
        var (_, _, id) = await _service.CreateAsync(NewReceipt(7), 1);
        var (ok, error) = await _service.ConfirmAsync(id, 1, null);
        Assert.True(ok, error);
        Assert.Equal(7, _db.Inventories.Single().Quantity);
        var mv = _db.StockMovements.Single();
        Assert.Equal(MovementType.In, mv.MovementType);
        Assert.Equal(7, mv.BalanceAfter);
    }

    [Fact]
    public async Task Confirm_Twice_IsRejected()
    {
        var (_, _, id) = await _service.CreateAsync(NewReceipt(2), 1);
        await _service.ConfirmAsync(id, 1, null);
        var (ok, _) = await _service.ConfirmAsync(id, 1, null);
        Assert.False(ok);
        Assert.Equal(2, _db.Inventories.Single().Quantity);
        Assert.Single(_db.StockMovements);
    }

    [Fact]
    public async Task Cancel_ConfirmedReceipt_IsRejected()
    {
        var (_, _, id) = await _service.CreateAsync(NewReceipt(1), 1);
        await _service.ConfirmAsync(id, 1, null);
        var (ok, _) = await _service.CancelAsync(id, 1);
        Assert.False(ok);
    }

    public void Dispose()
    {
        _db.Dispose();
        _conn.Dispose();
    }
}
