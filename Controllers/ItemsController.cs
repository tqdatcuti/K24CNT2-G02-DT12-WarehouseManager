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

[Authorize(Roles = "Admin")]
public class ItemsController(ItemService service) : Controller
{
    public async Task<IActionResult> Index(string? search, int? categoryId, bool? isActive)
    {
        var items = await service.GetAllAsync(search, categoryId, isActive);
        var categories = await service.GetCategoriesAsync();

        ViewData["Title"] = "Quản lý mặt hàng";
        ViewBag.Categories = categories;
        ViewBag.Search = search;
        ViewBag.SelectedCategory = categoryId;
        ViewBag.IsActive = isActive;

        return View(items);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null) return NotFound();
        ViewData["Title"] = $"Chi tiết mặt hàng {item.Code}";
        return View(item);
    }

    public async Task<IActionResult> Create()
    {
        ViewData["Title"] = "Tạo mặt hàng mới";
        ViewBag.Categories = await service.GetCategoriesAsync();
        ViewBag.Units = await service.GetUnitsAsync();
        return View(new Item { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Item item)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CreateAsync(item);
                TempData["Message"] = "Đã tạo mặt hàng mới.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
        ViewData["Title"] = "Tạo mặt hàng mới";
        ViewBag.Categories = await service.GetCategoriesAsync();
        ViewBag.Units = await service.GetUnitsAsync();
        return View(item);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await service.GetByIdAsync(id);
        if (item is null) return NotFound();
        ViewData["Title"] = $"Sửa mặt hàng {item.Code}";
        ViewBag.Categories = await service.GetCategoriesAsync();
        ViewBag.Units = await service.GetUnitsAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Item item)
    {
        if (id != item.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateAsync(item);
                TempData["Message"] = "Đã cập nhật mặt hàng.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
        ViewData["Title"] = $"Sửa mặt hàng {item.Code}";
        ViewBag.Categories = await service.GetCategoriesAsync();
        ViewBag.Units = await service.GetUnitsAsync();
        return View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            TempData["Message"] = "Đã xóa mặt hàng.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // Category management
    public async Task<IActionResult> Categories()
    {
        var cats = await service.GetCategoriesAsync();
        ViewData["Title"] = "Quản lý nhóm hàng";
        return View(cats);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(Category c)
    {
        try
        {
            await service.CreateCategoryAsync(c);
            TempData["Message"] = "Đã tạo nhóm hàng.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(Category c)
    {
        try
        {
            await service.UpdateCategoryAsync(c);
            TempData["Message"] = "Đã cập nhật nhóm hàng.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            await service.DeleteCategoryAsync(id);
            TempData["Message"] = "Đã xóa nhóm hàng.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Categories));
    }

    // Unit management
    public async Task<IActionResult> Units()
    {
        var units = await service.GetUnitsAsync();
        ViewData["Title"] = "Quản lý đơn vị tính";
        return View(units);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUnit(Unit u)
    {
        try
        {
            await service.CreateUnitAsync(u);
            TempData["Message"] = "Đã tạo đơn vị tính.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Units));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateUnit(Unit u)
    {
        try
        {
            await service.UpdateUnitAsync(u);
            TempData["Message"] = "Đã cập nhật đơn vị tính.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Units));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUnit(int id)
    {
        try
        {
            await service.DeleteUnitAsync(id);
            TempData["Message"] = "Đã xóa đơn vị tính.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Units));
    }
}
