// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Unit
{
    [Key]
    [Display(Name = "Mã đơn vị tính")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã đơn vị tính không được để trống")]
    [StringLength(20, ErrorMessage = "Mã đơn vị tính không vượt quá 20 ký tự")]
    [Display(Name = "Mã đơn vị tính")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên đơn vị tính không được để trống")]
    [StringLength(50, ErrorMessage = "Tên đơn vị tính không vượt quá 50 ký tự")]
    [Display(Name = "Tên đơn vị tính")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Item> Items { get; set; } = [];
}
