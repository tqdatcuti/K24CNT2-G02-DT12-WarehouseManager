// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class StocktakeLine
{
    [Key]
    [Display(Name = "Mã dòng kiểm kê")]
    public int Id { get; set; }

    public int StocktakeId { get; set; }
    public Stocktake? Stocktake { get; set; }

    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Display(Name = "Số hệ thống")]
    public decimal SystemQty { get; set; }

    [Range(0, 999999999, ErrorMessage = "Số thực tế không được âm")]
    [Display(Name = "Số thực tế")]
    public decimal ActualQty { get; set; }

    // Chênh lệch chỉ để hiển thị, không lưu xuống cơ sở dữ liệu.
    public decimal DiffQty => ActualQty - SystemQty;

    [StringLength(250, ErrorMessage = "Lý do không vượt quá 250 ký tự")]
    [Display(Name = "Lý do chênh lệch")]
    public string? Reason { get; set; }
}
