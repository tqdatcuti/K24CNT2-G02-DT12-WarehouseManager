// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.ViewModels;

public class ItemVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập mã mặt hàng.")]
    [StringLength(30)]
    [Display(Name = "Mã mặt hàng")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tên mặt hàng.")]
    [StringLength(200)]
    [Display(Name = "Tên mặt hàng")]
    public string Name { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Chọn nhóm hàng.")]
    [Display(Name = "Nhóm hàng")]
    public int CategoryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Chọn đơn vị tính.")]
    [Display(Name = "Đơn vị tính")]
    public int UnitId { get; set; }

    [Range(0, 999999999, ErrorMessage = "Tồn tối thiểu không được âm.")]
    [Display(Name = "Tồn tối thiểu")]
    public decimal MinStock { get; set; }

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;

    public static ItemVm FromEntity(Item i) => new()
    {
        Id = i.Id,
        Code = i.Code,
        Name = i.Name,
        CategoryId = i.CategoryId,
        UnitId = i.UnitId,
        MinStock = i.MinStock,
        IsActive = i.IsActive,
    };

    public Item ToEntity() => new()
    {
        Id = Id,
        Code = Code,
        Name = Name,
        CategoryId = CategoryId,
        UnitId = UnitId,
        MinStock = MinStock,
        IsActive = IsActive,
    };
}
