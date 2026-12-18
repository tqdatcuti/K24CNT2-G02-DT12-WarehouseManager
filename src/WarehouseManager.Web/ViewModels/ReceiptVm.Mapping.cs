// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-01 – ba màn hình phiếu nhập, form động nhiều dòng, bộ lọc danh sách (tuần 4, nhánh feature/tuan-nhap)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Web.ViewModels;

public partial class ReceiptVm
{
    public static ReceiptVm FromEntity(Receipt r) => new()
    {
        Id = r.Id,
        Code = r.Code,
        ReceiptDate = r.ReceiptDate,
        WarehouseId = r.WarehouseId,
        PartnerId = r.PartnerId,
        Note = r.Note,
        Lines = r.Lines.Select(l => new ReceiptLineVm
        {
            ItemId = l.ItemId,
            Quantity = l.Quantity,
            UnitPrice = l.UnitPrice,
        }).ToList(),
    };
}
