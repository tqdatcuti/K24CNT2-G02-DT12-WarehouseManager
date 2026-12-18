// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W2-01/W2-02 – 15 entity, DbContext, Fluent API, migration InitialCreate (tuần 2, nhánh feature/tuan-csdl)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Web.Models.Enums;

/// <summary>Bốn trạng thái cố định của mọi chứng từ kho.</summary>
public enum DocumentStatus
{
    Draft = 0,
    Pending = 1,
    Confirmed = 2,
    Cancelled = 3,
}

public enum MovementType
{
    In = 1,
    Out = 2,
    Adjust = 3,
}

public enum DocumentType
{
    Receipt = 1,
    Issue = 2,
    Stocktake = 3,
}
