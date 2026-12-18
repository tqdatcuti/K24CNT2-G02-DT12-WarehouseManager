// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<StockMovement> Movements { get; set; } = [];
}