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
public class IssuesController(WarehouseDbContext db, IssueService service) : Controller
{
    public async Task<IActionResult> Index(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var f = from ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var t = to ?? DateTime.Today;

        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();

        var issues = await service.GetAllAsync(f, t, status, warehouseId, search);

        ViewData["Title"] = "Phiếu xuất kho";
        ViewBag.Warehouses = warehouses;
        ViewBag.From = f.ToString("yyyy-MM-dd");
        ViewBag.To = t.ToString("yyyy-MM-dd");
        ViewBag.Status = status;
        ViewBag.SelectedWarehouse = warehouseId;
        ViewBag.Search = search;

        return View(issues);
    }

    public async Task<IActionResult> Details(int id)
    {
        var i = await service.GetByIdAsync(id);
        if (i is null) return NotFound();
        ViewData["Title"] = $"Chi tiết phiếu xuất {i.Code}";
        return View(i);
    }

    public async Task<IActionResult> Create()
    {
        var code = await service.GenerateCodeAsync();
        var warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        var customers = await service.GetCustomersAsync();
        var items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();

        ViewData["Title"] = "Tạo phiếu xuất";
        ViewBag.Code = code;
        ViewBag.Warehouses = warehouses;
        ViewBag.Customers = customers;
        ViewBag.Items = items;

        return View(new Issue { IssueDate = DateTime.Today, Status = DocumentStatus.Draft });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Issue i, List<IssueLine> lines)
    {
        var userId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var uid) ? uid : 0;

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                var created = await service.CreateAsync(i, lines!.Where(l => l.Quantity > 0).ToList(), userId);
                TempData["Message"] = $"Đã tạo phiếu xuất {created.Code} (nháp).";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = "Tạo phiếu xuất";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Customers = await service.GetCustomersAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();
        return View(i);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var i = await service.GetByIdAsync(id);
        if (i is null || i.Status != DocumentStatus.Draft) return NotFound();

        ViewData["Title"] = $"Sửa phiếu xuất {i.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Customers = await service.GetCustomersAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();

        return View(i);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Issue i, List<IssueLine> lines)
    {
        if (id != i.Id) return NotFound();

        if (lines is null || lines.Count == 0)
            ModelState.AddModelError("", "Phải có ít nhất 1 dòng hàng.");

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateDraftAsync(i, lines!.Where(l => l.Quantity > 0).ToList());
                TempData["Message"] = "Đã cập nhật phiếu xuất.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        ViewData["Title"] = $"Sửa phiếu xuất {i.Code}";
        ViewBag.Warehouses = await db.Warehouses.Where(w => w.IsActive).AsNoTracking().ToListAsync();
        ViewBag.Customers = await service.GetCustomersAsync();
        ViewBag.Items = await db.Items.Where(it => it.IsActive).Include(it => it.Unit).AsNoTracking().ToListAsync();
        return View(i);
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
            TempData["Message"] = "Đã xác nhận phiếu xuất.";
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
            TempData["Message"] = "Đã hủy phiếu xuất.";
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
        var i = await db.Issues.Include(x => x.Lines).FirstOrDefaultAsync(x => x.Id == id);
        if (i is null || i.Status != DocumentStatus.Draft) return NotFound();

        db.IssueLines.RemoveRange(i.Lines);
        db.Issues.Remove(i);
        await db.SaveChangesAsync();
        TempData["Message"] = "Đã xóa phiếu xuất nháp.";
        return RedirectToAction(nameof(Index));
    }
}
