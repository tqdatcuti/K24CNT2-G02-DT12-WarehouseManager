// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-03 – ghép toàn bộ màn hình vào menu, rà soát phân quyền từng chức năng (tuần 6, nhánh feature/tuan-tich-hop)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

namespace WarehouseManager.Web.ViewModels;

/// <summary>Một mục menu, kèm danh sách vai trò được thấy mục đó.</summary>
public class MenuVm
{
    public string Controller { get; set; } = string.Empty;
    public string Action { get; set; } = "Index";
    public string Text { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();

    public bool VisibleFor(string role) => Roles.Length == 0 || Roles.Contains(role);

    public static List<MenuVm> All() => new()
    {
        new() { Controller = "Receipts", Action = "Index", Text = "Phiếu nhập" },
        new() { Controller = "Issues", Action = "Index", Text = "Phiếu xuất" },
        new() { Controller = "Stock", Action = "Index", Text = "Tồn kho" },
        new() { Controller = "Stocktakes", Action = "Index", Text = "Kiểm kê", Roles = new[] { "Admin", "QuanLyKho" } },
        new() { Controller = "Reports", Action = "Index", Text = "Báo cáo", Roles = new[] { "Admin", "QuanLyKho" } },
        new() { Controller = "Items", Action = "Index", Text = "Mặt hàng", Roles = new[] { "Admin", "QuanLyKho" } },
        new() { Controller = "Partners", Action = "Index", Text = "Đối tác", Roles = new[] { "Admin", "QuanLyKho" } },
        new() { Controller = "Warehouses", Action = "Index", Text = "Kho", Roles = new[] { "Admin" } },
        new() { Controller = "Categories", Action = "Index", Text = "Nhóm hàng", Roles = new[] { "Admin" } },
        new() { Controller = "Units", Action = "Index", Text = "Đơn vị", Roles = new[] { "Admin" } },
    };
}
