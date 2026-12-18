// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-02/W5-03 – IssueService kiểm tra tồn toàn phiếu, màn hình tồn – lịch sử (tuần 5, nhánh feature/tuan-xuat-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Entities;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Services;

/// <summary>Nghiệp vụ phiếu xuất: kiểm tra tồn toàn phiếu trước khi trừ.</summary>
public class IssueService(AppDbContext context, StockLedger stockLedger)
{

    public async Task<List<Issue>> SearchAsync(string? q, int? status)
    {
        var query = context.Issues.AsNoTracking().Include(r => r.Warehouse)
            .Include(r => r.Lines).AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
        {
            q = q.Trim();
            query = query.Where(r => r.Code.Contains(q) || r.Recipient.Contains(q));
        }
        if (status is >= 0)
        {
            var s = (DocumentStatus)status.Value;
            query = query.Where(r => r.Status == s);
        }
        return await query.OrderByDescending(r => r.IssueDate).ThenByDescending(r => r.Id).ToListAsync();
    }

    public Task<Issue?> GetAsync(int id) =>
        context.Issues.AsNoTracking().Include(r => r.Warehouse)
            .Include(r => r.Lines).ThenInclude(l => l.Item)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task<string> NextCodeAsync()
    {
        var prefix = "PX" + DateTime.Today.ToString("yyMMdd");
        var last = await context.Issues.Where(r => r.Code.StartsWith(prefix))
            .OrderByDescending(r => r.Code).Select(r => r.Code).FirstOrDefaultAsync();
        var n = 1;
        if (last is not null && int.TryParse(last[prefix.Length..], out var k))
        {
            n = k + 1;
        }
        return prefix + n.ToString("000");
    }

    public async Task<(bool Ok, string? Error, int Id)> CreateAsync(Issue model, int userId)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        if (await context.Issues.AnyAsync(r => r.Code == model.Code))
        {
            return (false, $"Số phiếu {model.Code} đã tồn tại.", 0);
        }
        if (model.Lines.Count == 0)
        {
            return (false, "Phiếu xuất phải có ít nhất một dòng hàng.", 0);
        }
        var error = await CheckStockAsync(model.WarehouseId, model.Lines);
        if (error is not null)
        {
            return (false, error, 0);
        }
        model.Status = DocumentStatus.Draft;
        model.CreatedBy = userId;
        context.Issues.Add(model);
        await context.SaveChangesAsync();
        return (true, null, model.Id);
    }

    public async Task<(bool Ok, string? Error)> UpdateAsync(Issue model)
    {
        var current = await context.Issues.Include(r => r.Lines).FirstOrDefaultAsync(r => r.Id == model.Id);
        if (current is null)
        {
            return (false, "Phiếu xuất không còn tồn tại.");
        }
        if (current.Status != DocumentStatus.Draft)
        {
            return (false, "Chỉ sửa được phiếu xuất ở trạng thái Nháp.");
        }
        if (await context.Issues.AnyAsync(r => r.Code == model.Code && r.Id != model.Id))
        {
            return (false, $"Số phiếu {model.Code} đã tồn tại.");
        }
        var error = await CheckStockAsync(model.WarehouseId, model.Lines);
        if (error is not null)
        {
            return (false, error);
        }

        current.Code = model.Code;
        current.IssueDate = model.IssueDate;
        current.WarehouseId = model.WarehouseId;
        current.Recipient = model.Recipient;
        current.Purpose = model.Purpose;
        current.Note = model.Note;
        context.IssueLines.RemoveRange(current.Lines);
        current.Lines = model.Lines;
        await context.SaveChangesAsync();
        return (true, null);
    }

    /// <summary>Kiểm tra tổng nhu cầu của cả phiếu, không kiểm tra từng dòng rời rạc.</summary>
    private async Task<string?> CheckStockAsync(int warehouseId, IEnumerable<IssueLine> lines)
    {
        var need = lines.GroupBy(l => l.ItemId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Quantity));
        foreach (var (itemId, qty) in need)
        {
            if (qty <= 0)
            {
                return "Số lượng xuất phải lớn hơn 0.";
            }
            var have = await context.Inventories
                .Where(i => i.WarehouseId == warehouseId && i.ItemId == itemId)
                .Select(i => (decimal?)i.Quantity).FirstOrDefaultAsync() ?? 0m;
            if (have < qty)
            {
                var code = await context.Items.Where(i => i.Id == itemId)
                    .Select(i => i.Code).FirstOrDefaultAsync() ?? itemId.ToString();
                return $"{code}: cần {qty:0.###} nhưng kho chỉ còn {have:0.###}.";
            }
        }
        return null;
    }

    public async Task<(bool Ok, string? Error)> ConfirmAsync(int id, int userId, byte[]? rowVersion)
    {
        var issue = await context.Issues.Include(r => r.Lines).FirstOrDefaultAsync(r => r.Id == id);
        if (issue is null)
        {
            return (false, "Phiếu xuất không tồn tại.");
        }
        if (issue.Status == DocumentStatus.Confirmed)
        {
            return (false, "Phiếu này đã được xác nhận trước đó.");
        }
        if (issue.Status == DocumentStatus.Cancelled)
        {
            return (false, "Phiếu đã hủy, không thể xác nhận.");
        }
        if (rowVersion is { Length: > 0 })
        {
            context.Entry(issue).Property(r => r.RowVersion).OriginalValue = rowVersion;
        }

        try
        {
            await using var tx = await context.Database.BeginTransactionAsync();
            foreach (var line in issue.Lines)
            {
                await stockLedger.ApplyOutAsync(issue.WarehouseId, line.ItemId, line.Quantity,
                    issue.Id, issue.Code, userId);
            }
            issue.Status = DocumentStatus.Confirmed;
            issue.ConfirmedBy = userId;
            issue.ConfirmedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            await tx.CommitAsync();
            return (true, null);
        }
        catch (BusinessRuleException ex)
        {
            return (false, ex.Message);
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Phiếu vừa bị người khác thay đổi. Mở lại và thử lại.");
        }
    }

    public async Task<(bool Ok, string? Error)> CancelAsync(int id, int userId)
    {
        var issue = await context.Issues.FindAsync(id);
        if (issue is null)
        {
            return (false, "Phiếu xuất không tồn tại.");
        }
        if (issue.Status == DocumentStatus.Confirmed)
        {
            return (false, "Phiếu đã xác nhận thì không hủy; hãy lập phiếu nhập trả lại.");
        }
        issue.Status = DocumentStatus.Cancelled;
        issue.ConfirmedBy = userId;
        issue.ConfirmedAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return (true, null);
    }
}
