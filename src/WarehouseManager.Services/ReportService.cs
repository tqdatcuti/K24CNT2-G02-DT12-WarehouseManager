// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-01/W6-02/W6-04 – kiểm kê, ba báo cáo nhập – xuất – tồn, xuất Excel (tuần 6, nhánh feature/tuan-kiem-ke-bao-cao)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Web.Data;
using WarehouseManager.Web.Models.Enums;

namespace WarehouseManager.Services;

public record ReceiptReportRow(string Code, DateTime Date, string Warehouse, string? Partner,
    int LineCount, decimal TotalQuantity, decimal TotalAmount);

public record IssueReportRow(string Code, DateTime Date, string Warehouse, string Recipient,
    int LineCount, decimal TotalQuantity);

public record SummaryReport(int ReceiptCount, decimal ReceiptQuantity, decimal ReceiptAmount,
    int IssueCount, decimal IssueQuantity, int LowStockCount);

/// <summary>Ba báo cáo nhập – xuất – tồn theo khoảng thời gian và kho.</summary>
public class ReportService(AppDbContext context)
{

    public async Task<List<ReceiptReportRow>> ReceiptsAsync(DateTime from, DateTime to, int? warehouseId)
    {
        var end = to.Date.AddDays(1);
        var query = context.Receipts.AsNoTracking()
            .Include(r => r.Warehouse).Include(r => r.Partner).Include(r => r.Lines)
            .Where(r => r.Status == DocumentStatus.Confirmed
                && r.ReceiptDate >= from.Date && r.ReceiptDate < end);
        if (warehouseId is > 0)
        {
            query = query.Where(r => r.WarehouseId == warehouseId);
        }
        var rows = await query.OrderBy(r => r.ReceiptDate).ThenBy(r => r.Code).ToListAsync();
        return rows.Select(r => new ReceiptReportRow(r.Code, r.ReceiptDate,
            r.Warehouse?.Name ?? "", r.Partner?.Name, r.Lines.Count,
            r.Lines.Sum(l => l.Quantity), r.Lines.Sum(l => l.Quantity * l.UnitPrice))).ToList();
    }

    public async Task<List<IssueReportRow>> IssuesAsync(DateTime from, DateTime to, int? warehouseId)
    {
        var end = to.Date.AddDays(1);
        var query = context.Issues.AsNoTracking()
            .Include(r => r.Warehouse).Include(r => r.Lines)
            .Where(r => r.Status == DocumentStatus.Confirmed
                && r.IssueDate >= from.Date && r.IssueDate < end);
        if (warehouseId is > 0)
        {
            query = query.Where(r => r.WarehouseId == warehouseId);
        }
        var rows = await query.OrderBy(r => r.IssueDate).ThenBy(r => r.Code).ToListAsync();
        return rows.Select(r => new IssueReportRow(r.Code, r.IssueDate,
            r.Warehouse?.Name ?? "", r.Recipient, r.Lines.Count,
            r.Lines.Sum(l => l.Quantity))).ToList();
    }

    public async Task<SummaryReport> SummaryAsync(DateTime from, DateTime to, int? warehouseId)
    {
        var receipts = await ReceiptsAsync(from, to, warehouseId);
        var issues = await IssuesAsync(from, to, warehouseId);
        var low = await context.Inventories.AsNoTracking()
            .Include(i => i.Item)
            .CountAsync(i => (warehouseId == null || i.WarehouseId == warehouseId)
                && i.Quantity <= i.Item!.MinStock);
        return new SummaryReport(receipts.Count, receipts.Sum(r => r.TotalQuantity),
            receipts.Sum(r => r.TotalAmount), issues.Count, issues.Sum(r => r.TotalQuantity), low);
    }
}
