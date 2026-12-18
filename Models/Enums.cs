// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Models;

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
    Transfer = 4,
}

public enum PartnerKind
{
    Supplier = 1,
    Customer = 2,
    Both = 3,
}