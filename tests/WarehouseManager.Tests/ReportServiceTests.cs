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

public class ReportServiceTests : TestBase
{
    private void AddConfirmedReceipt()
    {
        Db.Receipts.Add(new Receipt
        {
            Code = "PN-R1", ReceiptDate = DateTime.Today, WarehouseId = 1, CreatedBy = 1,
            Status = DocumentStatus.Confirmed, ConfirmedAt = DateTime.UtcNow,
            Lines = { new ReceiptLine { ItemId = 1, Quantity = 2, UnitPrice = 150000 } },
        });
        Db.SaveChanges();
    }

    [Fact]
    public async Task ReceiptsReport_CountsOnlyConfirmedDocuments()
    {
        AddConfirmedReceipt();
        Db.Receipts.Add(new Receipt
        {
            Code = "PN-R2", ReceiptDate = DateTime.Today, WarehouseId = 1, CreatedBy = 1,
            Status = DocumentStatus.Draft,
            Lines = { new ReceiptLine { ItemId = 1, Quantity = 9, UnitPrice = 1 } },
        });
        Db.SaveChanges();
        var svc = new ReportService(Db);
        var rows = await svc.ReceiptsAsync(DateTime.Today, DateTime.Today, null);
        Assert.Single(rows);
        Assert.Equal(300000, rows[0].TotalAmount);
    }

    [Fact]
    public async Task Summary_CountsLowStockRows()
    {
        var svc = new ReportService(Db);
        var summary = await svc.SummaryAsync(DateTime.Today, DateTime.Today, null);
        Assert.Equal(1, summary.LowStockCount); // TB-02 còn 1, tối thiểu 5
    }

    [Fact]
    public void ExcelExport_ReturnsXlsxBytes()
    {
        var bytes = new ExcelExporter().ExportIssues(new List<IssueReportRow>
        {
            new("PX-R1", DateTime.Today, "Kho 1", "Phòng A", 2, 7),
        }, DateTime.Today, DateTime.Today);
        Assert.True(bytes.Length > 1000);
        // XLSX là gói ZIP: bốn byte đầu 50 4B 03 04.
        Assert.Equal(new byte[] { 0x50, 0x4B, 0x03, 0x04 }, bytes.Take(4));
    }
}
