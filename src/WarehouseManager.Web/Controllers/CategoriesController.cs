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
public class CategoriesController(AppDbContext context) : Controller
{

    public async Task<IActionResult> Index() =>
        View(await context.Categories.AsNoTracking().OrderBy(c => c.Code).ToListAsync());

    [Authorize(Roles = "Admin,QuanLyKho")]
    public IActionResult Create() => View(new Category());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(Category model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        if (await context.Categories.AnyAsync(c => c.Code == model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã nhóm hàng đã tồn tại.");
        }
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        context.Categories.Add(model);
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã thêm nhóm hàng.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await context.Categories.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id, Category form)
    {
        var model = await context.Categories.FindAsync(id);
        if (model is null)
        {
            return NotFound();
        }
        form.Code = form.Code.Trim().ToUpperInvariant();
        if (await context.Categories.AnyAsync(c => c.Code == form.Code && c.Id != id))
        {
            ModelState.AddModelError(nameof(form.Code), "Mã nhóm hàng đã tồn tại.");
        }
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        model.Code = form.Code;
        model.Name = form.Name;
        model.IsActive = form.IsActive;
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã cập nhật nhóm hàng.";
        return RedirectToAction(nameof(Index));
    }
}
