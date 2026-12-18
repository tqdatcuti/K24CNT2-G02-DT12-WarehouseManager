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
public class StocktakesController(WarehouseDbContext db, StocktakeService service) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        var stocktakes = await service.GetAllAsync(f, t, status, warehouseId, search);

        ViewData["Title"] = "Kiểm kê tồn kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Search = search;

        return View(stocktakes);
    }

    public async Task<IActionResult> Details(int id)
    {
        var s = await service.GetByIdAsync(id);
        if (s is null) return NotFound();
        ViewData["Title"] = $"Chi tiết kiểm kê {s.Code}";
        return View(s);
    }

    public async Task<IActionResult> Create(int? warehouseId)
    {
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var selectedWh = warehouseId ?? warehouses.FirstOrDefault()?.Id;

        if (!selectedWh.HasValue) return NotFound();

        var st = await service.CreateAsync(selectedWh.Value, int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0);

        TempData["Message"] = $"Đã tạo phiếu kiểm kê {st.Code} (nháp).";
        return RedirectToAction(nameof(Edit), new { id = st.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var s = await service.GetByIdAsync(id);
        if (s is null || s.Status != DocumentStatus.Draft) return NotFound();

        ViewData["Title"] = $"Nhập số lượng thực tế - {s.Code}";
        ViewBag.Warehouse = await db.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == s.WarehouseId);
        return View(s);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Stocktake s)
    {
        if (id != s.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateDraftAsync(s);
                TempData["Message"] = "Đã cập nhật số lượng thực tế.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        // Entity bind từ form không có WarehouseId/Code -> lấy phiếu đã lưu để render lại form lỗi đúng
        var existing = await service.GetByIdAsync(id);
        ViewData["Title"] = $"Nhập số lượng thực tế - {existing?.Code ?? s.Code}";
        ViewBag.Warehouse = existing != null
            ? await db.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == existing.WarehouseId)
            : null;
        if (existing != null && (s.Lines == null || s.Lines.Count == 0))
            s.Lines = existing.Lines;
        if (s.Lines != null)
        {
            foreach (var l in s.Lines)
            {
                l.Item ??= existing?.Lines.FirstOrDefault(x => x.ItemId == l.ItemId)?.Item;
            }
        }
        if (existing != null) s.Code = existing.Code;
        return View(s);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var userId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
        try
        {
            await service.ConfirmAsync(id, userId);
            TempData["Message"] = "Đã xác nhận phiếu kiểm kê.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await service.CancelAsync(id);
            TempData["Message"] = "Đã hủy phiếu kiểm kê.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await db.Stocktakes.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (s is null || s.Status != DocumentStatus.Draft) return NotFound();

        db.StocktakeLines.RemoveRange(s.Lines);
        db.Stocktakes.Remove(s);
        await db.SaveChangesAsync();
        TempData["Message"] = "Đã xóa phiếu kiểm kê nháp.";
        return RedirectToAction(nameof(Index));
    }
}
