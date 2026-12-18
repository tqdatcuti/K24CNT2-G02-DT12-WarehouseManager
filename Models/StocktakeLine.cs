// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class StocktakeLine
{
    [Key]
    public int Id { get; set; }

    public int StocktakeId { get; set; }
    public Stocktake? Stocktake { get; set; }

    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0, 999999999)]
    public decimal SystemQuantity { get; set; }

    [Range(0, 999999999)]
    public decimal ActualQuantity { get; set; }

    [Range(-999999999, 999999999)]
    public decimal Difference => ActualQuantity - SystemQuantity;
}