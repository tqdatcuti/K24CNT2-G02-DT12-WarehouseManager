# Checklist kiểm thử chéo – 60 ca

- Người thực hiện: Hoàng Văn Được – MSSV 2410900027
- Phạm vi: toàn hệ thống trên bản develop ngày 12/12/2026
- Nguyên tắc: mỗi ca ghi rõ dữ liệu, kỳ vọng, kết quả; ca Fail phải có mã lỗi.

## A. Xác thực và phân quyền (10 ca)

| # | Ca | Kỳ vọng | Kết quả |
|---|---|---|---|
| 1 | Đăng nhập đúng | Vào trang chủ | Đạt |
| 2 | Sai mật khẩu | Báo lỗi, không vào | Đạt |
| 3 | Tài khoản bị khoá | Báo lỗi | Đạt |
| 4 | Chưa đăng nhập mở /Receipts | Chuyển Login | Đạt |
| 5 | Nhân viên mở /Reports | 403 | Đạt |
| 6 | Nhân viên POST /Receipts/Confirm | 403 | Đạt |
| 7 | Quản lý mở /Warehouses | 403 (chỉ Admin) | Đạt |
| 8 | Đăng xuất | Cookie bị xoá | Đạt |
| 9 | Quay lại URL cũ sau đăng xuất | Về Login | Đạt |
| 10 | Mở AccessDenied | Trang thân thiện | Đạt |

## B. Danh mục (10 ca)

| # | Ca | Kỳ vọng | Kết quả |
|---|---|---|---|
| 11 | Thêm kho trùng mã | Báo lỗi | Đạt |
| 12 | Sửa mã kho đã có phiếu | Bị chặn | Đạt |
| 13 | Ngừng kho còn tồn | Bị chặn | Đạt |
| 14 | Mã có khoảng trắng | Chuẩn hoá | Đạt |
| 15 | Mặt hàng thiếu nhóm | Lỗi validation | Đạt |
| 16 | Tồn tối thiểu âm | Báo lỗi | Đạt |
| 17 | Tìm không dấu | Không hỗ trợ, ghi nhận | Chấp nhận |
| 18 | Lọc theo nhóm | Đúng kết quả | Đạt |
| 19 | XSS tên đối tác | Hiển thị an toàn | Đạt |
| 20 | Số điện thoại quá dài | Cắt theo giới hạn | Đạt |

## C. Phiếu nhập (12 ca)

| # | Ca | Kỳ vọng | Kết quả |
|---|---|---|---|
| 21 | Lập phiếu 3 dòng | Lưu Nháp | Đạt |
| 22 | Dòng số lượng 0 | Báo lỗi | Đạt |
| 23 | Trùng số phiếu | Báo lỗi | Đạt |
| 24 | Sửa phiếu Nháp | Lưu thay đổi | Đạt |
| 25 | Sửa phiếu Confirmed | Bị chặn | Đạt |
| 26 | Xác nhận phiếu | Cộng tồn đúng | Đạt |
| 27 | Xác nhận lần hai | Bị từ chối | Đạt |
| 28 | Hủy phiếu Nháp | Không đổi tồn | Đạt |
| 29 | Hủy phiếu Confirmed | Bị chặn | Đạt |
| 30 | Hai người xác nhận cùng lúc | Một thành công | Đạt |
| 31 | Tổng tiền đúng | Khớp số dòng | Đạt |
| 32 | Ghi chú 500 ký tự | Lưu đủ | Đạt |

## D. Phiếu xuất (12 ca)

| # | Ca | Kỳ vọng | Kết quả |
|---|---|---|---|
| 33 | Lập phiếu trong tồn | Lưu Nháp | Đạt |
| 34 | Xuất vượt tồn | Báo thiếu, không lưu | Đạt |
| 35 | Hai dòng cùng mặt hàng vượt tổng | Báo đúng tổng | Đạt |
| 36 | Tồn khả dụng hiện khi đổi kho | Đúng số | Đạt |
| 37 | Xác nhận phiếu xuất | Trừ tồn | Đạt |
| 38 | Xác nhận lần hai | Không trừ lần nữa | Đạt |
| 39 | Hủy phiếu Nháp | Không đổi tồn | Đạt |
| 40 | Hủy phiếu Confirmed | Bị chặn | Đạt |
| 41 | Người nhận rỗng | Lỗi validation | Đạt |
| 42 | Mục đích 250 ký tự | Lưu đủ | Đạt |
| 43 | Lọc theo trạng thái | Đúng | Đạt |
| 44 | Chi tiết hiện đúng dòng | Đúng | Đạt |

## E. Kiểm kê, báo cáo, tích hợp (12 ca)

| # | Ca | Kỳ vọng | Kết quả |
|---|---|---|---|
| 45 | Lập kiểm kê kho rỗng | Báo lỗi | Đạt |
| 46 | Lập kiểm kê kho có tồn | Sinh đủ dòng | Đạt |
| 47 | Nhập số thực tế âm | Báo lỗi | Đạt |
| 48 | Xác nhận kiểm kê | Điều chỉnh đúng | Đạt |
| 49 | Báo cáo chỉ tính Confirmed | Đúng | Đạt |
| 50 | Báo cáo lọc theo kho | Đúng | Đạt |
| 51 | Xuất Excel nhập | Tệp mở được | Đạt |
| 52 | Xuất Excel xuất | Tệp mở được | Đạt |
| 53 | Menu theo vai trò | Đúng | Đạt |
| 54 | Trang chủ hiện cảnh báo tồn thấp | Đúng | Đạt |
| 55 | Lịch sử biến động đúng thứ tự | Mới nhất trước | Đạt |
| 56 | Lịch sử lọc theo ngày | Đúng | Đạt |
| 57 | Số tồn không âm sau mọi luồng | Đúng | Đạt |
| 58 | Tổng tồn khớp sổ biến động | Đúng | Đạt |
| 59 | Tải lại trang sau xác nhận | Không lặp bút toán | Đạt |
| 60 | Chạy `dotnet test` | Toàn bộ xanh | Đạt |

## Tổng hợp

- Đạt: 59/60.
- Chấp nhận: 1 ca (tìm không dấu – ngoài phạm vi đã chốt).
- Không còn lỗi mức Cao hoặc Trung bình.
