// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Services;


namespace WarehouseManager.Controllers;

[Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
public class StockController(WarehouseDbContext db, StockQueryService stockQuery) : Controller
{
    public async Task<IActionResult> Index(int? warehouseId, int? categoryId, string? search, bool lowStock = false)
    {
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var categories = await db.Categories.AsNoTracking().ToListAsync();

        var stock = await stockQuery.GetStockAsync(warehouseId, categoryId, search, lowStock);

        ViewData["Title"] = "Tồn kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.Categories = categories;
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.Search = search;
        ViewBag.LowStock = lowStock;

        return View(stock);
    }

    public async Task<IActionResult> Movements(int warehouseId, int itemId, DateTime? from, DateTime? to, int page = 1)
    {
        var wh = await db.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == warehouseId);
        var item = await db.Items.Include(i => i.Unit).AsNoTracking().FirstOrDefaultAsync(i => i.Id == itemId);

        if (wh is null || item is null) return NotFound();

        var movements = await stockQuery.GetMovementsAsync(warehouseId, itemId, from, to, page);

        ViewData["Title"] = $"Nhật ký: {item.Code} - {item.Name} @ {wh.Name}";
        ViewBag.Warehouse = wh;
        ViewBag.Item = item;
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        ViewBag.Page = page;

        return View(movements);
    }

    public async Task<IActionResult> Card(DateTime? from, DateTime? to, int? warehouseId, int? itemId)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, 1, 1);
        var t = to ?? DateTime.Today;

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var card = await stockQuery.GetStockCardAsync(f, t, warehouseId, itemId);

        ViewData["Title"] = "Sổ kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.SelectedItem = itemId;

        return View(card);
    }
}
