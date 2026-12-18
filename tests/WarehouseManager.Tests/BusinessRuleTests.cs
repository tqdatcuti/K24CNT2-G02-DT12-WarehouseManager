// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W7-01/W7-02 – 46 ca kiểm thử, rà soát bảo mật, đóng lỗi mức Cao (tuần 7, nhánh feature/tuan-kiem-thu)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using WarehouseManager.Services;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;
using Xunit;

namespace WarehouseManager.Tests;

/// <summary>W7-01: các quy tắc nghiệp vụ bắt buộc (BR-01 … BR-07).</summary>
public class BusinessRuleTests : TestBase
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task BR02_ReceiptLineQuantityMustBePositive(decimal qty)
    {
        var svc = new ReceiptService(Db, new StockLedger(Db));
        var (ok, error, _) = await svc.CreateAsync(new Receipt
        {
            Code = "PN-T1", ReceiptDate = DateTime.Today, WarehouseId = 1, CreatedBy = 1,
            Lines = { new ReceiptLine { ItemId = 1, Quantity = qty } },
        }, 1);
        Assert.False(ok);
    }

    [Fact]
    public async Task BR03_InventoryUniquePerWarehouseItem()
    {
        var ledger = new StockLedger(Db);
        var a = await ledger.GetOrCreateAsync(1, 1);
        var b = await ledger.GetOrCreateAsync(1, 1);
        Assert.Equal(a.Id, b.Id);
        Assert.Equal(5, a.Quantity);
    }

    [Fact]
    public async Task BR04_IssueCannotExceedStock()
    {
        var svc = new IssueService(Db, new StockLedger(Db));
        var (ok, error, _) = await svc.CreateAsync(new Issue
        {
            Code = "PX-T1", IssueDate = DateTime.Today, WarehouseId = 1, Recipient = "A", CreatedBy = 1,
            Lines = { new IssueLine { ItemId = 2, Quantity = 2 } },
        }, 1);
        Assert.False(ok);
        Assert.Contains("chỉ còn", error);
    }

    [Fact]
    public async Task BR05_ConfirmedDocumentCannotBeCancelled()
    {
        var receipts = new ReceiptService(Db, new StockLedger(Db));
        var (_, _, id) = await receipts.CreateAsync(new Receipt
        {
            Code = "PN-T2", ReceiptDate = DateTime.Today, WarehouseId = 1, CreatedBy = 1,
            Lines = { new ReceiptLine { ItemId = 1, Quantity = 1 } },
        }, 1);
        await receipts.ConfirmAsync(id, 1, null);
        var (ok, _) = await receipts.CancelAsync(id, 1);
        Assert.False(ok);
    }

    [Fact]
    public async Task BR06_CancelDraftDoesNotChangeInventory()
    {
        var receipts = new ReceiptService(Db, new StockLedger(Db));
        var (_, _, id) = await receipts.CreateAsync(new Receipt
        {
            Code = "PN-T3", ReceiptDate = DateTime.Today, WarehouseId = 1, CreatedBy = 1,
            Lines = { new ReceiptLine { ItemId = 1, Quantity = 4 } },
        }, 1);
        await receipts.CancelAsync(id, 1);
        Assert.Equal(5, Db.Inventories.Single(i => i.ItemId == 1).Quantity);
    }

    [Fact]
    public async Task BR07_StocktakeAdjustsToActualQuantity()
    {
        var svc = new StocktakeService(Db, new StockLedger(Db));
        var (_, _, id) = await svc.CreateAsync(1, null, 1);
        await svc.SaveActualAsync(id, new Dictionary<int, decimal> { [1] = 3, [2] = 0 }, "Hao hụt");
        var (ok, error) = await svc.ConfirmAsync(id, 1);
        Assert.True(ok, error);
        Assert.Equal(3, Db.Inventories.Single(i => i.ItemId == 1).Quantity);
        Assert.Equal(0, Db.Inventories.Single(i => i.ItemId == 2).Quantity);
    }
}
