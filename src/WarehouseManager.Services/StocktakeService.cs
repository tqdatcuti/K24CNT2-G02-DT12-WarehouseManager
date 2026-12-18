// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-01/W6-02/W6-04 – kiểm kê, ba báo cáo nhập – xuất – tồn, xuất Excel (tuần 6, nhánh feature/tuan-kiem-ke-bao-cao)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Services;

/// <summary>Kiểm kê: chốt số thực tế và tạo bút toán điều chỉnh chênh lệch.</summary>
public class StocktakeService(AppDbContext context, StockLedger stockLedger)
{

    public async Task<List<Stocktake>> SearchAsync(int? warehouseId, int? status)
    {
        var query = context.Stocktakes.AsNoTracking().Include(s => s.Warehouse)
            .Include(s => s.Lines).AsQueryable();
        if (warehouseId is > 0)
        {
            query = query.Where(s => s.WarehouseId == warehouseId);
        }
        if (status is >= 0)
        {
            var st = (DocumentStatus)status.Value;
            query = query.Where(s => s.Status == st);
        }
        return await query.OrderByDescending(s => s.StocktakeDate)
            .ThenByDescending(s => s.Id).ToListAsync();
    }

    public Task<Stocktake?> GetAsync(int id) =>
        context.Stocktakes.AsNoTracking().Include(s => s.Warehouse)
            .Include(s => s.Lines).ThenInclude(l => l.Item)
            .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<string> NextCodeAsync()
    {
        var prefix = "KK" + DateTime.Today.ToString("yyMMdd");
        var last = await context.Stocktakes.Where(s => s.Code.StartsWith(prefix))
            .OrderByDescending(s => s.Code).Select(s => s.Code).FirstOrDefaultAsync();
        var n = 1;
        if (last is not null && int.TryParse(last[prefix.Length..], out var k))
        {
            n = k + 1;
        }
        return prefix + n.ToString("000");
    }

    /// <summary>Lập phiếu kiểm kê: chụp số hệ thống tại thời điểm lập.</summary>
    public async Task<(bool Ok, string? Error, int Id)> CreateAsync(int warehouseId,
        string? note, int userId)
    {
        var code = await NextCodeAsync();
        var stock = await context.Inventories.AsNoTracking()
            .Where(i => i.WarehouseId == warehouseId)
            .Select(i => new { i.ItemId, i.Quantity }).ToListAsync();
        if (stock.Count == 0)
        {
            return (false, "Kho này chưa có dòng tồn nào để kiểm kê.", 0);
        }

        var doc = new Stocktake
        {
            Code = code,
            StocktakeDate = DateTime.Today,
            WarehouseId = warehouseId,
            Note = note,
            Status = DocumentStatus.Draft,
            CreatedBy = userId,
            Lines = stock.Select(s => new StocktakeLine
            {
                ItemId = s.ItemId,
                SystemQty = s.Quantity,
                ActualQty = s.Quantity,
            }).ToList(),
        };
        context.Stocktakes.Add(doc);
        await context.SaveChangesAsync();
        return (true, null, doc.Id);
    }

    public async Task<(bool Ok, string? Error)> SaveActualAsync(int id,
        IReadOnlyDictionary<int, decimal> actual, string? reason)
    {
        var doc = await context.Stocktakes.Include(s => s.Lines).FirstOrDefaultAsync(s => s.Id == id);
        if (doc is null)
        {
            return (false, "Phiếu kiểm kê không tồn tại.");
        }
        if (doc.Status != DocumentStatus.Draft)
        {
            return (false, "Chỉ sửa được phiếu kiểm kê ở trạng thái Nháp.");
        }
        foreach (var line in doc.Lines)
        {
            if (actual.TryGetValue(line.ItemId, out var qty))
            {
                if (qty < 0)
                {
                    return (false, "Số thực tế không được âm.");
                }
                line.ActualQty = qty;
            }
            line.Reason = reason;
        }
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ConfirmAsync(int id, int userId)
    {
        var doc = await context.Stocktakes.Include(s => s.Lines).FirstOrDefaultAsync(s => s.Id == id);
        if (doc is null)
        {
            return (false, "Phiếu kiểm kê không tồn tại.");
        }
        if (doc.Status == DocumentStatus.Confirmed)
        {
            return (false, "Phiếu này đã được xác nhận trước đó.");
        }
        if (doc.Status == DocumentStatus.Cancelled)
        {
            return (false, "Phiếu đã hủy, không thể xác nhận.");
        }

        await using var tx = await context.Database.BeginTransactionAsync();
        foreach (var line in doc.Lines)
        {
            await stockLedger.ApplyAdjustAsync(doc.WarehouseId, line.ItemId, line.ActualQty,
                doc.Id, doc.Code, userId);
        }
        doc.Status = DocumentStatus.Confirmed;
        doc.ConfirmedBy = userId;
        doc.ConfirmedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        await tx.CommitAsync();
        return (true, null);
    }
}
