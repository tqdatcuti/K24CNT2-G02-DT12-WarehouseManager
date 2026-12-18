// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-02/W5-03 – IssueService kiểm tra tồn toàn phiếu, màn hình tồn – lịch sử (tuần 5, nhánh feature/tuan-xuat-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;

namespace WarehouseManager.Services;

/// <summary>Đọc tồn và lịch sử biến động, không ghi.</summary>
public class StockQueryService(AppDbContext context)
{

    public async Task<decimal> AvailableAsync(int warehouseId, int itemId) =>
        await context.Inventories
            .Where(i => i.WarehouseId == warehouseId && i.ItemId == itemId)
            .Select(i => (decimal?)i.Quantity).FirstOrDefaultAsync() ?? 0m;

    public async Task<List<StockLineDto>> ByWarehouseAsync(int? warehouseId, string? q = null)
    {
        // Bản đầy đủ: sắp xếp và lọc TRƯỚC khi chiếu sang DTO.
        // Bản ghép tuần sắp xếp sau khi chiếu (OrderBy(x => x.ItemCode)) nên EF Core
        // không dịch được sang SQL và trang tồn kho báo lỗi 500.
        var keyword = string.IsNullOrWhiteSpace(q) ? null : q.Trim();
        var query = from inv in context.Inventories.AsNoTracking()
                    join item in context.Items on inv.ItemId equals item.Id
                    join unit in context.Units on item.UnitId equals unit.Id
                    join wh in context.Warehouses on inv.WarehouseId equals wh.Id
                    where (warehouseId == null || inv.WarehouseId == warehouseId)
                          && (keyword == null || item.Code.Contains(keyword) || item.Name.Contains(keyword))
                    orderby item.Code
                    select new StockLineDto(item.Id, item.Code, item.Name, unit.Name,
                        inv.Quantity, item.MinStock);
        return await query.ToListAsync();
    }

    public async Task<List<MovementDto>> HistoryAsync(int warehouseId, int itemId,
        DateTime? from, DateTime? to)
    {
        var query = from mv in context.StockMovements.AsNoTracking()
                    join u in context.Users on mv.UserId equals u.Id
                    where mv.WarehouseId == warehouseId && mv.ItemId == itemId
                    select new { mv, u.FullName };
        if (from is not null)
        {
            query = query.Where(x => x.mv.OccurredAt >= from);
        }
        if (to is not null)
        {
            var end = to.Value.Date.AddDays(1);
            query = query.Where(x => x.mv.OccurredAt < end);
        }
        var rows = await query.OrderByDescending(x => x.mv.OccurredAt).Take(500).ToListAsync();
        return rows.Select(x => new MovementDto(x.mv.OccurredAt, x.mv.DocumentCode,
            x.mv.MovementType.ToString(), x.mv.Quantity, x.mv.BalanceAfter, x.FullName)).ToList();
    }
}
