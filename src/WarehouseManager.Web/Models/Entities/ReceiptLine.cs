// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class ReceiptLine
{
    [Key]
    [Display(Name = "Mã dòng phiếu nhập")]
    public int Id { get; set; }

    public int ReceiptId { get; set; }
    public Receipt? Receipt { get; set; }

    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }
    public Item? Item { get; set; }

    [Range(0.001, 999999999, ErrorMessage = "Số lượng phải lớn hơn 0")]
    [Display(Name = "Số lượng")]
    public decimal Quantity { get; set; }

    [Range(0, 999999999, ErrorMessage = "Đơn giá không được âm")]
    [Display(Name = "Đơn giá")]
    public decimal UnitPrice { get; set; }
}
