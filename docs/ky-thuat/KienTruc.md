<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 | Tuần 8 | nhánh feature/tuan-ban-giao -->
# Kiến trúc hệ thống

## 1. Sơ đồ tầng

```
Người dùng (trình duyệt)
        │ HTTPS + cookie
        ▼
ASP.NET Core MVC  ── Areas/Identity (đăng nhập)
  Controller → ViewModel → View
        │
        ▼
WarehouseManager.Services
  ReceiptService · IssueService · StocktakeService
  ReportService · ExcelExporter · StockLedger
        │
        ▼
EF Core 9 → SQL Server Express (15 bảng)
```

## 2. Nguyên tắc

1. Mọi thay đổi tồn đi qua `StockLedger`; không controller nào sửa trực tiếp `Inventories`.
2. Xác nhận chứng từ chạy trong transaction, kiểm tra trạng thái và `RowVersion`.
3. Dịch vụ trả `(bool Ok, string? Error)` thay vì ném lỗi ra controller.
4. Phân quyền ở máy chủ, giao diện chỉ ẩn nút cho gọn.

## 3. Luồng xác nhận phiếu nhập

```
Controller.Confirm
  → ReceiptService.ConfirmAsync
      → kiểm tra Status, gán RowVersion gốc
      → BEGIN TRANSACTION
          → StockLedger.ApplyInAsync (cộng tồn + ghi StockMovements)
          → Status = Confirmed, ConfirmedBy, ConfirmedAt
          → SaveChanges
      → COMMIT
```

## 4. Bảng dữ liệu chính

| Nhóm | Bảng |
|---|---|
| Danh mục | Roles, Users, Warehouses, Categories, Units, Items, Partners |
| Chứng từ | Receipts, ReceiptLines, Issues, IssueLines, Stocktakes, StocktakeLines |
| Sổ kho | Inventories, StockMovements |

## 5. Quyết định kỹ thuật

- `RowVersion` trên bảng chứng từ và tồn để phát hiện ghi đè đồng thời.
- `StockMovements` là nguồn sự thật lịch sử; `Inventories` là ảnh chụp nhanh.
- Báo cáo chỉ tính chứng từ `Confirmed`, tránh số liệu nháp.
