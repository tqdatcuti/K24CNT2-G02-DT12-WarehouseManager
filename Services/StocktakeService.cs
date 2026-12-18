// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class StocktakeService(WarehouseDbContext db, StockLedger ledger)
{
    public Task<List<Stocktake>> GetAllAsync(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var q = db.Stocktakes.AsNoTracking()
            .Include(s => s.Warehouse!)
            .OrderByDescending(s => s.StocktakeDate)
            .AsQueryable();

        if (from.HasValue) q = q.Where(s => s.StocktakeDate >= from);
        if (to.HasValue) q = q.Where(s => s.StocktakeDate <= to);
        if (status.HasValue) q = q.Where(s => s.Status == status);
        if (warehouseId.HasValue) q = q.Where(s => s.WarehouseId == warehouseId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(s => s.Code.Contains(search));

        return q.ToListAsync();
    }

    public Task<Stocktake?> GetByIdAsync(int id) => db.Stocktakes
        .Include(s => s.Warehouse!)
        .Include(s => s.Lines!).ThenInclude(l => l.Item!).ThenInclude(i => i.Unit!)
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.Id == id);

    public async Task<string> GenerateCodeAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"KK{year}";
        var last = await db.Stocktakes
            .Where(s => s.Code.StartsWith(prefix))
            .OrderByDescending(s => s.Code)
            .Select(s => s.Code)
            .FirstOrDefaultAsync();

        int seq = 1;
        if (last != null && int.TryParse(last[prefix.Length..], out var n))
            seq = n + 1;

        return $"{prefix}{seq:D5}";
    }

    public async Task<Stocktake> CreateAsync(int warehouseId, int userId)
    {
        var items = await db.Items.Where(i => i.IsActive).Select(i => i.Id).ToListAsync();
        var inventories = await db.Inventories
            .Where(inv => inv.WarehouseId == warehouseId && items.Contains(inv.ItemId))
            .ToDictionaryAsync(inv => inv.ItemId, inv => inv.Quantity);

        var lines = items.Select(itemId => new StocktakeLine
        {
            ItemId = itemId,
            SystemQuantity = inventories.GetValueOrDefault(itemId, 0),
            ActualQuantity = inventories.GetValueOrDefault(itemId, 0)
        }).ToList();

        var code = await GenerateCodeAsync();
        var st = new Stocktake
        {
            Code = code,
            WarehouseId = warehouseId,
            StocktakeDate = DateTime.Today,
            Status = DocumentStatus.Draft,
            CreatedBy = userId,
            Lines = lines
        };

        db.Stocktakes.Add(st);
        await db.SaveChangesAsync();
        return st;
    }

    public async Task<bool> UpdateDraftAsync(Stocktake st)
    {
        var existing = await db.Stocktakes
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == st.Id);

        if (existing is null || existing.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ sửa được phiếu nháp.");

        var dup = await db.Stocktakes.AsNoTracking().AnyAsync(x => x.Code == st.Code && x.Id != st.Id);
        if (dup) throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        existing.Note = st.Note;
        existing.StocktakeDate = st.StocktakeDate;

        foreach (var line in st.Lines!)
        {
            var el = existing.Lines.FirstOrDefault(l => l.ItemId == line.ItemId);
            if (el != null)
            {
                el.ActualQuantity = line.ActualQuantity;
            }
        }

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> ConfirmAsync(int id, int userId)
    {
        var st = await db.Stocktakes
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (st is null || st.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ xác nhận phiếu nháp.");

        foreach (var line in st.Lines!)
        {
            var diff = line.Difference;
            if (diff != 0)
            {
                var inv = await ledger.GetOrCreateInventory(st.WarehouseId, line.ItemId);
                await ledger.AddMovement(inv, MovementType.Adjust, DocumentType.Stocktake, st.Id, line.Id, diff, userId, $"Kiểm kê điều chỉnh: {st.Code}");
            }
        }

        st.Status = DocumentStatus.Confirmed;
        st.ConfirmedBy = userId;
        st.ConfirmedAt = DateTime.UtcNow;

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var st = await db.Stocktakes.FindAsync(id);
        if (st is null || st.Status != DocumentStatus.Confirmed)
            throw new InvalidOperationException("Chỉ hủy phiếu đã xác nhận.");

        st.Status = DocumentStatus.Cancelled;
        return await db.SaveChangesAsync() > 0;
    }
}