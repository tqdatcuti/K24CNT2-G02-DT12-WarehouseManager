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
public class WarehousesController(WarehouseService service) : Controller
{
    public async Task<IActionResult> Index()
    {
        var warehouses = await service.GetAllAsync();
        ViewData["Title"] = "Quản lý kho";
        return View(warehouses);
    }

    public async Task<IActionResult> Details(int id)
    {
        var w = await service.GetByIdAsync(id);
        if (w is null) return NotFound();
        ViewData["Title"] = $"Chi tiết kho {w.Code}";
        return View(w);
    }

    public IActionResult Create()
    {
        ViewData["Title"] = "Tạo kho mới";
        return View(new Warehouse { IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Warehouse w)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await service.CreateAsync(w, 1); // TODO: get actual userId
                TempData["Message"] = "Đã tạo kho mới.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
        ViewData["Title"] = "Tạo kho mới";
        return View(w);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var w = await service.GetByIdAsync(id);
        if (w is null) return NotFound();
        ViewData["Title"] = $"Sửa kho {w.Code}";
        return View(w);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Warehouse w)
    {
        if (id != w.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await service.UpdateAsync(w);
                TempData["Message"] = "Đã cập nhật kho.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }
        ViewData["Title"] = $"Sửa kho {w.Code}";
        return View(w);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await service.DeleteAsync(id);
            TempData["Message"] = "Đã xóa kho.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
