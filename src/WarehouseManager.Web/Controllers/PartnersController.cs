// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.Controllers;

[Authorize]
public class PartnersController(AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(string? q)
    {
        var query = context.Partners.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(p => p.Name.Contains(q) || (p.Phone ?? "").Contains(q));
        }
        ViewBag.Query = q;
        return View(await query.OrderBy(p => p.Name).ToListAsync());
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public IActionResult Create() => View(new Partner());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(Partner model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        model.Name = model.Name.Trim();
        context.Partners.Add(model);
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã thêm đối tác.";
        return RedirectToAction(nameof(Index));
    }

    // Bổ sung trong bản đầy đủ WarehouseManager-Full (trước đây đối tác chỉ có Thêm).
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await context.Partners.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id, Partner form)
    {
        var model = await context.Partners.FindAsync(id);
        if (model is null)
        {
            return NotFound();
        }
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        model.Name = form.Name.Trim();
        model.Phone = form.Phone;
        model.Address = form.Address;
        model.Kind = form.Kind;
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã cập nhật đối tác.";
        return RedirectToAction(nameof(Index));
    }
}
