<!-- Người thực hiện: Tống Quang Đạt – MSSV 2410900022 | Tuần 8 | nhánh feature/tuan-ban-giao -->
# Kịch bản demo – 12 phút

## Chuẩn bị

1. Chạy `dotnet run --project src/WarehouseManager.Web`.
2. Mở hai cửa sổ trình duyệt: cửa sổ A đăng nhập `quanly`, cửa sổ B đăng nhập `nhanvien`.
3. Dữ liệu mẫu đã nạp bằng `scripts/02_du_lieu_mau.sql`.

## Phút 0–2: Giới thiệu

- Nêu bài toán: kho giấy tờ, sổ Excel rời rạc, khó biết tồn thực tế.
- Kiến trúc ba lớp, .NET 9, SQL Server.

## Phút 2–5: Nhập kho

1. Nhân viên lập phiếu nhập 3 dòng.
2. Quản lý mở phiếu, bấm “Xác nhận và cộng tồn”.
3. Mở Tồn kho: số lượng tăng đúng.
4. Bấm xác nhận lần hai: hệ thống từ chối, tồn không đổi.

## Phút 5–8: Xuất kho

1. Lập phiếu xuất vượt tồn: hệ thống báo thiếu và không cho lưu.
2. Sửa về số hợp lệ, quản lý xác nhận, tồn giảm.
3. Mở Lịch sử biến động: thấy hai bút toán nhập và xuất.

## Phút 8–10: Kiểm kê

1. Lập phiếu kiểm kê kho, sửa một dòng thực tế thấp hơn số hệ thống.
2. Xác nhận: chênh lệch được ghi thành bút toán điều chỉnh.

## Phút 10–12: Báo cáo và phân quyền

1. Mở Báo cáo, chọn tháng, xuất Excel.
2. Cửa sổ B (nhân viên) mở `/Reports`: bị chặn về trang từ chối.
3. Kết luận: đủ luồng lõi, có kiểm soát quyền và dấu vết biến động.
