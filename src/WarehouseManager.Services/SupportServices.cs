// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W7-01/W7-02 – 46 ca kiểm thử, rà soát bảo mật, đóng lỗi mức Cao (tuần 7, nhánh feature/tuan-kiem-thu)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;

namespace WarehouseManager.Services;

public class SupportServices(AppDbContext context)
{

    public async Task<Dictionary<string, int>> DashboardAsync() => new()
    {
        ["receipts"] = await context.Receipts.CountAsync(),
        ["issues"] = await context.Issues.CountAsync(),
        ["items"] = await context.Items.CountAsync(i => i.IsActive),
        ["stocktakes"] = await context.Stocktakes.CountAsync(),
        ["lowStock"] = await context.Inventories.CountAsync(i => i.Quantity <= i.Item!.MinStock),
    };

    public async Task<List<(string Code, string Name, decimal Quantity, decimal MinStock)>>
        LowStockAsync(int take = 10)
    {
        var rows = await context.Inventories.AsNoTracking()
            .Include(i => i.Item).Include(i => i.Warehouse)
            .Where(i => i.Quantity <= i.Item!.MinStock)
            .OrderBy(i => i.Quantity).Take(take)
            .Select(i => new { i.Item!.Code, i.Item.Name, i.Quantity, i.Item.MinStock })
            .ToListAsync();
        return rows.Select(r => (r.Code, r.Name, r.Quantity, r.MinStock)).ToList();
    }

    /// <summary>Health check nhẹ cho bước triển khai thử ở tuần 7.</summary>
    public async Task<bool> CanConnectAsync()
    {
        try
        {
            return await context.Database.CanConnectAsync();
        }
        catch
        {
            return false;
        }
    }
}
