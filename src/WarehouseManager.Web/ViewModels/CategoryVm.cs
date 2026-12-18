// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Web.ViewModels;

public class CategoryVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nhập mã nhóm hàng.")]
    [StringLength(20)]
    [Display(Name = "Mã nhóm")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập tên nhóm hàng.")]
    [StringLength(150)]
    [Display(Name = "Tên nhóm")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;
}
