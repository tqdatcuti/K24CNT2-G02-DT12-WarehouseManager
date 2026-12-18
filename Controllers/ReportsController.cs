// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;
using WarehouseManager.Services;


namespace WarehouseManager.Controllers;

[Authorize(Roles = "Admin,QuanLyKho")]
public class ReportsController(WarehouseDbContext db, ReportService reportService, ExcelExporter excel) : Controller
{
    public async Task<IActionResult> Index()
    {
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewData["Title"] = "Báo cáo";
        ViewBag.Warehouses = warehouses;
        return View();
    }

    public async Task<IActionResult> Inventory(DateTime? from, DateTime? to, int? warehouseId, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, 1, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetInventoryReportAsync(f, t, warehouseId);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportInventoryReport(data, "BÁO CÁO NHẬP - XUẤT - TỒN", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_NhapXuatTon_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Báo cáo Nhập - Xuất - Tồn";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;

        return View(data);
    }

    public async Task<IActionResult> Receipts(DateTime? from, DateTime? to, int? warehouseId, DocumentStatus? status, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetReceiptSummaryAsync(f, t, warehouseId, status);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportReceiptSummary(data, "BÁO CÁO PHIẾU NHẬP", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_PhieuNhap_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Báo cáo Phiếu nhập";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Status = status;

        return View(data);
    }

    public async Task<IActionResult> Issues(DateTime? from, DateTime? to, int? warehouseId, DocumentStatus? status, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetIssueSummaryAsync(f, t, warehouseId, status);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportIssueSummary(data, "BÁO CÁO PHIẾU XUẤT", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_PhieuXuat_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Báo cáo Phiếu xuất";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Status = status;

        return View(data);
    }

    public async Task<IActionResult> Transfers(DateTime? from, DateTime? to, int? fromWarehouseId, int? toWarehouseId, DocumentStatus? status, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetTransferSummaryAsync(f, t, fromWarehouseId, toWarehouseId, status);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportTransferSummary(data, "BÁO CÁO ĐIỀU CHUYỂN KHO", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_DieuChuyen_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Báo cáo Điều chuyển";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedFromWarehouse = fromWarehouseId;
        ViewBag.SelectedToWarehouse = toWarehouseId;
        ViewBag.Status = status;

        return View(data);
    }

    public async Task<IActionResult> Stocktakes(DateTime? from, DateTime? to, int? warehouseId, DocumentStatus? status, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetStocktakeSummaryAsync(f, t, warehouseId, status);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportStocktakeSummary(data, "BÁO CÁO KIỂM KÊ", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"BaoCao_KiemKe_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Báo cáo Kiểm kê";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Status = status;

        return View(data);
    }

    public async Task<IActionResult> TopItems(DateTime? from, DateTime? to, int? warehouseId, string? export)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var data = await reportService.GetTopItemsAsync(f, t, warehouseId);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportTopItems(data, "TOP MẶT HÀNG BIẾN ĐỘNG", f, t);
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"TopItems_{f:yyyyMMdd}_{t:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Top mặt hàng biến động";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;

        return View(data);
    }

    public async Task<IActionResult> LowStock(int? warehouseId, string? export)
    {
        var data = await reportService.GetLowStockAsync(warehouseId);
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        if (export == "excel")
        {
            var bytes = excel.ExportLowStock(data, "CẢNH BÁO TỒN KHO THẤP");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"CanhBao_TonThap_{DateTime.Today:yyyyMMdd}.xlsx");
        }

        ViewData["Title"] = "Cảnh báo tồn kho thấp";
        ViewBag.Warehouses = warehouses;
        ViewBag.SelectedWarehouse = warehouseId;

        return View(data);
    }
}
