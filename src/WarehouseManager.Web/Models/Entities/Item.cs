// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Item
{
    [Key]
    [Display(Name = "Mã mặt hàng")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã mặt hàng không được để trống")]
    [StringLength(30, ErrorMessage = "Mã mặt hàng không vượt quá 30 ký tự")]
    [Display(Name = "Mã mặt hàng")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên mặt hàng không được để trống")]
    [StringLength(200, ErrorMessage = "Tên mặt hàng không vượt quá 200 ký tự")]
    [Display(Name = "Tên mặt hàng")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Nhóm hàng")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Display(Name = "Đơn vị tính")]
    public int UnitId { get; set; }
    public Unit? Unit { get; set; }

    // Ngưỡng cảnh báo: tồn dưới mức này sẽ được tô màu ở màn hình tồn kho.
    [Range(0, 999999999, ErrorMessage = "Tồn tối thiểu không được âm")]
    [Display(Name = "Tồn tối thiểu")]
    public decimal MinStock { get; set; }

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;

    public ICollection<Inventory> Inventories { get; set; } = [];
}
