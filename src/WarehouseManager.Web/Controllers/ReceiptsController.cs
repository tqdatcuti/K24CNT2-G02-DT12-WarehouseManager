// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-01 – ba màn hình phiếu nhập, form động nhiều dòng, bộ lọc danh sách (tuần 4, nhánh feature/tuan-nhap)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;
using WarehouseManager.Web.ViewModels;

namespace WarehouseManager.Web.Controllers;

[Authorize]
public class ReceiptsController(ReceiptService receiptService, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(string? q, int? status)
    {
        ViewBag.Query = q;
        ViewBag.Status = new SelectList(new[]
        {
            new { Value = "", Text = "Tất cả trạng thái" },
            new { Value = "0", Text = "Nháp" },
            new { Value = "1", Text = "Chờ duyệt" },
            new { Value = "2", Text = "Đã xác nhận" },
            new { Value = "3", Text = "Đã hủy" },
        }, "Value", "Text", status?.ToString());
        return View(await receiptService.SearchAsync(q, status));
    }

    public async Task<IActionResult> Details(int id)
    {
        var receipt = await receiptService.GetAsync(id);
        return receipt is null ? NotFound() : View(receipt);
    }

    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Create()
    {
        var vm = new ReceiptVm { Code = await receiptService.NextCodeAsync() };
        await FillListsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Create(ReceiptVm vm)
    {
        RemoveEmptyLines(vm);
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm);
            return View(vm);
        }
        var (ok, error, id) = await receiptService.CreateAsync(vm.ToEntity(), UserId());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync(vm);
            return View(vm);
        }
        TempData["Message"] = "Đã lưu phiếu nhập ở trạng thái Nháp.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var receipt = await receiptService.GetAsync(id);
        if (receipt is null)
        {
            return NotFound();
        }
        if (receipt.Status != DocumentStatus.Draft)
        {
            TempData["Error"] = "Chỉ sửa được phiếu nhập ở trạng thái Nháp.";
            return RedirectToAction(nameof(Details), new { id });
        }
        var vm = ReceiptVm.FromEntity(receipt);
        await FillListsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Edit(int id, ReceiptVm vm)
    {
        vm.Id = id;
        RemoveEmptyLines(vm);
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm);
            return View(vm);
        }
        var (ok, error) = await receiptService.UpdateAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync(vm);
            return View(vm);
        }
        TempData["Message"] = "Đã cập nhật phiếu nhập.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Confirm(int id, byte[] rowVersion)
    {
        var (ok, error) = await receiptService.ConfirmAsync(id, UserId(), rowVersion);
        TempData[ok ? "Message" : "Error"] = ok
            ? "Đã xác nhận phiếu nhập và cộng tồn kho."
            : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Cancel(int id)
    {
        var (ok, error) = await receiptService.CancelAsync(id, UserId());
        TempData[ok ? "Message" : "Error"] = ok ? "Đã hủy phiếu nhập." : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private int UserId() =>
        int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id)
            ? id : 0;

    private static void RemoveEmptyLines(ReceiptVm vm)
    {
        vm.Lines = vm.Lines.Where(l => l.ItemId > 0 || l.Quantity > 0).ToList();
        if (vm.Lines.Count == 0)
        {
            vm.Lines.Add(new ReceiptLineVm());
        }
    }

    private async Task FillListsAsync(ReceiptVm vm)
    {
        vm.Warehouses = await context.Warehouses.Where(w => w.IsActive)
            .OrderBy(w => w.Code)
            .Select(w => new SelectListItem(w.Code + " – " + w.Name, w.Id.ToString()))
            .ToListAsync();
        vm.Partners = await context.Partners.OrderBy(p => p.Name)
            .Select(p => new SelectListItem(p.Name, p.Id.ToString()))
            .ToListAsync();
        vm.Items = await context.Items.Where(i => i.IsActive).OrderBy(i => i.Code)
            .Select(i => new SelectListItem(i.Code + " – " + i.Name, i.Id.ToString()))
            .ToListAsync();
    }
}
