// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class Warehouse
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Address { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Inventory> Inventories { get; set; } = [];
    public ICollection<Receipt> Receipts { get; set; } = [];
    public ICollection<Issue> Issues { get; set; } = [];
    public ICollection<Stocktake> Stocktakes { get; set; } = [];
    public ICollection<Transfer> TransfersOut { get; set; } = [];
    public ICollection<Transfer> TransfersIn { get; set; } = [];
}