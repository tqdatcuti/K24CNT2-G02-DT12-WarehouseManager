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

[Authorize]
public class HomeController(WarehouseDbContext db, ReportService reportService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var monthStart = new DateTime(today.Year, today.Month, 1);

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var items = await db.Items.Where(i => i.IsActive).AsNoTracking().ToListAsync();

        var receiptsMonth = await db.Receipts.CountAsync(r => r.ReceiptDate >= monthStart);
        var issuesMonth = await db.Issues.CountAsync(i => i.IssueDate >= monthStart);
        var transfersMonth = await db.Transfers.CountAsync(t => t.TransferDate >= monthStart);
        var stocktakesMonth = await db.Stocktakes.CountAsync(s => s.StocktakeDate >= monthStart);

        var lowStock = await reportService.GetLowStockAsync();
        var topItems = await reportService.GetTopItemsAsync(monthStart, today, top: 5);

        ViewData["Title"] = "Tổng quan";
        ViewBag.WarehouseCount = warehouses.Count;
        ViewBag.ItemCount = items.Count;
        ViewBag.ReceiptsMonth = receiptsMonth;
        ViewBag.IssuesMonth = issuesMonth;
        ViewBag.TransfersMonth = transfersMonth;
        ViewBag.StocktakesMonth = stocktakesMonth;
        ViewBag.LowStockCount = lowStock.Count;
        ViewBag.LowStockItems = lowStock.Take(5).ToList();
        ViewBag.TopItems = topItems;

        return View();
    }

    public IActionResult Privacy() => View();
    public IActionResult AccessDenied() => View();
}
