# Checklist kiểm thử danh mục – 18 ca

- Người thực hiện: Hoàng Văn Được – MSSV 2410900027
- Môi trường: bản develop, SQL Server Express, tài khoản `quanly`
- Ngày: 17/11/2026

| # | Ca kiểm thử | Dữ liệu | Kỳ vọng | Kết quả |
|---|---|---|---|---|
| 1 | Thêm kho hợp lệ | KHO03 / Kho thử | Lưu, hiện trong danh sách | Đạt |
| 2 | Thêm kho trùng mã | KHO01 | Báo lỗi tại trường mã | Đạt |
| 3 | Mã kho có khoảng trắng | "  kho04  " | Trim + chữ hoa thành KHO04 | Đạt |
| 4 | Sửa tên kho | Kho trung tâm → Kho A | Lưu, danh sách đổi | Đạt |
| 5 | Đổi mã kho đã có phiếu | KHO01 → KHO09 | Bị chặn, báo lỗi | Đạt |
| 6 | Ngừng kho còn tồn | KHO01 | Bị chặn | Đạt |
| 7 | Ngừng kho rỗng | KHO02 | Thành công | Đạt |
| 8 | Thêm nhóm hàng trùng | VPP | Báo lỗi | Đạt |
| 9 | Thêm đơn vị trùng | CAI | Báo lỗi | Đạt |
| 10 | Thêm mặt hàng thiếu nhóm | – | Lỗi validation | Đạt |
| 11 | Tồn tối thiểu âm | -5 | Báo lỗi | Đạt |
| 12 | Sửa mã mặt hàng đã có phiếu | VPP-001 | Bị chặn | Đạt |
| 13 | Tìm mặt hàng theo mã | VPP | Đúng 2 dòng | Đạt |
| 14 | Lọc mặt hàng theo nhóm | TB | Chỉ mặt hàng nhóm TB | Đạt |
| 15 | Thêm đối tác thiếu tên | – | Lỗi validation | Đạt |
| 16 | Nhân viên kho mở trang Thêm kho | – | Ẩn nút + chặn URL | Đạt |
| 17 | Nhân viên kho POST trực tiếp | – | 403 | Đạt |
| 18 | XSS trong tên kho | `<script>` | Hiển thị dạng chữ | Đạt |

## Tổng hợp

- Đạt: 18/18.
- Lỗi phát hiện trong lần chạy đầu: 3 (xem `bang-loi.md`), đã đóng trước khi báo cáo.
