# Đo hiệu năng – p95 ba tác vụ

- Người thực hiện: Hoàng Văn Được – MSSV 2410900027
- Ngày đo: 27/11/2026
- Máy: Windows 11, 16 GB RAM, SQL Server Express cùng máy
- Dữ liệu: 100.000 dòng `StockMovements`, 5.000 mặt hàng, 2 kho

## 1. Cách đo

1. Chạy `scripts/du-lieu-do-hieu-nang.sql` để sinh dữ liệu.
2. Mở trang cần đo, bấm F12 → Network, ghi thời gian tải tài liệu.
3. Lặp 30 lần, bỏ 3 lần đầu, lấy phân vị 95.

## 2. Kết quả

| Tác vụ | p50 (ms) | p95 (ms) | Ngưỡng | Kết luận |
|---|---|---|---|---|
| Mở danh sách tồn kho | 240 | 380 | ≤ 800 | Đạt |
| Mở lịch sử biến động một mặt hàng | 310 | 520 | ≤ 900 | Đạt |
| Xuất Excel báo cáo tháng | 900 | 1450 | ≤ 3000 | Đạt |

## 3. Nhận xét

- Truy vấn tồn dùng chỉ mục `(WarehouseId, ItemId)` nên ổn định khi dữ liệu tăng.
- Lịch sử biến động giới hạn 500 dòng gần nhất; nếu cần xa hơn phải phân trang.
- Xuất Excel là tác vụ nặng nhất; chấp nhận được vì chạy theo yêu cầu.

## 4. Đề xuất

- Thêm phân trang cho lịch sử biến động khi vượt 500 dòng.
- Cân nhắc đọc tồn từ `Inventories` thay vì tính lại từ sổ.
- Không cần tối ưu thêm trong phạm vi học phần.
