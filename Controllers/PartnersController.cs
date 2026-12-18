// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;


namespace WarehouseManager.Controllers;

[Authorize(Roles = "Admin")]
public class PartnersController(WarehouseDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, PartnerKind? kind)
    {
        var q = db.Partners.AsNoTracking().OrderBy(p => p.Name).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(p => p.Name.Contains(search) || (p.Phone != null && p.Phone.Contains(search)));

        if (kind.HasValue)
            q = q.Where(p => p.Kind == kind);

        var partners = await q.ToListAsync();

        ViewData["Title"] = "Quản lý đối tác";
        ViewBag.Search = search;
        ViewBag.Kind = kind;

        return View(partners);
    }

    public async Task<IActionResult> Details(int id)
    {
        var p = await db.Partners.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();

        var receipts = await db.Receipts.Where(r => r.PartnerId == id).OrderByDescending(r => r.ReceiptDate).Take(10).AsNoTracking().ToListAsync();
        var issues = await db.Issues.Where(i => i.PartnerId == id).OrderByDescending(i => i.IssueDate).Take(10).AsNoTracking().ToListAsync();

        ViewData["Title"] = $"Chi tiết đối tác {p.Name}";
        ViewBag.RecentReceipts = receipts;
        ViewBag.RecentIssues = issues;

        return View(p);
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Tạo đối tác mới";
        return View(new Partner { Kind = PartnerKind.Supplier });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Partner p)
    {
        if (ModelState.IsValid)
        {
            db.Partners.Add(p);
            await db.SaveChangesAsync();
            TempData["Message"] = "Đã tạo đối tác mới.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = "Tạo đối tác mới";
        return View(p);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var p = await db.Partners.FindAsync(id);
        if (p is null) return NotFound();
        ViewData["Title"] = $"Sửa đối tác {p.Name}";
        return View(p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Partner p)
    {
        if (id != p.Id) return NotFound();

        if (ModelState.IsValid)
        {
            db.Update(p);
            await db.SaveChangesAsync();
            TempData["Message"] = "Đã cập nhật đối tác.";
            return RedirectToAction(nameof(Index));
        }
        ViewData["Title"] = $"Sửa đối tác {p.Name}";
        return View(p);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await db.Partners.FindAsync(id);
        if (p is null) return NotFound();

        if (await db.Receipts.AnyAsync(r => r.PartnerId == id) ||
            await db.Issues.AnyAsync(i => i.PartnerId == id))
        {
            TempData["Error"] = "Đối tác đang được sử dụng, không thể xóa.";
            return RedirectToAction(nameof(Index));
        }

        db.Partners.Remove(p);
        await db.SaveChangesAsync();
        TempData["Message"] = "Đã xóa đối tác.";
        return RedirectToAction(nameof(Index));
    }
}
