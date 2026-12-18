// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class IssueService(WarehouseDbContext db, StockLedger ledger)
{
    public Task<List<Issue>> GetAllAsync(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var q = db.Issues.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Partner)
            .OrderByDescending(i => i.IssueDate)
            .AsQueryable();

        if (from.HasValue) q = q.Where(i => i.IssueDate >= from);
        if (to.HasValue) q = q.Where(i => i.IssueDate <= to);
        if (status.HasValue) q = q.Where(i => i.Status == status);
        if (warehouseId.HasValue) q = q.Where(i => i.WarehouseId == warehouseId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(i => i.Code.Contains(search) || (i.Partner != null && i.Partner.Name.Contains(search)));

        return q.ToListAsync();
    }

    public Task<Issue?> GetByIdAsync(int id) => db.Issues
        .Include(i => i.Warehouse!)
        .Include(i => i.Partner)
        .Include(i => i.Lines!).ThenInclude(l => l.Item!).ThenInclude(it => it.Unit!)
        .AsNoTracking()
        .FirstOrDefaultAsync(i => i.Id == id);

    public async Task<string> GenerateCodeAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"PX{year}";
        var last = await db.Issues
            .Where(i => i.Code.StartsWith(prefix))
            .OrderByDescending(i => i.Code)
            .Select(i => i.Code)
            .FirstOrDefaultAsync();

        int seq = 1;
        if (last != null && int.TryParse(last[prefix.Length..], out var n))
            seq = n + 1;

        return $"{prefix}{seq:D5}";
    }

    public async Task<Issue> CreateAsync(Issue i, List<IssueLine> lines, int userId)
    {
        if (await db.Issues.AnyAsync(x => x.Code == i.Code))
            throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        i.Status = DocumentStatus.Draft;
        i.CreatedBy = userId;
        i.Lines = lines;

        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
        }

        db.Issues.Add(i);
        await db.SaveChangesAsync();
        return i;
    }

    public async Task<bool> UpdateDraftAsync(Issue i, List<IssueLine> lines)
    {
        var existing = await db.Issues
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == i.Id);

        if (existing is null || existing.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ sửa được phiếu nháp.");

        var dup = await db.Issues.AsNoTracking().AnyAsync(x => x.Code == i.Code && x.Id != i.Id);
        if (dup) throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        existing.WarehouseId = i.WarehouseId;
        existing.PartnerId = i.PartnerId;
        existing.IssueDate = i.IssueDate;
        existing.Note = i.Note;

        db.IssueLines.RemoveRange(existing.Lines!);
        existing.Lines = lines;

        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
        }

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> ConfirmAsync(int id, int userId)
    {
        var i = await db.Issues
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (i is null || i.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ xác nhận phiếu nháp.");

        // Kiểm tra tồn kho
        foreach (var line in i.Lines!)
        {
            var hasStock = await ledger.HasAvailableQuantity(i.WarehouseId, line.ItemId, line.Quantity);
            if (!hasStock)
                throw new InvalidOperationException($"Không đủ tồn kho cho mặt hàng ID {line.ItemId}.");
        }

        foreach (var line in i.Lines!)
        {
            var inv = await ledger.GetOrCreateInventory(i.WarehouseId, line.ItemId);
            await ledger.AddMovement(inv, MovementType.Out, DocumentType.Issue, i.Id, line.Id, -line.Quantity, userId, $"Xuất kho: {i.Code}");
        }

        i.Status = DocumentStatus.Confirmed;
        i.ConfirmedBy = userId;
        i.ConfirmedAt = DateTime.UtcNow;

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var i = await db.Issues.FindAsync(id);
        if (i is null || i.Status != DocumentStatus.Confirmed)
            throw new InvalidOperationException("Chỉ hủy phiếu đã xác nhận.");

        i.Status = DocumentStatus.Cancelled;
        return await db.SaveChangesAsync() > 0;
    }

    public Task<List<Partner>> GetCustomersAsync() => db.Partners
        .Where(p => p.Kind == PartnerKind.Customer || p.Kind == PartnerKind.Both)
        .AsNoTracking().OrderBy(p => p.Name).ToListAsync();
}