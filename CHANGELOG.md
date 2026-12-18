<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 | Tuần 8 | nhánh feature/tuan-ban-giao -->
# CHANGELOG – WarehouseManager DT12

## [1.0.0] – 22/12/2026

### Thêm
- Khởi tạo solution .NET 9, EF Core 9.0.9, SQL Server Express.
- 15 thực thể, Fluent API, migration `InitialCreate`.
- Đăng nhập cookie, ba vai trò `Admin`, `QuanLyKho`, `NhanVienKho`.
- CRUD kho, nhóm hàng, đơn vị, mặt hàng, đối tác.
- Phiếu nhập nhiều dòng, xác nhận cộng tồn, chống xác nhận lặp.
- Phiếu xuất kiểm tra tồn toàn phiếu, API tồn khả dụng.
- Kiểm kê và điều chỉnh chênh lệch.
- Báo cáo nhập – xuất – tồn, xuất Excel.
- 46 ca kiểm thử tự động, trong đó 12 ca quy tắc nghiệp vụ.

### Sửa
- Chặn sửa mã kho/mặt hàng đã phát sinh chứng từ.
- Báo cáo chỉ tính chứng từ đã xác nhận.
- Bổ sung `RowVersion` cho bảng tồn để tránh ghi đè.

### Biết còn hạn chế
- Chưa có import Excel từ nhà cung cấp.
- Chưa gửi thông báo khi tồn dưới mức tối thiểu.

## [0.9.0] – 15/12/2026
- Bản ứng viên: hoàn tất luồng lõi và kiểm thử chéo.
