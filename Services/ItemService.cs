// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class ItemService(WarehouseDbContext db)
{
    public Task<List<Item>> GetAllAsync(string? search = null, int? categoryId = null, bool? isActive = null)
    {
        var q = db.Items.AsNoTracking()
            .Include(i => i.Category!)
            .Include(i => i.Unit!)
            .OrderBy(i => i.Code)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(i => i.Code.Contains(search) || i.Name.Contains(search));

        if (categoryId.HasValue)
            q = q.Where(i => i.CategoryId == categoryId);

        if (isActive.HasValue)
            q = q.Where(i => i.IsActive == isActive);

        return q.ToListAsync();
    }

    public Task<Item?> GetByIdAsync(int id) => db.Items
        .Include(i => i.Category!)
        .Include(i => i.Unit!)
        .AsNoTracking()
        .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<Item> CreateAsync(Item item)
    {
        if (await db.Items.AnyAsync(x => x.Code == item.Code))
            throw new InvalidOperationException("Mã mặt hàng đã tồn tại.");

        db.Items.Add(item);
        await db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(Item item)
    {
        var exists = await db.Items.AsNoTracking().AnyAsync(x => x.Code == item.Code && x.Id != item.Id);
        if (exists) throw new InvalidOperationException("Mã mặt hàng đã tồn tại.");

        db.Items.Update(item);
        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await db.Items.FindAsync(id);
        if (item is null) return false;
        if (await db.ReceiptLines.AnyAsync(l => l.ItemId == id) ||
            await db.IssueLines.AnyAsync(l => l.ItemId == id) ||
            await db.TransferLines.AnyAsync(l => l.ItemId == id) ||
            await db.StocktakeLines.AnyAsync(l => l.ItemId == id))
            throw new InvalidOperationException("Mặt hàng đang được sử dụng, không thể xóa.");
        db.Items.Remove(item);
        return await db.SaveChangesAsync() > 0;
    }

    public Task<List<Category>> GetCategoriesAsync() => db.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    public Task<List<Unit>> GetUnitsAsync() => db.Units.AsNoTracking().OrderBy(u => u.Name).ToListAsync();

    public async Task<Category> CreateCategoryAsync(Category c)
    {
        if (await db.Categories.AnyAsync(x => x.Code == c.Code))
            throw new InvalidOperationException("Mã nhóm đã tồn tại.");
        db.Categories.Add(c);
        await db.SaveChangesAsync();
        return c;
    }

    public async Task<bool> UpdateCategoryAsync(Category c)
    {
        var exists = await db.Categories.AsNoTracking().AnyAsync(x => x.Code == c.Code && x.Id != c.Id);
        if (exists) throw new InvalidOperationException("Mã nhóm đã tồn tại.");
        db.Categories.Update(c);
        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return false;
        if (await db.Items.AnyAsync(i => i.CategoryId == id))
            throw new InvalidOperationException("Nhóm hàng đang có mặt hàng, không thể xóa.");
        db.Categories.Remove(c);
        return await db.SaveChangesAsync() > 0;
    }

    public async Task<Unit> CreateUnitAsync(Unit u)
    {
        if (await db.Units.AnyAsync(x => x.Code == u.Code))
            throw new InvalidOperationException("Mã đơn vị đã tồn tại.");
        db.Units.Add(u);
        await db.SaveChangesAsync();
        return u;
    }

    public async Task<bool> UpdateUnitAsync(Unit u)
    {
        var exists = await db.Units.AsNoTracking().AnyAsync(x => x.Code == u.Code && x.Id != u.Id);
        if (exists) throw new InvalidOperationException("Mã đơn vị đã tồn tại.");
        db.Units.Update(u);
        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteUnitAsync(int id)
    {
        var u = await db.Units.FindAsync(id);
        if (u is null) return false;
        if (await db.Items.AnyAsync(i => i.UnitId == id))
            throw new InvalidOperationException("Đơn vị đang được dùng, không thể xóa.");
        db.Units.Remove(u);
        return await db.SaveChangesAsync() > 0;
    }
}