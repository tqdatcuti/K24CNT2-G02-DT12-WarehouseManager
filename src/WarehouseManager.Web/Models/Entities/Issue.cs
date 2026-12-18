// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Issue
{
    [Key]
    [Display(Name = "Mã phiếu xuất")]
    public int Id { get; set; }

    [Required(ErrorMessage = "Số phiếu không được để trống")]
    [StringLength(30, ErrorMessage = "Số phiếu không vượt quá 30 ký tự")]
    [Display(Name = "Số phiếu")]
    public string Code { get; set; } = string.Empty;

    [Display(Name = "Ngày xuất")]
    public DateTime IssueDate { get; set; } = DateTime.Today;

    [Display(Name = "Kho")]
    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    [Required(ErrorMessage = "Người nhận không được để trống")]
    [StringLength(150, ErrorMessage = "Người nhận không vượt quá 150 ký tự")]
    [Display(Name = "Người nhận")]
    public string Recipient { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Mục đích không vượt quá 250 ký tự")]
    [Display(Name = "Mục đích")]
    public string? Purpose { get; set; }

    [Display(Name = "Trạng thái")]
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

    [StringLength(500, ErrorMessage = "Ghi chú không vượt quá 500 ký tự")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }

    [Display(Name = "Người lập")]
    public int CreatedBy { get; set; }

    [Display(Name = "Người xác nhận")]
    public int? ConfirmedBy { get; set; }

    [Display(Name = "Xác nhận lúc")]
    public DateTime? ConfirmedAt { get; set; }

    public byte[] RowVersion { get; set; } = [];

    public ICollection<IssueLine> Lines { get; set; } = [];
}
