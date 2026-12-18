// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Category
{
    [Key]
    [Display(Name = "Mã nhóm hàng")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã nhóm hàng không được để trống")]
    [StringLength(20, ErrorMessage = "Mã nhóm hàng không vượt quá 20 ký tự")]
    [Display(Name = "Mã nhóm hàng")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên nhóm hàng không được để trống")]
    [StringLength(150, ErrorMessage = "Tên nhóm hàng không vượt quá 150 ký tự")]
    [Display(Name = "Tên nhóm hàng")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;

    public ICollection<Item> Items { get; set; } = [];
}
