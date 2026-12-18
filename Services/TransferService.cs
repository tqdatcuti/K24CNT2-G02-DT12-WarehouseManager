// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class TransferService(WarehouseDbContext db, StockLedger ledger)
{
    public Task<List<Transfer>> GetAllAsync(DateTime? from, DateTime? to, DocumentStatus? status, int? fromWarehouseId, int? toWarehouseId, string? search)
    {
        var q = db.Transfers.AsNoTracking()
            .Include(t => t.FromWarehouse)
            .Include(t => t.ToWarehouse)
            .OrderByDescending(t => t.TransferDate)
            .AsQueryable();

        if (from.HasValue) q = q.Where(t => t.TransferDate >= from);
        if (to.HasValue) q = q.Where(t => t.TransferDate <= to);
        if (status.HasValue) q = q.Where(t => t.Status == status);
        if (fromWarehouseId.HasValue) q = q.Where(t => t.FromWarehouseId == fromWarehouseId);
        if (toWarehouseId.HasValue) q = q.Where(t => t.ToWarehouseId == toWarehouseId);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(t => t.Code.Contains(search));

        return q.ToListAsync();
    }

    public Task<Transfer?> GetByIdAsync(int id) => db.Transfers
        .Include(t => t.FromWarehouse)
        .Include(t => t.ToWarehouse)
        .Include(t => t.Lines!).ThenInclude(l => l.Item!).ThenInclude(i => i.Unit!)
        .AsNoTracking()
        .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<string> GenerateCodeAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"CK{year}";
        var last = await db.Transfers
            .Where(t => t.Code.StartsWith(prefix))
            .OrderByDescending(t => t.Code)
            .Select(t => t.Code)
            .FirstOrDefaultAsync();

        int seq = 1;
        if (last != null && int.TryParse(last[prefix.Length..], out var n))
            seq = n + 1;

        return $"{prefix}{seq:D5}";
    }

    public async Task<Transfer> CreateAsync(Transfer t, List<TransferLine> lines, int userId)
    {
        if (await db.Transfers.AnyAsync(x => x.Code == t.Code))
            throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        if (t.FromWarehouseId == t.ToWarehouseId)
            throw new InvalidOperationException("Kho nguồn và kho đích phải khác nhau.");

        t.Status = DocumentStatus.Draft;
        t.CreatedBy = userId;
        t.Lines = lines;

        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new InvalidOperationException("Số lượng phải lớn hơn 0.");
        }

        db.Transfers.Add(t);
        await db.SaveChangesAsync();
        return t;
    }

    public async Task<bool> UpdateDraftAsync(Transfer t, List<TransferLine> lines)
    {
        var existing = await db.Transfers
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == t.Id);

        if (existing is null || existing.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ sửa được phiếu nháp.");

        var dup = await db.Transfers.AsNoTracking().AnyAsync(x => x.Code == t.Code && x.Id != t.Id);
        if (dup) throw new InvalidOperationException("Mã phiếu đã tồn tại.");

        if (t.FromWarehouseId == t.ToWarehouseId)
            throw new InvalidOperationException("Kho nguồn và kho đích phải khác nhau.");

        existing.FromWarehouseId = t.FromWarehouseId;
        existing.ToWarehouseId = t.ToWarehouseId;
        existing.TransferDate = t.TransferDate;
        existing.Note = t.Note;

        db.TransferLines.RemoveRange(existing.Lines!);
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
        var t = await db.Transfers
            .Include(x => x.Lines!)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (t is null || t.Status != DocumentStatus.Draft)
            throw new InvalidOperationException("Chỉ xác nhận phiếu nháp.");

        // Kiểm tra tồn kho nguồn
        foreach (var line in t.Lines!)
        {
            var hasStock = await ledger.HasAvailableQuantity(t.FromWarehouseId, line.ItemId, line.Quantity);
            if (!hasStock)
                throw new InvalidOperationException($"Không đủ tồn kho tại kho nguồn cho mặt hàng ID {line.ItemId}.");
        }

        foreach (var line in t.Lines!)
        {
            // Xuất từ kho nguồn
            var invOut = await ledger.GetOrCreateInventory(t.FromWarehouseId, line.ItemId);
            await ledger.AddMovement(invOut, MovementType.Out, DocumentType.Transfer, t.Id, line.Id, -line.Quantity, userId, $"Chuyển xuất: {t.Code}");

            // Nhập vào kho đích
            var invIn = await ledger.GetOrCreateInventory(t.ToWarehouseId, line.ItemId);
            await ledger.AddMovement(invIn, MovementType.In, DocumentType.Transfer, t.Id, line.Id, line.Quantity, userId, $"Chuyển nhập: {t.Code}");
        }

        t.Status = DocumentStatus.Confirmed;
        t.ConfirmedBy = userId;
        t.ConfirmedAt = DateTime.UtcNow;

        return await db.SaveChangesAsync() > 0;
    }

    public async Task<bool> CancelAsync(int id)
    {
        var t = await db.Transfers.FindAsync(id);
        if (t is null || t.Status != DocumentStatus.Confirmed)
            throw new InvalidOperationException("Chỉ hủy phiếu đã xác nhận.");

        t.Status = DocumentStatus.Cancelled;
        return await db.SaveChangesAsync() > 0;
    }
}