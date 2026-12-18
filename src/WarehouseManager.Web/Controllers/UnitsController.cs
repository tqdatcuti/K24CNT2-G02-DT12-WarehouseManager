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
public class UnitsController(AppDbContext context) : Controller
{

    public async Task<IActionResult> Index() =>
        View(await context.Units.AsNoTracking().OrderBy(u => u.Code).ToListAsync());

    [Authorize(Roles = "Admin,QuanLyKho")]
    public IActionResult Create() => View(new Unit());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(Unit model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        if (await context.Units.AnyAsync(u => u.Code == model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã đơn vị đã tồn tại.");
        }
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        context.Units.Add(model);
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã thêm đơn vị tính.";
        return RedirectToAction(nameof(Index));
    }

    // Bổ sung trong bản đầy đủ WarehouseManager-Full (trước đây đơn vị tính chỉ có Thêm).
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await context.Units.FindAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id, Unit form)
    {
        var model = await context.Units.FindAsync(id);
        if (model is null)
        {
            return NotFound();
        }
        form.Code = form.Code.Trim().ToUpperInvariant();
        if (await context.Units.AnyAsync(u => u.Code == form.Code && u.Id != id))
        {
            ModelState.AddModelError(nameof(form.Code), "Mã đơn vị đã tồn tại.");
        }
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        model.Code = form.Code;
        model.Name = form.Name.Trim();
        await context.SaveChangesAsync();
        TempData["Message"] = "Đã cập nhật đơn vị tính.";
        return RedirectToAction(nameof(Index));
    }
}
