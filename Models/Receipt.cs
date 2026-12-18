// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace WarehouseManager.Models;

public class Receipt
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Code { get; set; } = string.Empty;

    public DateTime ReceiptDate { get; set; } = DateTime.Today;

    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public int? PartnerId { get; set; }
    public Partner? Partner { get; set; }

    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

    [StringLength(500)]
    public string? Note { get; set; }

    public int CreatedBy { get; set; }

    public int? ConfirmedBy { get; set; }

    public DateTime? ConfirmedAt { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public ICollection<ReceiptLine> Lines { get; set; } = [];
}