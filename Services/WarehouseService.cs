// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class WarehouseService(WarehouseDbContext db)
{
    public Task<List<Warehouse>> GetAllAsync() => db.Warehouses.AsNoTracking().OrderBy(w => w.Code).ToListAsync();

    public Task<Warehouse?> GetByIdAsync(int id) => db.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id);

    public Task<Warehouse?> GetDefaultAsync() => db.Warehouses.AsNoTracking().FirstOrDefaultAsync(w => w.IsDefault && w.IsActive);

    public async Task<Warehouse> CreateAsync(Warehouse w, int userId)
    {
        if (await db.Warehouses.AnyAsync(x => x.Code == w.Code))
            throw new InvalidOperationException("Mã kho đã tồn tại.");

        if (w.IsDefault)
        {
            var others = await db.Warehouses.Where(x => x.IsDefault).ToListAsync();
            foreach (var o in others) o.IsDefault = false;
        }

        db.Warehouses.Add(w);
        await db.SaveChangesAsync();
        return w;
    }

    public async Task<bool> UpdateAsync(Warehouse w)
    {
        var exists = await db.Warehouses.AsNoTracking().AnyAsync(x => x.Code == w.Code && x.Id != w.Id);
        if (exists) throw new InvalidOperationException("Mã kho đã tồn tại.");

        if (w.IsDefault)
        {
            var others = await db.Warehouses.Where(x => x.IsDefault && x.Id != w.Id).ToListAsync();
            foreach (var o in others) o.IsDefault = false;
        }

        db.Warehouses.Update(w);
        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var w = await db.Warehouses.FindAsync(id);
        if (w is null) return false;
        if (await db.Receipts.AnyAsync(r => r.WarehouseId == id) ||
            await db.Issues.AnyAsync(i => i.WarehouseId == id) ||
            await db.Stocktakes.AnyAsync(s => s.WarehouseId == id) ||
            await db.Transfers.AnyAsync(t => t.FromWarehouseId == id || t.ToWarehouseId == id))
            throw new InvalidOperationException("Kho đang được sử dụng, không thể xóa.");
        db.Warehouses.Remove(w);
        return await db.SaveChangesAsync() > 0;
    }
}