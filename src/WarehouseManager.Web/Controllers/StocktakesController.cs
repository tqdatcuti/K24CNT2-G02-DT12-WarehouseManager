// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-01/W6-02/W6-04 – kiểm kê, ba báo cáo nhập – xuất – tồn, xuất Excel (tuần 6, nhánh feature/tuan-kiem-ke-bao-cao)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.ViewModels;

namespace WarehouseManager.Web.Controllers;

[Authorize(Roles = "Admin,QuanLyKho")]
public class StocktakesController(StocktakeService stocktakeService, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(int? warehouseId, int? status)
    {
        ViewBag.Warehouses = await context.Warehouses.Where(w => w.IsActive)
            .OrderBy(w => w.Code).ToListAsync();
        ViewBag.WarehouseId = warehouseId;
        ViewBag.Status = status;
        return View(await stocktakeService.SearchAsync(warehouseId, status));
    }

    public async Task<IActionResult> Details(int id)
    {
        var doc = await stocktakeService.GetAsync(id);
        return doc is null ? NotFound() : View(doc);
    }

    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create()
    {
        ViewBag.Warehouses = await context.Warehouses.Where(w => w.IsActive)
            .OrderBy(w => w.Code).ToListAsync();
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Create(int warehouseId, string? note)
    {
        var (ok, error, id) = await stocktakeService.CreateAsync(warehouseId, note, UserId());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            ViewBag.Warehouses = await context.Warehouses.Where(w => w.IsActive)
                .OrderBy(w => w.Code).ToListAsync();
            return View();
        }
        TempData["Message"] = "Đã lập phiếu kiểm kê, nhập số thực tế rồi xác nhận.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> SaveActual(int id, Dictionary<int, decimal> actual, string? reason)
    {
        var (ok, error) = await stocktakeService.SaveActualAsync(id, actual, reason);
        TempData[ok ? "Message" : "Error"] = ok ? "Đã lưu số thực tế." : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Confirm(int id)
    {
        var (ok, error) = await stocktakeService.ConfirmAsync(id, UserId());
        TempData[ok ? "Message" : "Error"] = ok
            ? "Đã xác nhận kiểm kê và cập nhật tồn theo số thực tế."
            : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private int UserId() =>
        int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id)
            ? id : 0;
}
