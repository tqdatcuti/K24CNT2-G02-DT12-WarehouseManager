// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-01 – ba màn hình phiếu nhập, form động nhiều dòng, bộ lọc danh sách (tuần 4, nhánh feature/tuan-nhap)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.ViewModels;

public partial class ReceiptVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập số phiếu.")]
    [StringLength(30)]
    [Display(Name = "Số phiếu")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Ngày nhập")]
    [DataType(DataType.Date)]
    public DateTime ReceiptDate { get; set; } = DateTime.Today;

    [Range(1, int.MaxValue, ErrorMessage = "Chọn kho nhập.")]
    [Display(Name = "Kho")]
    public int WarehouseId { get; set; }

    [Display(Name = "Nhà cung cấp")]
    public int? PartnerId { get; set; }

    [StringLength(500)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    public List<ReceiptLineVm> Lines { get; set; } = new() { new ReceiptLineVm() };

    public List<SelectListItem> Warehouses { get; set; } = new();
    public List<SelectListItem> Partners { get; set; } = new();
    public List<SelectListItem> Items { get; set; } = new();

    public decimal TotalAmount => Lines.Sum(l => l.Quantity * l.UnitPrice);

    public Receipt ToEntity() => new()
    {
        Id = Id,
        Code = Code,
        ReceiptDate = ReceiptDate,
        WarehouseId = WarehouseId,
        PartnerId = PartnerId,
        Note = Note,
        Lines = Lines.Where(l => l.ItemId > 0 && l.Quantity > 0).Select(l => new ReceiptLine
        {
            ItemId = l.ItemId,
            Quantity = l.Quantity,
            UnitPrice = l.UnitPrice,
        }).ToList(),
    };
}

public class ReceiptLineVm
{
    [Range(1, int.MaxValue, ErrorMessage = "Chọn mặt hàng.")]
    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }

    [Range(0.001, 999999999, ErrorMessage = "Số lượng phải lớn hơn 0.")]
    [Display(Name = "Số lượng")]
    public decimal Quantity { get; set; } = 1;

    [Range(0, 999999999, ErrorMessage = "Đơn giá không được âm.")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }
}
