// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManager.Services;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.ViewModels;

namespace WarehouseManager.Web.Controllers;

[Authorize]
public class WarehousesController(WarehouseService warehouseService) : Controller
{

    public async Task<IActionResult> Index(string? q)
    {
        var data = await warehouseService.SearchAsync(q);
        ViewBag.Query = q;
        return View(data);
    }

    public async Task<IActionResult> Details(int id)
    {
        var item = await warehouseService.GetAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public IActionResult Create() => View(new WarehouseVm());

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(WarehouseVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var (ok, error) = await warehouseService.SaveAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(vm);
        }
        TempData["Message"] = "Đã thêm kho.";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await warehouseService.GetAsync(id);
        if (item is null)
        {
            return NotFound();
        }
        return View(WarehouseVm.FromEntity(item));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Edit(WarehouseVm vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }
        var (ok, error) = await warehouseService.SaveAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(vm);
        }
        TempData["Message"] = "Đã cập nhật kho.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Toggle(int id)
    {
        var (ok, error) = await warehouseService.ToggleAsync(id);
        TempData[ok ? "Message" : "Error"] = ok ? "Đã đổi trạng thái kho." : error;
        return RedirectToAction(nameof(Index));
    }
}
