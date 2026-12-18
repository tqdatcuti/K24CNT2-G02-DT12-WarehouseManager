// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.ViewModels;

public class WarehouseVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập mã kho.")]
    [StringLength(20, ErrorMessage = "Mã kho tối đa 20 ký tự.")]
    [Display(Name = "Mã kho")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tên kho.")]
    [StringLength(150, ErrorMessage = "Tên kho tối đa 150 ký tự.")]
    [Display(Name = "Tên kho")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    [Display(Name = "Kho mặc định")]
    public bool IsDefault { get; set; }

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;

    public static WarehouseVm FromEntity(Warehouse w) => new()
    {
        Id = w.Id,
        Code = w.Code,
        Name = w.Name,
        Address = w.Address,
        IsDefault = w.IsDefault,
        IsActive = w.IsActive,
    };

    public Warehouse ToEntity() => new()
    {
        Id = Id,
        Code = Code,
        Name = Name,
        Address = Address,
        IsDefault = IsDefault,
        IsActive = IsActive,
    };
}
