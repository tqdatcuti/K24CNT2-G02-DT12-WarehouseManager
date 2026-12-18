// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.ViewModels;

namespace WarehouseManager.Web.Controllers;

[Authorize]
public class ItemsController(ItemService itemService, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(string? q, int? categoryId)
    {
        ViewBag.Query = q;
        ViewBag.CategoryId = await CategoriesAsync(categoryId);
        return View(await itemService.SearchAsync(q, categoryId));
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await itemService.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create()
    {
        await FillListsAsync();
        return View(new ItemVm());
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(ItemVm vm)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync();
            return View(vm);
        }
        var (ok, error) = await itemService.SaveAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync();
            return View(vm);
        }
        TempData["Message"] = "Đã thêm mặt hàng.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await itemService.GetAsync(id);
        if (item is null)
        {
            return NotFound();
        }
        await FillListsAsync();
        return View(ItemVm.FromEntity(item));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(ItemVm vm)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync();
            return View(vm);
        }
        var (ok, error) = await itemService.SaveAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync();
            return View(vm);
        }
        TempData["Message"] = "Đã cập nhật mặt hàng.";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillListsAsync()
    {
        ViewBag.Categories = new SelectList(
            await context.Categories.OrderBy(c => c.Code).ToListAsync(), "Id", "Name");
        ViewBag.Units = new SelectList(
            await context.Units.OrderBy(u => u.Code).ToListAsync(), "Id", "Name");
    }

    private async Task<SelectList> CategoriesAsync(int? selected) =>
        new(await context.Categories.OrderBy(c => c.Code).ToListAsync(),
            "Id", "Name", selected);
}
