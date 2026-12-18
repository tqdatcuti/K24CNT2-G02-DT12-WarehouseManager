// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class User
{
    [Key]
    [Display(Name = "Mã tài khoản")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [StringLength(50, ErrorMessage = "Tên đăng nhập không vượt quá 50 ký tự")]
    [Display(Name = "Tên đăng nhập")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [StringLength(500)]
    [Display(Name = "Mật khẩu đã băm")]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Họ tên không được để trống")]
    [StringLength(100, ErrorMessage = "Họ tên không vượt quá 100 ký tự")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Vai trò")]
    public int RoleId { get; set; }
    public Role? Role { get; set; }

    // Quản trị viên khoá tài khoản thay vì xoá để giữ lịch sử chứng từ.
    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Sổ biến động do người này thực hiện.
    public ICollection<StockMovement> Movements { get; set; } = [];
}
