// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class StockMovement
{
    [Key]
    [Display(Name = "Mã biến động")]
    public int Id { get; set; }

    [Display(Name = "Kho")]
    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Display(Name = "Loại biến động")]
    public MovementType MovementType { get; set; }

    [Display(Name = "Loại chứng từ")]
    public DocumentType DocumentType { get; set; }

    public int DocumentId { get; set; }

    [Required]
    [StringLength(30)]
    [Display(Name = "Số chứng từ")]
    public string DocumentCode { get; set; } = string.Empty;

    // Số lượng âm là xuất kho, dương là nhập kho.
    [Display(Name = "Thay đổi")]
    public decimal Quantity { get; set; }

    [Display(Name = "Tồn sau khi đổi")]
    public decimal BalanceAfter { get; set; }

    [Display(Name = "Người thực hiện")]
    public int UserId { get; set; }
    public User? User { get; set; }

    [Display(Name = "Thời điểm")]
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}
