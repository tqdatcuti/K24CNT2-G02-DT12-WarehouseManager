// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using System.ComponentModel.DataAnnotations;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Web.Models.Entities;

public class Inventory
{
    [Key]
    [Display(Name = "Mã dòng tồn")]
    public int Id { get; set; }

    [Display(Name = "Kho")]
    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    [Display(Name = "Mặt hàng")]
    public int ItemId { get; set; }
    public Item? Item { get; set; }

    // Số tồn hiện tại; luôn được cập nhật qua StockLedger, không sửa trực tiếp từ view.
    [Range(0, 999999999, ErrorMessage = "Số tồn không được âm")]
    [Display(Name = "Số tồn")]
    public decimal Quantity { get; set; }

    public byte[] RowVersion { get; set; } = [];
}
