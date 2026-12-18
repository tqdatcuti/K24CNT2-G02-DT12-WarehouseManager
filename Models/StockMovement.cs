// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class StockMovement
{
    [Key]
    public int Id { get; set; }

    public int InventoryId { get; set; }
    public Inventory? Inventory { get; set; }

    public MovementType MovementType { get; set; }

    public DocumentType DocumentType { get; set; }

    public int DocumentId { get; set; }

    public int? DocumentLineId { get; set; }

    [Range(-999999999, 999999999)]
    public decimal QuantityChange { get; set; }

    [Range(0, 999999999)]
    public decimal QuantityBefore { get; set; }

    [Range(0, 999999999)]
    public decimal QuantityAfter { get; set; }

    public int CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(500)]
    public string? Note { get; set; }
}