# Đặc tả UC01 và UC02

Sinh viên: Nguyễn Văn Yên – MSSV 2410900091 – Nhóm 02, K24CNT2.

## UC01 – Đăng nhập và phân quyền

| Mục | Nội dung |
|---|---|
| Mã | UC01 |
| Tác nhân | Quản trị viên, Quản lý kho, Nhân viên kho |
| Mục tiêu | Xác thực người dùng và nạp đúng vai trò cho phiên làm việc |
| Tiền điều kiện | Tài khoản tồn tại, đang hoạt động |
| Hậu điều kiện | Cookie xác thực được tạo, người dùng vào trang chủ |

### Luồng chính

1. Người dùng mở `/Account/Login`.
2. Nhập tên đăng nhập và mật khẩu.
3. Hệ thống kiểm tra tài khoản, trạng thái và mật khẩu băm.
4. Hệ thống tạo cookie chứa Id, tên, họ tên và mã vai trò.
5. Chuyển về trang chủ; menu chỉ hiện mục đúng quyền.

### Luồng thay thế

- 3a. Sai tên hoặc mật khẩu: hiện lỗi, không tiết lộ tài khoản có tồn tại hay không.
- 3b. Tài khoản bị khoá: hiện thông báo liên hệ quản trị viên.
- 5a. Người dùng mở URL không đúng quyền: chuyển tới `/Account/AccessDenied`.

### Quy tắc

- BR-SEC-01: mọi controller nghiệp vụ phải có `[Authorize]`.
- BR-SEC-02: hành động quản lý dùng `[Authorize(Roles = "Admin,QuanLyKho")]`.
- BR-SEC-03: mật khẩu lưu bằng `PasswordHasher`, không lưu văn bản thường.

## UC02 – Quản lý danh mục kho

| Mục | Nội dung |
|---|---|
| Mã | UC02 |
| Tác nhân | Quản trị viên, Quản lý kho |
| Mục tiêu | Duy trì kho, nhóm hàng, đơn vị, mặt hàng, đối tác |
| Tiền điều kiện | Đã đăng nhập với vai trò quản lý |
| Hậu điều kiện | Danh mục được lưu, mã duy nhất, danh sách hiển thị bản mới |

### Luồng chính

1. Người dùng mở mục danh mục, gõ từ khoá hoặc chọn nhóm để lọc.
2. Bấm Thêm; nhập mã, tên và các thuộc tính.
3. Hệ thống chuẩn hoá mã (trim, chữ hoa) và kiểm tra trùng.
4. Lưu thành công, quay lại danh sách kèm thông báo.

### Luồng thay thế

- 3a. Mã trùng: báo lỗi tại trường mã, giữ nguyên dữ liệu đã nhập.
- 3b. Mã đã phát sinh chứng từ: không cho đổi mã.
- 4a. Kho còn tồn: không cho ngừng sử dụng.

### Quy tắc

- BR-01: mã kho, mã mặt hàng duy nhất và không đổi sau khi có chứng từ.
- BR-08: tồn tối thiểu không âm.

## Sơ đồ tuần tự

- `hinh/seq-xac-nhan-01.png`: xác nhận phiếu nhập.
- `hinh/seq-xac-nhan-02.png`: xác nhận phiếu xuất.
