// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class Inventory
{
    [Key]
    public int Id { get; set; }

    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0, 999999999)]
    public decimal Quantity { get; set; }

    [Range(0, 999999999)]
    public decimal ReservedQuantity { get; set; }

    [Range(-999999999, 999999999)]
    public decimal AvailableQuantity => Quantity - ReservedQuantity;

    public byte[] RowVersion { get; set; } = [];

    public ICollection<StockMovement> Movements { get; set; } = [];
}