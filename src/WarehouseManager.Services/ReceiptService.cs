// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W4-02/W4-03 – ReceiptService, StockLedger, chống xác nhận lặp (tuần 4, nhánh feature/tuan-nhap-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Services;

/// <summary>Nghiệp vụ phiếu nhập: tạo, sửa, xác nhận và cộng tồn.</summary>
public class ReceiptService(AppDbContext context, StockLedger stockLedger)
{

    public async Task<List<Receipt>> SearchAsync(string? q, int? status)
    {
        var query = context.Receipts.AsNoTracking()
            .Include(r => r.Warehouse).Include(r => r.Partner)
            .Include(r => r.Lines).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(r => r.Code.Contains(q) || (r.Note ?? "").Contains(q));
        }
        if (status is >= 0)
        {
            var s = (DocumentStatus)status.Value;
            query = query.Where(r => r.Status == s);
        }
        return await query.OrderByDescending(r => r.ReceiptDate).ThenByDescending(r => r.Id).ToListAsync();
    }

    public Task<Receipt?> GetAsync(int id) =>
        context.Receipts.AsNoTracking()
            .Include(r => r.Warehouse).Include(r => r.Partner)
            .Include(r => r.Lines).ThenInclude(l => l.Item)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<string> NextCodeAsync()
    {
        var prefix = "PN" + DateTime.Today.ToString("yyMMdd");
        var last = await context.Receipts.Where(r => r.Code.StartsWith(prefix))
            .OrderByDescending(r => r.Code).Select(r => r.Code).FirstOrDefaultAsync();
        var n = 1;
        if (last is not null && int.TryParse(last[prefix.Length..], out var k))
        {
            n = k + 1;
        }
        return prefix + n.ToString("000");
    }

    public async Task<(bool Ok, string? Error, int Id)> CreateAsync(Receipt model, int userId)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        if (await context.Receipts.AnyAsync(r => r.Code == model.Code))
        {
            return (false, $"Số phiếu {model.Code} đã tồn tại.", 0);
        }
        if (model.Lines.Count == 0)
        {
            return (false, "Phiếu nhập phải có ít nhất một dòng hàng.", 0);
        }
        if (model.Lines.Any(l => l.Quantity <= 0))
        {
            return (false, "Số lượng từng dòng phải lớn hơn 0.", 0);
        }

        model.Status = DocumentStatus.Draft;
        model.CreatedBy = userId;
        context.Receipts.Add(model);
        await context.SaveChangesAsync();
        return (true, null, model.Id);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(Receipt model)
    {
        var current = await context.Receipts.Include(r => r.Lines)
            .FirstOrDefaultAsync(r => r.Id == model.Id);
        if (current is null)
        {
            return (false, "Phiếu nhập không còn tồn tại.");
        }
        if (current.Status != DocumentStatus.Draft)
        {
            return (false, "Chỉ sửa được phiếu nhập ở trạng thái Nháp.");
        }
        if (await context.Receipts.AnyAsync(r => r.Code == model.Code && r.Id != model.Id))
        {
            return (false, $"Số phiếu {model.Code} đã tồn tại.");
        }

        current.Code = model.Code;
        current.ReceiptDate = model.ReceiptDate;
        current.WarehouseId = model.WarehouseId;
        current.PartnerId = model.PartnerId;
        current.Note = model.Note;
        context.ReceiptLines.RemoveRange(current.Lines);
        current.Lines = model.Lines;
        await context.SaveChangesAsync();
        return (true, null);
    }

    /// <summary>
    /// Xác nhận phiếu: chỉ chạy một lần nhờ kiểm tra trạng thái + RowVersion.
    /// Mọi thay đổi tồn đi qua StockLedger để sổ biến động luôn khớp.
    /// </summary>
    public async Task<(bool Ok, string? Error)> ConfirmAsync(int id, int userId, byte[]? rowVersion)
    {
        var receipt = await context.Receipts.Include(r => r.Lines)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (receipt is null)
        {
            return (false, "Phiếu nhập không tồn tại.");
        }
        if (receipt.Status == DocumentStatus.Confirmed)
        {
            return (false, "Phiếu này đã được xác nhận trước đó.");
        }
        if (receipt.Status == DocumentStatus.Cancelled)
        {
            return (false, "Phiếu đã hủy, không thể xác nhận.");
        }
        if (rowVersion is { Length: > 0 })
        {
            context.Entry(receipt).Property(r => r.RowVersion).OriginalValue = rowVersion;
        }

        try
        {
            await using var tx = await context.Database.BeginTransactionAsync();
            foreach (var line in receipt.Lines)
            {
                await stockLedger.ApplyInAsync(receipt.WarehouseId, line.ItemId, line.Quantity,
                    receipt.Id, receipt.Code, userId);
            }
            receipt.Status = DocumentStatus.Confirmed;
            receipt.ConfirmedBy = userId;
            receipt.ConfirmedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null);
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Phiếu vừa bị người khác thay đổi. Mở lại và thử lại.");
        }
        catch (Exception ex)
        {
            return (false, "Không xác nhận được: " + ex.Message);
        }
    }

    public async Task<(bool Ok, string? Error)> CancelAsync(int id, int userId)
    {
        var receipt = await context.Receipts.FindAsync(id);
        if (receipt is null)
        {
            return (false, "Phiếu nhập không tồn tại.");
        }
        if (receipt.Status == DocumentStatus.Confirmed)
        {
            return (false, "Phiếu đã xác nhận thì không hủy; hãy lập phiếu điều chỉnh.");
        }
        receipt.Status = DocumentStatus.Cancelled;
        receipt.ConfirmedBy = userId;
        receipt.ConfirmedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return (true, null);
    }
}
