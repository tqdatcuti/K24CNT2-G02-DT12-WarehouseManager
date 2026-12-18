<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 | Tuần 8 | nhánh feature/tuan-ban-giao -->
# README API – WarehouseManager DT12

Mọi endpoint đều yêu cầu đăng nhập bằng cookie `WarehouseManager.Auth`; trả về JSON.

## 1. Tồn khả dụng

`GET /api/stock/available?warehouseId={id}&itemId={id}`

```json
{ "warehouseId": 1, "itemId": 3, "available": 42.5 }
```

Lỗi `400` khi thiếu tham số. Dùng cho ô “Tồn khả dụng” trong form phiếu xuất.

## 2. Tồn theo kho

`GET /api/stock/by-warehouse/{warehouseId}`

```json
[
  { "itemId": 1, "itemCode": "VPP-001", "itemName": "Giấy A4",
    "unitName": "Cái", "quantity": 120, "minStock": 20, "isLow": false }
]
```

## 3. Quy ước lỗi

| Mã | Ý nghĩa |
|---|---|
| 400 | Dữ liệu đầu vào sai |
| 401 | Chưa đăng nhập |
| 403 | Sai vai trò |
| 404 | Không tìm thấy |
| 409 | Xung đột trạng thái hoặc tồn không đủ |

## 4. Ghi chú tích hợp

- Không có API ghi phiếu ở phiên bản này; mọi thao tác ghi đi qua giao diện MVC để giữ nguyên kiểm tra chống giả mạo yêu cầu.
- Nếu mở rộng, thêm `[ValidateAntiForgeryToken]` hoặc cơ chế token riêng cho API.
