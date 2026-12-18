# Ghi chú khảo sát quy trình kho

- Người khảo sát: Hoàng Văn Được – MSSV 2410900027
- Thời gian: 29/10/2026 – 02/11/2026
- Địa điểm: kho trung tâm và kho văn phòng của đơn vị
- Người được phỏng vấn: 1 thủ kho, 1 kế toán vật tư, 1 quản lý kho

## 1. Hiện trạng

1. Hàng về: thủ kho đếm tay, ghi phiếu giấy, ký nhận với nhà cung cấp.
2. Cuối ngày: kế toán nhập số liệu vào 3 tệp Excel riêng (nhập, xuất, tồn).
3. Khi cần biết tồn: mở tệp tồn, đối chiếu thủ công với phiếu giấy.
4. Kiểm kê: mỗi quý một lần, chênh lệch ghi vào biên bản giấy.

## 2. Khó khăn ghi nhận

| # | Khó khăn | Mức độ | Ảnh hưởng |
|---|---|---|---|
| 1 | Không biết tồn tức thời | Cao | Xuất vượt tồn, phải trả hàng |
| 2 | Hai người sửa cùng tệp | Cao | Mất dữ liệu, khó truy vết |
| 3 | Phiếu giấy thất lạc | Trung bình | Không đối chiếu được |
| 4 | Không có phân quyền | Cao | Ai cũng sửa được số liệu |
| 5 | Báo cáo tháng làm tay | Trung bình | Mất 1–2 ngày công |

## 3. Mong muốn

- Một hệ thống duy nhất, đăng nhập phân quyền rõ ràng.
- Lập phiếu nhập/xuất nhiều dòng, in được.
- Xem tồn theo kho và lịch sử biến động của từng mặt hàng.
- Cảnh báo khi tồn dưới mức tối thiểu.
- Báo cáo nhập – xuất – tồn xuất được Excel.

## 4. Quy trình đề xuất

```
Nhà cung cấp → Nhân viên kho lập phiếu nhập (Nháp)
            → Quản lý kho xác nhận → cộng tồn + ghi sổ
Bộ phận nhận → Nhân viên kho lập phiếu xuất (Nháp)
            → hệ thống kiểm tra tồn toàn phiếu
            → Quản lý kho xác nhận → trừ tồn + ghi sổ
Cuối kỳ → Kiểm kê → điều chỉnh chênh lệch → báo cáo
```

## 5. Biểu mẫu thu thập

- `bieu-mau/phieu-nhap-kho.pdf` – phiếu nhập giấy hiện tại, dùng làm cơ sở thiết kế form.
- `bieu-mau/phieu-xuat-kho.pdf` – phiếu xuất giấy hiện tại.

## 6. Kết luận

Ba yêu cầu bức thiết nhất: tồn tức thời, chống sửa trùng, phân quyền.
Đây cũng là ba nhóm kiểm thử ưu tiên trong kế hoạch tuần 3 và tuần 7.
