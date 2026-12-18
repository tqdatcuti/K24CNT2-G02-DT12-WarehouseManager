// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W3-02/W3-03 – CRUD kho – mặt hàng – đối tác, kiểm tra mã trùng, layout (tuần 3, nhánh feature/tuan-danh-muc)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;

namespace WarehouseManager.Services;

public class ItemService(AppDbContext context)
{

    public async Task<List<Item>> SearchAsync(string? q, int? categoryId, bool includeInactive = false)
    {
        var query = context.Items.AsNoTracking()
            .Include(i => i.Category).Include(i => i.Unit).AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(i => i.IsActive);
        }
        if (categoryId is > 0)
        {
            query = query.Where(i => i.CategoryId == categoryId);
        }
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(i => i.Code.Contains(q) || i.Name.Contains(q));
        }
        return await query.OrderBy(i => i.Code).ToListAsync();
    }

    public Task<Item?> GetAsync(int id) =>
        context.Items.Include(i => i.Category).Include(i => i.Unit)
            .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<(bool Ok, string? Error)> SaveAsync(Item model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        if (model.MinStock < 0)
        {
            return (false, "Tồn tối thiểu không được âm.");
        }
        if (await context.Items.AnyAsync(i => i.Code == model.Code && i.Id != model.Id))
        {
            return (false, $"Mã mặt hàng {model.Code} đã tồn tại.");
        }

        if (model.Id == 0)
        {
            context.Items.Add(model);
        }
        else
        {
            var current = await context.Items.FindAsync(model.Id);
            if (current is null)
            {
                return (false, "Mặt hàng không còn tồn tại.");
            }
            if (current.Code != model.Code &&
                await context.ReceiptLines.AnyAsync(l => l.ItemId == model.Id))
            {
                return (false, "Không đổi mã mặt hàng đã phát sinh chứng từ.");
            }
            current.Code = model.Code;
            current.Name = model.Name;
            current.CategoryId = model.CategoryId;
            current.UnitId = model.UnitId;
            current.MinStock = model.MinStock;
            current.IsActive = model.IsActive;
        }
        await context.SaveChangesAsync();
        return (true, null);
    }
}
