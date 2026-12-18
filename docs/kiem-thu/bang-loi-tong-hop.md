# Bảng tổng hợp lỗi – kiểm thử chéo

| Mã | Mô tả | Mức | Ca | Trạng thái |
|---|---|---|---|---|
| BUG-01 | Xác nhận đồng thời sinh hai bút toán | Cao | 30 | Đã đóng (RowVersion) |
| BUG-02 | Xuất hai dòng cùng mặt hàng kiểm tra rời rạc | Cao | 35 | Đã đóng (gộp theo mặt hàng) |
| BUG-03 | Tồn khả dụng không cập nhật khi đổi kho | Trung bình | 36 | Đã đóng |
| BUG-04 | Báo cáo tính cả phiếu Nháp | Cao | 49 | Đã đóng |
| BUG-05 | Excel xuất thiếu dòng tổng | Trung bình | 51 | Đã đóng |
| BUG-06 | Menu hiện mục Báo cáo cho nhân viên | Trung bình | 53 | Đã đóng |
| BUG-07 | Lịch sử sắp xếp sai khi cùng giây | Thấp | 55 | Đã đóng |
| BUG-08 | Nút Lưu bấm hai lần tạo hai yêu cầu | Trung bình | 59 | Đã đóng (khoá nút) |
| BUG-09 | Tìm không dấu | Thấp | 17 | Chấp nhận, ngoài phạm vi |
| BUG-10 | Số điện thoại 40 ký tự bị cắt | Thấp | 20 | Đã đóng (ghi chú UI) |

## Thống kê

- Tổng: 10 lỗi. Cao: 3, Trung bình: 4, Thấp: 3.
- Đã đóng: 9. Chấp nhận: 1.
- Mọi lỗi mức Cao đều có ca tái hiện và được chạy lại sau khi sửa.

## Kết luận

Bản develop ngày 15/12/2026 đủ điều kiện bàn giao và bảo vệ.
