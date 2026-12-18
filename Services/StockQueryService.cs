// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class StockQueryService(WarehouseDbContext db)
{
    public record StockDto(int WarehouseId, string WarehouseCode, string WarehouseName,
        int ItemId, string ItemCode, string ItemName, string UnitName,
        decimal Quantity, decimal ReservedQuantity, decimal AvailableQuantity, decimal MinStock);

    public async Task<List<StockDto>> GetStockAsync(int? warehouseId = null, int? categoryId = null, string? search = null, bool? lowStockOnly = null)
    {
        var q = db.Inventories.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Item!).ThenInclude(it => it.Category!)
            .Include(i => i.Item!).ThenInclude(it => it.Unit!)
            .Where(i => i.Item!.IsActive)
            .AsQueryable();

        if (warehouseId.HasValue)
            q = q.Where(i => i.WarehouseId == warehouseId);

        if (categoryId.HasValue)
            q = q.Where(i => i.Item!.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(i => i.Item!.Code.Contains(search) || i.Item!.Name.Contains(search));

        var inventories = await q.ToListAsync();
        var result = inventories.Select(i => new StockDto(
            i.WarehouseId,
            i.Warehouse!.Code,
            i.Warehouse!.Name,
            i.ItemId,
            i.Item!.Code,
            i.Item!.Name,
            i.Item!.Unit!.Name,
            i.Quantity,
            i.ReservedQuantity,
            i.Quantity - i.ReservedQuantity,
            i.Item!.MinStock
        )).OrderBy(x => x.WarehouseCode).ThenBy(x => x.ItemCode).ToList();

        if (lowStockOnly == true)
            result = result.Where(x => x.AvailableQuantity <= x.MinStock).ToList();

        return result;
    }

    public async Task<decimal> GetTotalStockValueAsync(int? warehouseId = null)
    {
        var q = db.Inventories.AsNoTracking()
            .Include(i => i.Item!)
            .Where(i => i.Item!.IsActive);

        if (warehouseId.HasValue)
            q = q.Where(i => i.WarehouseId == warehouseId);

        return await q.SumAsync(i => i.Quantity * 0); // Need unit cost - placeholder
    }

    public record MovementDto(DateTime Date, string DocType, string DocCode, string ItemCode, string ItemName,
        MovementType Type, decimal QtyChange, decimal QtyAfter, string WarehouseName, string? Note);

    public async Task<List<MovementDto>> GetMovementsAsync(int warehouseId, int itemId, DateTime? from, DateTime? to, int page = 1, int pageSize = 50)
    {
        var q = db.StockMovements.AsNoTracking()
            .Include(m => m.Inventory!).ThenInclude(i => i.Warehouse!)
            .Include(m => m.Inventory!).ThenInclude(i => i.Item!).ThenInclude(it => it.Unit!)
            .Where(m => m.Inventory!.WarehouseId == warehouseId && m.Inventory!.ItemId == itemId)
            .OrderByDescending(m => m.CreatedAt)
            .AsQueryable();

        if (from.HasValue) q = q.Where(m => m.CreatedAt >= from);
        if (to.HasValue) q = q.Where(m => m.CreatedAt <= to);

        return await q.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(m => new MovementDto(
                m.CreatedAt,
                m.DocumentType.ToString(),
                "", // DocCode - need join
                m.Inventory!.Item!.Code,
                m.Inventory!.Item!.Name,
                m.MovementType,
                m.QuantityChange,
                m.QuantityAfter,
                m.Inventory!.Warehouse!.Name,
                m.Note
            )).ToListAsync();
    }

    public record StockCardDto(int ItemId, string ItemCode, string ItemName, string UnitName,
        int WarehouseId, string WarehouseCode, string WarehouseName,
        decimal OpeningQty, decimal InQty, decimal OutQty, decimal AdjustQty, decimal ClosingQty);

    public async Task<List<StockCardDto>> GetStockCardAsync(DateTime from, DateTime to, int? warehouseId = null, int? itemId = null)
    {
        var q = db.Inventories.AsNoTracking()
            .Include(i => i.Warehouse!)
            .Include(i => i.Item!).ThenInclude(it => it.Unit!)
            .Where(i => i.Item!.IsActive);

        if (warehouseId.HasValue) q = q.Where(i => i.WarehouseId == warehouseId);
        if (itemId.HasValue) q = q.Where(i => i.ItemId == itemId);

        var inventories = await q.ToListAsync();
        var itemIds = inventories.Select(i => i.ItemId).Distinct().ToList();
        var warehouseIds = inventories.Select(i => i.WarehouseId).Distinct().ToList();

        var movements = await db.StockMovements.AsNoTracking()
            .Where(m => itemIds.Contains(m.Inventory!.ItemId) && warehouseIds.Contains(m.Inventory!.WarehouseId)
                && m.CreatedAt >= from && m.CreatedAt <= to)
            .Include(m => m.Inventory!).ThenInclude(i => i.Item!)
            .Include(m => m.Inventory!).ThenInclude(i => i.Warehouse!)
            .ToListAsync();

        var result = new List<StockCardDto>();
        foreach (var inv in inventories)
        {
            var itemMovs = movements.Where(m => m.InventoryId == inv.Id).OrderBy(m => m.CreatedAt).ToList();
            var openingQty = inv.Quantity;
            foreach (var m in itemMovs)
            {
                openingQty -= m.QuantityChange;
            }

            decimal inQty = 0, outQty = 0, adjQty = 0;
            foreach (var m in itemMovs)
            {
                if (m.MovementType == MovementType.In) inQty += m.QuantityChange;
                else if (m.MovementType == MovementType.Out) outQty += -m.QuantityChange;
                else adjQty += m.QuantityChange;
            }

            result.Add(new StockCardDto(
                inv.ItemId, inv.Item!.Code, inv.Item!.Name, inv.Item!.Unit!.Name,
                inv.WarehouseId, inv.Warehouse!.Code, inv.Warehouse!.Name,
                openingQty, inQty, outQty, adjQty, inv.Quantity
            ));
        }

        return result;
    }
}