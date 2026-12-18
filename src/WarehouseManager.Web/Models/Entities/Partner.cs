// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Partner
{
    [Key]
    [Display(Name = "Mã đối tác")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đối tác không được để trống")]
    [StringLength(200, ErrorMessage = "Tên đối tác không vượt quá 200 ký tự")]
    [Display(Name = "Tên đối tác")]
    public string Name { get; set; } = string.Empty;

    [StringLength(30, ErrorMessage = "Số điện thoại không vượt quá 30 ký tự")]
    [Display(Name = "Số điện thoại")]
    public string? Phone { get; set; }

    [StringLength(250, ErrorMessage = "Địa chỉ không vượt quá 250 ký tự")]
    [Display(Name = "Địa chỉ")]
    public string? Address { get; set; }

    // Một đối tác có thể vừa cung cấp vừa nhận hàng.
    [Display(Name = "Loại đối tác")]
    public PartnerKind Kind { get; set; }

    public ICollection<Receipt> Receipts { get; set; } = [];
}

public enum PartnerKind
{
    Supplier = 1,
    Customer = 2,
    Both = 3,
}
