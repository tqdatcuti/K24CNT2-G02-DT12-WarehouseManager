// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Warehouse
{
    [Key]
    [Display(Name = "Mã kho")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã kho không được để trống")]
    [StringLength(20, ErrorMessage = "Mã kho không vượt quá 20 ký tự")]
    [Display(Name = "Mã kho")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên kho không được để trống")]
    [StringLength(150, ErrorMessage = "Tên kho không vượt quá 150 ký tự")]
    [Display(Name = "Tên kho")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Địa chỉ không vượt quá 250 ký tự")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    // Chỉ một kho được đánh dấu mặc định để phiếu mới tự chọn sẵn.
    [Display(Name = "Kho mặc định")]
    public bool IsDefault { get; set; }

    [Display(Name = "Đang sử dụng")]
    public bool IsActive { get; set; } = true;

    public ICollection<Inventory> Inventories { get; set; } = [];
    public ICollection<Receipt> Receipts { get; set; } = [];
    public ICollection<Issue> Issues { get; set; } = [];
    public ICollection<Stocktake> Stocktakes { get; set; } = [];
}
