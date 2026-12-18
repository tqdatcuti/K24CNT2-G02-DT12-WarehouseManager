// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-01 – phiếu xuất nhiều dòng, API tồn khả dụng theo kho (tuần 5, nhánh feature/tuan-xuat)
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
public class IssuesController(IssueService issueService, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(string? q, int? status)
    {
        ViewBag.Query = q;
        ViewBag.Status = StatusList(status);
        return View(await issueService.SearchAsync(q, status));
    }

    public async Task<IActionResult> Details(int id)
    {
        var issue = await issueService.GetAsync(id);
        return issue is null ? NotFound() : View(issue);
    }

    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Create()
    {
        var vm = new IssueVm { Code = await issueService.NextCodeAsync() };
        await FillListsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Create(IssueVm vm)
    {
        RemoveEmptyLines(vm);
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm);
            return View(vm);
        }
        var (ok, error, id) = await issueService.CreateAsync(vm.ToEntity(), UserId());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync(vm);
            return View(vm);
        }
        TempData["Message"] = "Đã lưu phiếu xuất ở trạng thái Nháp.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Edit(int id)
    {
        var issue = await issueService.GetAsync(id);
        if (issue is null)
        {
            return NotFound();
        }
        if (issue.Status != DocumentStatus.Draft)
        {
            TempData["Error"] = "Chỉ sửa được phiếu xuất ở trạng thái Nháp.";
            return RedirectToAction(nameof(Details), new { id });
        }
        var vm = IssueVm.FromEntity(issue);
        await FillListsAsync(vm);
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho,NhanVienKho")]
    public async Task<IActionResult> Edit(int id, IssueVm vm)
    {
        vm.Id = id;
        RemoveEmptyLines(vm);
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm);
            return View(vm);
        }
        var (ok, error) = await issueService.UpdateAsync(vm.ToEntity());
        if (!ok)
        {
            ModelState.AddModelError(string.Empty, error!);
            await FillListsAsync(vm);
            return View(vm);
        }
        TempData["Message"] = "Đã cập nhật phiếu xuất.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Confirm(int id, byte[] rowVersion)
    {
        var (ok, error) = await issueService.ConfirmAsync(id, UserId(), rowVersion);
        TempData[ok ? "Message" : "Error"] = ok
            ? "Đã xác nhận phiếu xuất và trừ tồn kho."
            : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,QuanLyKho")]
    public async Task<IActionResult> Cancel(int id)
    {
        var (ok, error) = await issueService.CancelAsync(id, UserId());
        TempData[ok ? "Message" : "Error"] = ok ? "Đã hủy phiếu xuất." : error;
        return RedirectToAction(nameof(Details), new { id });
    }

    private int UserId() =>
        int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id)
            ? id : 0;

    private static void RemoveEmptyLines(IssueVm vm)
    {
        vm.Lines = vm.Lines.Where(l => l.ItemId > 0 || l.Quantity > 0).ToList();
        if (vm.Lines.Count == 0)
        {
            vm.Lines.Add(new IssueLineVm());
        }
    }

    private static SelectList StatusList(int? status) => new(new[]
    {
        new { Value = "", Text = "Tất cả trạng thái" },
        new { Value = "0", Text = "Nháp" },
        new { Value = "1", Text = "Chờ duyệt" },
        new { Value = "2", Text = "Đã xác nhận" },
        new { Value = "3", Text = "Đã hủy" },
    }, "Value", "Text", status?.ToString());

    private async Task FillListsAsync(IssueVm vm)
    {
        vm.Warehouses = await context.Warehouses.Where(w => w.IsActive).OrderBy(w => w.Code)
            .Select(w => new SelectListItem(w.Code + " – " + w.Name, w.Id.ToString())).ToListAsync();
        vm.Items = await context.Items.Where(i => i.IsActive).OrderBy(i => i.Code)
            .Select(i => new SelectListItem(i.Code + " – " + i.Name, i.Id.ToString())).ToListAsync();
    }
}
