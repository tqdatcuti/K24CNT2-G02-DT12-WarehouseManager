// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class ReceiptLine
{
    [Key]
    public int Id { get; set; }

    public int ReceiptId { get; set; }
    public Receipt? Receipt { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0.001, 999999999)]
    public decimal Quantity { get; set; }

    [Range(0, 999999999)]
    public decimal UnitPrice { get; set; }
}