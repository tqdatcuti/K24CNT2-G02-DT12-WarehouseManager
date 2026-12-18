<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 -->
# WarehouseManager – DT12

Hệ thống quản lý kho Nhập - Xuất - Tồn, Điều chuyển, Kiểm kê. Đề tài DT12, lớp K24CNT2, nhóm 02.

- Giảng viên hướng dẫn: ThS Trịnh Văn Chung
- Nhóm trưởng: Nguyễn Văn Yên
- Người thực hiện phần mã nguồn: Tống Quang Đạt – MSSV 2410900022

## Công nghệ
- .NET 9 (ASP.NET Core MVC)
- Entity Framework Core 9 + SQL Server
- Bootstrap 5 (local) + Bootstrap Icons
- jQuery + jQuery Validation (local)
- ClosedXML (Xuất Excel)

## Cấu trúc thư mục
```
WarehouseManager-Full/
├── Areas/Identity/Pages/     # Identity UI (Login, Register, etc.)
├── Controllers/              # MVC Controllers
├── Data/                     # DbContext, SeedData
├── Migrations/               # EF Core Migrations
├── Models/                   # Entity Models, Enums
├── Services/                 # Business Logic Services
├── Views/                    # Razor Views
├── wwwroot/
│   ├── css/                  # site.css, bootstrap-icons.css
│   ├── js/                   # site.js
│   ├── lib/                  # bootstrap, jquery, validation (local)
│   └── uploads/              # Uploaded files
├── Program.cs                # App entry point
├── WarehouseManager.csproj   # Project file
└── appsettings.json          # Configuration
```

## Tính năng chính
- **Quản lý danh mục**: Kho, Nhóm hàng, Mặt hàng, Đơn vị tính, Đối tác
- **Phiếu nhập kho**: Tạo, sửa, xác nhận, hủy, xuất Excel
- **Phiếu xuất kho**: Tạo, sửa, xác nhận, hủy, xuất Excel
- **Điều chuyển kho**: Tạo, sửa, xác nhận, hủy, xuất Excel
- **Kiểm kê tồn kho**: Tạo phiếu, nhập số liệu thực tế, xác nhận, xuất Excel
- **Tồn kho**: Xem tồn kho theo kho/nhóm, nhật ký biến động, sổ kho
- **Báo cáo**: Nhập - Xuất - Tồn, Phiếu nhập/xuất/điều chuyển/kiểm kê, Top mặt hàng, Cảnh báo tồn thấp
- **Phân quyền**: Admin, Quản lý kho, Nhân viên kho

## Cài đặt

### Yêu cầu
- .NET 9 SDK
- SQL Server Express (`.\SQLEXPRESS`) với Windows Authentication

### Chạy ứng dụng
```powershell
git clone https://github.com/tqdatcuti/K24CNT2-G02-DT12-WarehouseManager.git
cd K24CNT2-G02-DT12-WarehouseManager
dotnet restore
dotnet ef database update
dotnet run --launch-profile https
```

- `appsettings.json` đã cấu hình sẵn kết nối `.\SQLEXPRESS` (Windows Authentication, database `WarehouseManagerDB`) — không cần copy file cấu hình.
- Dùng profile `http` nếu máy không có chứng chỉ dev: `dotnet run --launch-profile http` (mặc định http://localhost:5000, https://localhost:7000).
- Ứng dụng tự tạo database + seed dữ liệu mẫu ở lần chạy đầu (migration đã có sẵn trong thư mục `Migrations/`).

### Tài khoản mặc định (sau khi seed)
| Role | Email | Mật khẩu |
|------|-------|----------|
| Admin | admin@warehouse.local | Admin@123 |
| Quản lý kho | manager@warehouse.local | Manager@123 |
| Nhân viên kho | staff@warehouse.local | Staff@123 |

## Kiến trúc
- Primary constructors cho Controllers/Services
- DataAnnotations cho validation
- ValidateAntiForgeryToken cho POST actions
- Concurrency check với RowVersion
- Service layer tách biệt business logic
- Repository pattern nhẹ qua DbContext trực tiếp

## License
Đồ án môn Lập trình với công nghệ .NET (11CN66) - Nhóm 02 - K24CNT2