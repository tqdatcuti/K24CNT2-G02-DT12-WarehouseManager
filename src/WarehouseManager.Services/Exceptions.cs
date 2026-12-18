// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-02/W4-03 – ReceiptService, StockLedger, chống xác nhận lặp (tuần 4, nhánh feature/tuan-nhap-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Services;

/// <summary>Lỗi vi phạm quy tắc nghiệp vụ, hiển thị nguyên văn cho người dùng.</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>Lỗi dữ liệu đầu vào không hợp lệ ở tầng dịch vụ.</summary>
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}
