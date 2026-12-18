// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class ReceiptService(WarehouseDbContext db, StockLedger ledger)
{
    public Task<List<Receipt>> GetAllAsync(DateTime? from, DateTime? to, DocumentStatus? status, int? warehouseId, string? search)
    {
        var q = db.Receipts.AsNoTracking()
            .Include(r => r.Warehouse!)
            .Include(r => r.Partner)
            .OrderByDescending(r => r.ReceiptDate)
            .AsQueryable();

        if (from.HasValue) q = q.Where(r => r.ReceiptDate >= from);
        if (to.HasValue) q = q.Where(r => r.ReceiptDate <= to);
        if (status.HasValue) q = q.Where(r => r.Status == status);
        if (warehouseId.HasValue) q = q.Where(r => r.WarehouseId == warehouseId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(r => r.Code.Contains(search) || (r.Partner != null && r.Partner.Name.Contains(search)));

        return q.ToListAsync();
    }

    public Task<Receipt?> GetByIdAsync(int id) => db.Receipts
        .Include(r => r.Warehouse!)
        .Include(r => r.Partner)
        .Include(r => r.Lines!).ThenInclude(l => l.Item!).ThenInclude(i => i.Unit!)
        .AsNoTracking()
        .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<string> GenerateCodeAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"PN{year}";
        var last = await db.Receipts
            .Where(r => r.Code.StartsWith(prefix))
            .OrderByDescending(r => r.Code)
            .Select(r => r.Code)
            .FirstOrDefaultAsync();

        int seq = 1;
        if (last != null && int.TryParse(last[prefix.Length..], out var n))
            seq = n + 1;

        return $"{prefix}{seq:D5}";
    }

    public async Task<Receipt> CreateAsync(Receipt r, List<ReceiptLine> lines, int userId)
    {
        if (await db.Receipts.AnyAsync(x => x.Code == r.Code))
            throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        r.Status = DocumentStatus.Draft;
        r.CreatedBy = userId;
        r.Lines = lines;

        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
        }

        db.Receipts.Add(r);
        await db.SaveChangesAsync();
        return r;
    }

    public async Task<bool> UpdateDraftAsync(Receipt r, List<ReceiptLine> lines)
    {
        var existing = await db.Receipts
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == r.Id);

        if (existing is null || existing.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ sửa được phiếu nháp.");

        var dup = await db.Receipts.AsNoTracking().AnyAsync(x => x.Code == r.Code && x.Id != r.Id);
        if (dup) throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        existing.WarehouseId = r.WarehouseId;
        existing.PartnerId = r.PartnerId;
        existing.ReceiptDate = r.ReceiptDate;
        existing.Note = r.Note;

        db.ReceiptLines.RemoveRange(existing.Lines!);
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
        var r = await db.Receipts
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (r is null || r.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ xác nhận phiếu nháp.");

        foreach (var line in r.Lines!)
        {
            var inv = await ledger.GetOrCreateInventory(r.WarehouseId, line.ItemId);
            await ledger.AddMovement(inv, MovementType.In, DocumentType.Receipt, r.Id, line.Id, line.Quantity, userId, $"Nhập kho: {r.Code}");
        }

        r.Status = DocumentStatus.Confirmed;
        r.ConfirmedBy = userId;
        r.ConfirmedAt = DateTime.UtcNow;

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var r = await db.Receipts.FindAsync(id);
        if (r is null || r.Status != DocumentStatus.Confirmed)
            throw new InvalidOperationException("Chỉ hủy phiếu đã xác nhận.");

        r.Status = DocumentStatus.Cancelled;
        return await db.SaveChangesAsync() > 0;
    }

    public Task<List<Partner>> GetSuppliersAsync() => db.Partners
        .Where(p => p.Kind == PartnerKind.Supplier || p.Kind == PartnerKind.Both)
        .AsNoTracking().OrderBy(p => p.Name).ToListAsync();
}