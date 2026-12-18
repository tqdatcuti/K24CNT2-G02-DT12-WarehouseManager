// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Role
{
    [Key]
    [Display(Name = "Mã vai trò")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Mã vai trò không được để trống")]
    [StringLength(20, ErrorMessage = "Mã vai trò không vượt quá 20 ký tự")]
    [Display(Name = "Mã vai trò")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên vai trò không được để trống")]
    [StringLength(100, ErrorMessage = "Tên vai trò không vượt quá 100 ký tự")]
    [Display(Name = "Tên vai trò")]
    public string Name { get; set; } = string.Empty;

    // Một vai trò gắn với nhiều tài khoản đăng nhập.
    public ICollection<User> Users { get; set; } = [];
}
