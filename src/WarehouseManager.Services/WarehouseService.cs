// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Services;

public class WarehouseService(AppDbContext context)
{

    public async Task<List<Warehouse>> SearchAsync(string? q, bool includeInactive = false)
    {
        var query = context.Warehouses.AsNoTracking();
        if (!includeInactive)
        {
            query = query.Where(w => w.IsActive);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(w => w.Code.Contains(q) || w.Name.Contains(q));
        }
        return await query.OrderBy(w => w.Code).ToListAsync();
    }

    public Task<Warehouse?> GetAsync(int id) =>
        context.Warehouses.FirstOrDefaultAsync(w => w.Id == id);

    /// <summary>BR-01: mã kho là duy nhất và không đổi sau khi đã phát sinh chứng từ.</summary>
    public async Task<(bool Ok, string? Error)> SaveAsync(Warehouse model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        if (await context.Warehouses.AnyAsync(w => w.Code == model.Code && w.Id != model.Id))
        {
            return (false, $"Mã kho {model.Code} đã tồn tại.");
        }

        if (model.Id == 0)
        {
            context.Warehouses.Add(model);
        }
        else
        {
            var current = await context.Warehouses.FindAsync(model.Id);
            if (current is null)
            {
                return (false, "Kho không còn tồn tại.");
            }
            if (current.Code != model.Code &&
                await context.Receipts.AnyAsync(r => r.WarehouseId == model.Id))
            {
                return (false, "Không đổi mã kho đã phát sinh chứng từ.");
            }
            current.Code = model.Code;
            current.Name = model.Name;
            current.Address = model.Address;
            current.IsActive = model.IsActive;
            current.IsDefault = model.IsDefault;
        }
        await context.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Ok, string? Error)> ToggleAsync(int id)
    {
        var w = await context.Warehouses.FindAsync(id);
        if (w is null)
        {
            return (false, "Kho không tồn tại.");
        }
        if (w.IsActive && await context.Inventories.AnyAsync(i => i.WarehouseId == id && i.Quantity > 0))
        {
            return (false, "Kho còn tồn, không thể ngừng sử dụng.");
        }
        w.IsActive = !w.IsActive;
        await context.SaveChangesAsync();
        return (true, null);
    }
}
