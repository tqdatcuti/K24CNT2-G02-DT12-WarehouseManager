// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class Item
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int UnitId { get; set; }
    public Unit? Unit { get; set; }

    [Range(0, 999999999)]
    public decimal MinStock { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Inventory> Inventories { get; set; } = [];
    public ICollection<ReceiptLine> ReceiptLines { get; set; } = [];
    public ICollection<IssueLine> IssueLines { get; set; } = [];
    public ICollection<TransferLine> TransferLines { get; set; } = [];
    public ICollection<StocktakeLine> StocktakeLines { get; set; } = [];
}