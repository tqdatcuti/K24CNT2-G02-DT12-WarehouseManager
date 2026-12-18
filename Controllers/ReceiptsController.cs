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
public class ReceiptsController(WarehouseDbContext db, ReceiptService service) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        var receipts = await service.GetAllAsync(f, t, status, warehouseId, search);

        ViewData["Title"] = "Phiếu nhập kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Search = search;

        return View(receipts);
    }

    public async Task<IActionResult> Details(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (r is null) return NotFound();
        ViewData["Title"] = $"Chi tiết phiếu nhập {r.Code}";
        return View(r);
    }

    public async Task<IActionResult> Create()
    {
        var code = await service.GenerateCodeAsync();
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var suppliers = await service.GetSuppliersAsync();
        var items = await db.Items.Where(i => i.IsActive).Include(i => i.Unit).AsNoTracking().ToListAsync();

        ViewData["Title"] = "Tạo phiếu nhập";
        ViewBag.Code = code;
        ViewBag.Warehouses = warehouses;
        ViewBag.Suppliers = suppliers;
        ViewBag.Items = items;

        return View(new Receipt { ReceiptDate = DateTime.Today, Status = DocumentStatus.Draft });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Receipt r, List<ReceiptLine> lines)
    {
        var userId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                var created = await service.CreateAsync(r, lines!.Where(l => l.Quantity > 0).ToList(), userId);
                TempData["Message"] = $"Đã tạo phiếu nhập {created.Code} (nháp).";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = "Tạo phiếu nhập";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Suppliers = await service.GetSuppliersAsync();
        ViewBag.Items = await db.Items.Where(i => i.IsActive).Include(i => i.Unit).AsNoTracking().ToListAsync();
        return View(r);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var r = await service.GetByIdAsync(id);
        if (r is null || r.Status != DocumentStatus.Draft) return NotFound();

        ViewData["Title"] = $"Sửa phiếu nhập {r.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Suppliers = await service.GetSuppliersAsync();
        ViewBag.Items = await db.Items.Where(i => i.IsActive).Include(i => i.Unit).AsNoTracking().ToListAsync();

        return View(r);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Receipt r, List<ReceiptLine> lines)
    {
        if (id != r.Id) return NotFound();

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateDraftAsync(r, lines!.Where(l => l.Quantity > 0).ToList());
                TempData["Message"] = "Đã cập nhật phiếu nhập.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = $"Sửa phiếu nhập {r.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Suppliers = await service.GetSuppliersAsync();
        ViewBag.Items = await db.Items.Where(i => i.IsActive).Include(i => i.Unit).AsNoTracking().ToListAsync();
        return View(r);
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
            TempData["Message"] = "Đã xác nhận phiếu nhập.";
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
            TempData["Message"] = "Đã hủy phiếu nhập.";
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
        var r = await db.Receipts.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (r is null || r.Status != DocumentStatus.Draft) return NotFound();

        db.ReceiptLines.RemoveRange(r.Lines);
        db.Receipts.Remove(r);
        await db.SaveChangesAsync();
        TempData["Message"] = "Đã xóa phiếu nhập nháp.";
        return RedirectToAction(nameof(Index));
    }
}
