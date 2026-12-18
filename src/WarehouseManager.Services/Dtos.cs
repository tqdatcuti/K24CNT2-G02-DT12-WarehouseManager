// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-02/W4-03 – ReceiptService, StockLedger, chống xác nhận lặp (tuần 4, nhánh feature/tuan-nhap-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Services;

/// <summary>Các DTO dùng chung giữa dịch vụ và giao diện.</summary>
public record StockLineDto(int ItemId, string ItemCode, string ItemName, string UnitName,
    decimal Quantity, decimal MinStock)
{
    public bool IsLow => Quantity <= MinStock;
}

public record MovementDto(DateTime OccurredAt, string DocumentCode, string MovementType,
    decimal Quantity, decimal BalanceAfter, string UserName);

public record ReceiptSummaryDto(int Count, decimal TotalQuantity, decimal TotalAmount);

public record IssueSummaryDto(int Count, decimal TotalQuantity);

public record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalItems)
{
    public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
}
