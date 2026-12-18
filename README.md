<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 | Tuần 8 | nhánh feature/tuan-ban-giao -->
# WarehouseManager – DT12

Hệ thống quản lý kho nhập – xuất – tồn. Đồ án 2, lớp K24CNT2, nhóm 02.

- Giảng viên hướng dẫn: ThS Trịnh Văn Chung
- Nhóm trưởng: Nguyễn Văn Yên
- Người thực hiện phần mã nguồn: Tống Quang Đạt – MSSV 2410900022

## 1. Yêu cầu

| Thành phần | Phiên bản |
|---|---|
| .NET SDK | 9.0.317 trở lên |
| SQL Server | Express, instance `SQLEXPRESS` |
| Visual Studio | 2022 (17.11+) hoặc VS Code + C# Dev Kit |

## 2. Cài đặt

```powershell
git clone https://github.com/tqdatcuti/K24CNT2-G02-DT12-WarehouseManager.git
cd K24CNT2-G02-DT12-WarehouseManager
copy src\WarehouseManager.Web\appsettings.Example.json src\WarehouseManager.Web\appsettings.Development.json
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/WarehouseManager.Web
dotnet run --project src/WarehouseManager.Web
```

Mở trình duyệt tại địa chỉ in ra trong console (mặc định `https://localhost:7180`).

> **Bản đầy đủ WarehouseManager-Full:** đã bổ sung các phần còn thiếu của bản ghép theo tuần — giao diện Nhóm hàng/Đơn vị tính/Đối tác (kèm Sửa), thư viện Bootstrap/jQuery, layout dùng chung cho mọi trang, migration chuẩn của EF Core (có tệp Designer + snapshot) và dữ liệu demo tự nạp lần đầu chạy (2 kho, 5 đơn vị, 3 nhóm hàng, 3 đối tác, 8 mặt hàng, phiếu nhập đầu kỳ `PN-DEMO-001` đã xác nhận kèm tồn và sổ biến động). Chạy `dotnet ef database update` như trên là đủ; thư mục `scripts/` chứa script SQL tạo CSDL thay thế nếu muốn tạo bằng SSMS/sqlcmd. Đã kiểm chứng: build 0 lỗi, 25/25 kiểm thử tự động đạt, đăng nhập và toàn bộ menu chính dùng được trên SQL Server.

## 3. Tài khoản mẫu

| Tên đăng nhập | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `Admin@123` | Quản trị viên |
| `quanly` | `QuanLy@123` | Quản lý kho |
| `nhanvien` | `NhanVien@123` | Nhân viên kho |

Đổi mật khẩu ngay sau khi chạy thử ngoài máy cá nhân.

## 4. Chức năng

- Danh mục: kho, nhóm hàng, đơn vị tính, mặt hàng, đối tác.
- Phiếu nhập: lập nhiều dòng, xác nhận cộng tồn, chống xác nhận lặp.
- Phiếu xuất: kiểm tra tồn toàn phiếu trước khi trừ.
- Kiểm kê: chụp số hệ thống, nhập số thực tế, điều chỉnh chênh lệch.
- Báo cáo nhập – xuất – tồn, xuất Excel.
- Phân quyền ba vai trò ở máy chủ bằng `[Authorize(Roles = …)]`.

## 5. Kiểm thử

```powershell
dotnet test
```

Bộ kiểm thử dùng SQLite trong bộ nhớ nên không cần SQL Server.

## 6. Cấu trúc thư mục

| Thư mục | Nội dung |
|---|---|
| `src/WarehouseManager.Web` | ASP.NET Core MVC |
| `src/WarehouseManager.Services` | Nghiệp vụ kho |
| `tests/WarehouseManager.Tests` | xUnit |
| `scripts` | Tạo CSDL, dữ liệu mẫu |
| `docs/ky-thuat` | Kiến trúc, API, kịch bản demo |

## 7. Giấy phép

Sản phẩm học tập, không dùng cho mục đích thương mại.
