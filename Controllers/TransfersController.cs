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

[Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
public class TransfersController(WarehouseDbContext db, TransferService service) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, DocumentStatus? status, int? fromWarehouseId, int? toWarehouseId, string? search)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        var transfers = await service.GetAllAsync(f, t, status, fromWarehouseId, toWarehouseId, search);

        ViewData["Title"] = "Điều chuyển kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.SelectedFromWarehouse = fromWarehouseId;
        ViewBag.SelectedToWarehouse = toWarehouseId;
        ViewBag.Search = search;

        return View(transfers);
    }

    public async Task<IActionResult> Details(int id)
    {
        var t = await service.GetByIdAsync(id);
        if (t is null) return NotFound();
        ViewData["Title"] = $"Chi tiết điều chuyển {t.Code}";
        return View(t);
    }

    public async Task<IActionResult> Create()
    {
        var code = await service.GenerateCodeAsync();
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();

        ViewData["Title"] = "Tạo phiếu điều chuyển";
        ViewBag.Code = code;
        ViewBag.Warehouses = warehouses;
        ViewBag.Items = items;

        return View(new Transfer { TransferDate = DateTime.Today, Status = DocumentStatus.Draft });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Transfer t, List<TransferLine> lines)
    {
        var userId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                var created = await service.CreateAsync(t, lines!.Where(l => l.Quantity > 0).ToList(), userId);
                TempData["Message"] = $"Đã tạo phiếu điều chuyển {created.Code} (nháp).";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = "Tạo phiếu điều chuyển";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();
        return View(t);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await service.GetByIdAsync(id);
        if (t is null || t.Status != DocumentStatus.Draft) return NotFound();

        ViewData["Title"] = $"Sửa phiếu điều chuyển {t.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();

        return View(t);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Transfer t, List<TransferLine> lines)
    {
        if (id != t.Id) return NotFound();

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateDraftAsync(t, lines!.Where(l => l.Quantity > 0).ToList());
                TempData["Message"] = "Đã cập nhật phiếu điều chuyển.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = $"Sửa phiếu điều chuyển {t.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();
        return View(t);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Confirm(int id)
    {
        var userId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;
        try
        {
            await service.ConfirmAsync(id, userId);
            TempData["Message"] = "Đã xác nhận phiếu điều chuyển.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await service.CancelAsync(id);
            TempData["Message"] = "Đã hủy phiếu điều chuyển.";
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
        var t = await db.Transfers.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (t is null || t.Status != DocumentStatus.Draft) return NotFound();

        db.TransferLines.RemoveRange(t.Lines);
        db.Transfers.Remove(t);
        await db.SaveChangesAsync();
        TempData["Message"] = "Đã xóa phiếu điều chuyển nháp.";
        return RedirectToAction(nameof(Index));
    }
}
