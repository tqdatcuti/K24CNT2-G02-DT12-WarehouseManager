// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class IssueLine
{
    [Key]
    public int Id { get; set; }

    public int IssueId { get; set; }
    public Issue? Issue { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0.001, 999999999)]
    public decimal Quantity { get; set; }
}