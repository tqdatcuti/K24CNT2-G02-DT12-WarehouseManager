# Mô tả ERD – 15 bảng

Sinh viên: Nguyễn Văn Yên – MSSV 2410900091 – Nhóm 02, K24CNT2.

## Nhóm danh mục

| Bảng | Khoá chính | Khoá ngoại | Ghi chú |
|---|---|---|---|
| Roles | Id | – | 3 vai trò cố định |
| Users | Id | RoleId → Roles | UserName duy nhất |
| Warehouses | Id | – | Code duy nhất |
| Categories | Id | – | Code duy nhất |
| Units | Id | – | Code duy nhất |
| Items | Id | CategoryId, UnitId | MinStock dùng cảnh báo |
| Partners | Id | – | Kind: Nhà cung cấp / nơi nhận |

## Nhóm chứng từ

| Bảng | Khoá chính | Khoá ngoại | Ghi chú |
|---|---|---|---|
| Receipts | Id | WarehouseId, PartnerId | Status + RowVersion |
| ReceiptLines | Id | ReceiptId, ItemId | Quantity, UnitPrice |
| Issues | Id | WarehouseId | Recipient bắt buộc |
| IssueLines | Id | IssueId, ItemId | Quantity |
| Stocktakes | Id | WarehouseId | Status + RowVersion |
| StocktakeLines | Id | StocktakeId, ItemId | SystemQty, ActualQty |

## Nhóm sổ kho

| Bảng | Khoá chính | Khoá ngoại | Ghi chú |
|---|---|---|---|
| Inventories | Id | WarehouseId, ItemId | Duy nhất theo cặp kho – mặt hàng |
| StockMovements | Id | UserId | Sổ biến động, có BalanceAfter |

## Quan hệ

- `Warehouses 1 ── n Inventories` và `Items 1 ── n Inventories`: mỗi cặp (kho, mặt hàng) chỉ một dòng.
- `Receipts 1 ── n ReceiptLines`, `Issues 1 ── n IssueLines`, `Stocktakes 1 ── n StocktakeLines`.
- `Users 1 ── n StockMovements`: mỗi bút toán gắn người thực hiện.
- Không đặt khoá ngoại từ StockMovements tới chứng từ vì một bảng sổ phục vụ ba loại chứng từ; dùng cặp `DocumentType` + `DocumentId`.
