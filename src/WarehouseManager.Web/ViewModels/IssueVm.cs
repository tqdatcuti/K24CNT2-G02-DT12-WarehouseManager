// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-01 – phiếu xuất nhiều dòng, API tồn khả dụng theo kho (tuần 5, nhánh feature/tuan-xuat)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.ViewModels;

public class IssueVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập số phiếu.")]
    [StringLength(30)]
    [Display(Name = "Số phiếu")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Ngày xuất")]
    [DataType(DataType.Date)]
    public DateTime IssueDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Chọn kho xuất.")]
    [Display(Name = "Kho xuất")]
    public int WarehouseId { get; set; }

    [Required(ErrorMessage = "Nhập người nhận.")]
    [StringLength(150)]
    [Display(Name = "Người nhận")]
    public string Recipient { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Mục đích")]
    public string? Purpose { get; set; }

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public List<IssueLineVm> Lines { get; set; } = new() { new IssueLineVm() };

    public List<SelectListItem> Warehouses { get; set; } = new();
    public List<SelectListItem> Items { get; set; } = new();

    public Issue ToEntity() => new()
    {
        Id = Id,
        Code = Code,
        IssueDate = IssueDate,
        WarehouseId = WarehouseId,
        Recipient = Recipient,
        Purpose = Purpose,
        Note = Note,
        Lines = Lines.Where(l => l.ItemId > 0 && l.Quantity > 0).Select(l => new IssueLine
        {
            ItemId = l.ItemId,
            Quantity = l.Quantity,
        }).ToList(),
    };

    public static IssueVm FromEntity(Issue r) => new()
    {
        Id = r.Id,
        Code = r.Code,
        IssueDate = r.IssueDate,
        WarehouseId = r.WarehouseId,
        Recipient = r.Recipient,
        Purpose = r.Purpose,
        Note = r.Note,
        Lines = r.Lines.Select(l => new IssueLineVm
        {
            ItemId = l.ItemId,
            Quantity = l.Quantity,
        }).ToList(),
    };
}

public class IssueLineVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Chọn mặt hàng.")]
    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }

    [Range(0.001, 999999999, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public decimal Quantity { get; set; } = 1;
}
