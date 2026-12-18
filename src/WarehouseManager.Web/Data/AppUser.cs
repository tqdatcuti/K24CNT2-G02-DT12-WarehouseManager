// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-01 – xác thực cookie, ba vai trò, chặn truy cập trái quyền ở máy chủ (tuần 3, nhánh feature/tuan-xac-thuc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Web.Data;

/// <summary>Ảnh chụp người đang đăng nhập, dùng cho layout và các view.</summary>
public class AppUser
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string RoleCode { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    public bool IsAdmin => RoleCode == "Admin";
    public bool IsManager => RoleCode == "QuanLyKho";
    public bool IsStaff => RoleCode == "NhanVienKho";
}
