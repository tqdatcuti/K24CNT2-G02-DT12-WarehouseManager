// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.EntityFrameworkCore;
using WarehouseManager.Data;
using WarehouseManager.Models;

namespace WarehouseManager.Services;

public class StockLedger(WarehouseDbContext db)
{
    public async Task<Inventory> GetOrCreateInventory(int warehouseId, int itemId)
    {
        var inv = await db.Inventories
            .FirstOrDefaultAsync(i => i.WarehouseId == warehouseId && i.ItemId == itemId);

        if (inv is null)
        {
            inv = new Inventory { WarehouseId = warehouseId, ItemId = itemId, Quantity = 0, ReservedQuantity = 0 };
            db.Inventories.Add(inv);
            await db.SaveChangesAsync();
        }
        return inv;
    }

    public Task AddMovement(Inventory inv, MovementType type, DocumentType docType, int docId, int? docLineId, decimal qtyChange, int userId, string? note = null)
    {
        var before = inv.Quantity;
        inv.Quantity += qtyChange;
        if (inv.Quantity < 0) throw new InvalidOperationException($"Tồn kho mặt hàng {inv.ItemId} tại kho {inv.WarehouseId} không thể âm.");

        var mv = new StockMovement
        {
            InventoryId = inv.Id,
            MovementType = type,
            DocumentType = docType,
            DocumentId = docId,
            DocumentLineId = docLineId,
            QuantityChange = qtyChange,
            QuantityBefore = before,
            QuantityAfter = inv.Quantity,
            CreatedBy = userId,
            Note = note
        };
        db.StockMovements.Add(mv);
        return Task.CompletedTask;
    }

    public async Task<bool> HasAvailableQuantity(int warehouseId, int itemId, decimal needed)
    {
        var inv = await db.Inventories
            .FirstOrDefaultAsync(i => i.WarehouseId == warehouseId && i.ItemId == itemId);
        return inv != null && inv.AvailableQuantity >= needed;
    }
}