// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class TransferLine
{
    [Key]
    public int Id { get; set; }

    public int TransferId { get; set; }
    public Transfer? Transfer { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0.001, 999999999)]
    public decimal Quantity { get; set; }
}