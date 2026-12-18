// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class ReportService(WarehouseDbContext db)
{
    public record InventoryReportRow(string WarehouseCode, string WarehouseName,
        string ItemCode, string ItemName, string UnitName,
        decimal OpeningQty, decimal InQty, decimal OutQty, decimal AdjustQty, decimal ClosingQty);

    public async Task<List<InventoryReportRow>> GetInventoryReportAsync(DateTime from, DateTime to, int? warehouseId = null)
    {
        var q = db.Inventories.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Item!).ThenInclude(it => it.Unit!)
            .Where(i => i.Item!.IsActive);

        if (warehouseId.HasValue) q = q.Where(i => i.WarehouseId == warehouseId);

        var inventories = await q.ToListAsync();
        var itemIds = inventories.Select(i => i.ItemId).Distinct().ToList();
        var warehouseIds = inventories.Select(i => i.WarehouseId).Distinct().ToList();

        var movements = await db.StockMovements.AsNoTracking()
            .Where(m => itemIds.Contains(m.Inventory!.ItemId) && warehouseIds.Contains(m.Inventory!.WarehouseId)
                && m.CreatedAt >= from && m.CreatedAt <= to)
            .Include(m => m.Inventory!).ThenInclude(i => i.Item!)
            .Include(m => m.Inventory!).ThenInclude(i => i.Warehouse!)
            .ToListAsync();

        var result = new List<InventoryReportRow>();
        foreach (var inv in inventories)
        {
            var itemMovs = movements.Where(m => m.InventoryId == inv.Id).OrderBy(m => m.CreatedAt).ToList();
            var closingQty = inv.Quantity;
            var inQty = 0m;
            var outQty = 0m;
            var adjQty = 0m;

            foreach (var m in itemMovs)
            {
                closingQty -= m.QuantityChange;
                if (m.MovementType == MovementType.In) inQty += m.QuantityChange;
                else if (m.MovementType == MovementType.Out) outQty += -m.QuantityChange;
                else adjQty += m.QuantityChange;
            }

            result.Add(new InventoryReportRow(
                inv.Warehouse!.Code, inv.Warehouse!.Name,
                inv.Item!.Code, inv.Item!.Name, inv.Item!.Unit!.Name,
                closingQty, inQty, outQty, adjQty, inv.Quantity
            ));
        }

        return result.OrderBy(r => r.WarehouseCode).ThenBy(r => r.ItemCode).ToList();
    }

    public record ReceiptSummaryRow(string Code, DateTime Date, string Warehouse, string Partner, DocumentStatus Status, int LineCount, decimal TotalQty);

    public async Task<List<ReceiptSummaryRow>> GetReceiptSummaryAsync(DateTime from, DateTime to, int? warehouseId = null, DocumentStatus? status = null)
    {
        var q = db.Receipts.AsNoTracking()
            .Include(r => r.Warehouse!)
            .Include(r => r.Partner)
            .Include(r => r.Lines!)
            .Where(r => r.ReceiptDate >= from && r.ReceiptDate <= to);

        if (warehouseId.HasValue) q = q.Where(r => r.WarehouseId == warehouseId);
        if (status.HasValue) q = q.Where(r => r.Status == status);

        var receipts = await q.ToListAsync();
        return receipts.Select(r => new ReceiptSummaryRow(
            r.Code, r.ReceiptDate, r.Warehouse!.Name, r.Partner?.Name ?? "", r.Status,
            r.Lines.Count, r.Lines.Sum(l => l.Quantity)
        )).OrderByDescending(r => r.Date).ToList();
    }

    public record IssueSummaryRow(string Code, DateTime Date, string Warehouse, string Partner, DocumentStatus Status, int LineCount, decimal TotalQty);

    public async Task<List<IssueSummaryRow>> GetIssueSummaryAsync(DateTime from, DateTime to, int? warehouseId = null, DocumentStatus? status = null)
    {
        var q = db.Issues.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Partner)
            .Include(i => i.Lines!)
            .Where(i => i.IssueDate >= from && i.IssueDate <= to);

        if (warehouseId.HasValue) q = q.Where(i => i.WarehouseId == warehouseId);
        if (status.HasValue) q = q.Where(i => i.Status == status);

        var issues = await q.ToListAsync();
        return issues.Select(i => new IssueSummaryRow(
            i.Code, i.IssueDate, i.Warehouse!.Name, i.Partner?.Name ?? "", i.Status,
            i.Lines.Count, i.Lines.Sum(l => l.Quantity)
        )).OrderByDescending(i => i.Date).ToList();
    }

    public record TransferSummaryRow(string Code, DateTime Date, string FromWarehouse, string ToWarehouse, DocumentStatus Status, int LineCount, decimal TotalQty);

    public async Task<List<TransferSummaryRow>> GetTransferSummaryAsync(DateTime from, DateTime to, int? fromWarehouseId = null, int? toWarehouseId = null, DocumentStatus? status = null)
    {
        var q = db.Transfers.AsNoTracking()
            .Include(t => t.FromWarehouse)
            .Include(t => t.ToWarehouse)
            .Include(t => t.Lines!)
            .Where(t => t.TransferDate >= from && t.TransferDate <= to);

        if (fromWarehouseId.HasValue) q = q.Where(t => t.FromWarehouseId == fromWarehouseId);
        if (toWarehouseId.HasValue) q = q.Where(t => t.ToWarehouseId == toWarehouseId);
        if (status.HasValue) q = q.Where(t => t.Status == status);

        var transfers = await q.ToListAsync();
        return transfers.Select(t => new TransferSummaryRow(
            t.Code, t.TransferDate, t.FromWarehouse!.Name, t.ToWarehouse!.Name, t.Status,
            t.Lines.Count, t.Lines.Sum(l => l.Quantity)
        )).OrderByDescending(t => t.Date).ToList();
    }

    public record StocktakeSummaryRow(string Code, DateTime Date, string Warehouse, DocumentStatus Status, int LineCount, int DiffCount);

    public async Task<List<StocktakeSummaryRow>> GetStocktakeSummaryAsync(DateTime from, DateTime to, int? warehouseId = null, DocumentStatus? status = null)
    {
        var q = db.Stocktakes.AsNoTracking()
            .Include(s => s.Warehouse!)
            .Include(s => s.Lines!)
            .Where(s => s.StocktakeDate >= from && s.StocktakeDate <= to);

        if (warehouseId.HasValue) q = q.Where(s => s.WarehouseId == warehouseId);
        if (status.HasValue) q = q.Where(s => s.Status == status);

        var stocktakes = await q.ToListAsync();
        return stocktakes.Select(s => new StocktakeSummaryRow(
            s.Code, s.StocktakeDate, s.Warehouse!.Name, s.Status,
            s.Lines.Count, s.Lines.Count(l => l.Difference != 0)
        )).OrderByDescending(s => s.Date).ToList();
    }

    public record TopItemRow(string ItemCode, string ItemName, string UnitName, decimal TotalIn, decimal TotalOut, decimal NetChange);

    public async Task<List<TopItemRow>> GetTopItemsAsync(DateTime from, DateTime to, int? warehouseId = null, int top = 10)
    {
        var q = db.StockMovements.AsNoTracking()
            .Include(m => m.Inventory!).ThenInclude(i => i.Item!).ThenInclude(it => it.Unit!)
            .Include(m => m.Inventory!).ThenInclude(i => i.Warehouse!)
            .Where(m => m.CreatedAt >= from && m.CreatedAt <= to);

        if (warehouseId.HasValue) q = q.Where(m => m.Inventory!.WarehouseId == warehouseId);

        var movements = await q.ToListAsync();

        var grouped = movements
            .GroupBy(m => new { ItemId = m.Inventory!.ItemId, ItemCode = m.Inventory!.Item!.Code, ItemName = m.Inventory!.Item!.Name, UnitName = m.Inventory!.Item!.Unit!.Name })
            .Select(g => new TopItemRow(
                g.Key.ItemCode, g.Key.ItemName, g.Key.UnitName,
                g.Where(m => m.MovementType == MovementType.In).Sum(m => m.QuantityChange),
                g.Where(m => m.MovementType == MovementType.Out).Sum(m => -m.QuantityChange),
                g.Sum(m => m.QuantityChange)
            ))
            .OrderByDescending(r => Math.Abs(r.NetChange))
            .Take(top)
            .ToList();

        return grouped;
    }

    public record LowStockRow(string WarehouseCode, string WarehouseName,
        string ItemCode, string ItemName, string UnitName,
        decimal Quantity, decimal MinStock, decimal Shortage);

    public async Task<List<LowStockRow>> GetLowStockAsync(int? warehouseId = null)
    {
        var q = db.Inventories.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Item!).ThenInclude(it => it.Unit!)
            .Where(i => i.Item!.IsActive && (i.Quantity - i.ReservedQuantity) <= i.Item!.MinStock);

        if (warehouseId.HasValue) q = q.Where(i => i.WarehouseId == warehouseId);

        var inventories = await q.ToListAsync();
        return inventories.Select(i => new LowStockRow(
            i.Warehouse!.Code, i.Warehouse!.Name,
            i.Item!.Code, i.Item!.Name, i.Item!.Unit!.Name,
            i.Quantity - i.ReservedQuantity, i.Item!.MinStock, i.Item!.MinStock - (i.Quantity - i.ReservedQuantity)
        )).OrderBy(r => r.Shortage).ToList();
    }
}