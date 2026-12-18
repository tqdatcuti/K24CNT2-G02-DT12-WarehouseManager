// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-01/W6-02/W6-04 – kiểm kê, ba báo cáo nhập – xuất – tồn, xuất Excel (tuần 6, nhánh feature/tuan-kiem-ke-bao-cao)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;

namespace WarehouseManager.Web.Controllers;

[Authorize(Roles = "Admin,QuanLyKho")]
public class ReportsController(ReportService reportService, ExcelExporter excelExporter, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(DateTime? from, DateTime? to, int? warehouseId)
    {
        from ??= new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        to ??= DateTime.Today;
        await FillAsync(warehouseId);
        ViewBag.From = from.Value.ToString("yyyy-MM-dd");
        ViewBag.To = to.Value.ToString("yyyy-MM-dd");
        var receipts = await reportService.ReceiptsAsync(from.Value, to.Value, warehouseId);
        var issues = await reportService.IssuesAsync(from.Value, to.Value, warehouseId);
        var summary = await reportService.SummaryAsync(from.Value, to.Value, warehouseId);
        ViewBag.Issues = issues;
        ViewBag.Summary = summary;
        return View(receipts);
    }

    public async Task<IActionResult> ExportReceipts(DateTime from, DateTime to, int? warehouseId)
    {
        var rows = await reportService.ReceiptsAsync(from, to, warehouseId);
        var bytes = excelExporter.ExportReceipts(rows, from, to);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"bao-cao-nhap-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx");
    }

    public async Task<IActionResult> ExportIssues(DateTime from, DateTime to, int? warehouseId)
    {
        var rows = await reportService.IssuesAsync(from, to, warehouseId);
        var bytes = excelExporter.ExportIssues(rows, from, to);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"bao-cao-xuat-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx");
    }

    private async Task FillAsync(int? warehouseId)
    {
        ViewBag.Warehouses = await context.Warehouses.Where(w => w.IsActive)
            .OrderBy(w => w.Code).ToListAsync();
        ViewBag.WarehouseId = warehouseId;
    }
}
