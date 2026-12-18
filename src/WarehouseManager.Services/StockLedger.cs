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

/// <summary>
/// Cổng duy nhất ghi tồn. Mỗi lần cộng/trừ đều tạo một dòng StockMovements
/// cùng thời điểm, nhờ vậy tồn hiện tại và lịch sử không bao giờ lệch nhau.
/// </summary>
public class StockLedger(AppDbContext context)
{

    public async Task<Inventory> GetOrCreateAsync(int warehouseId, int itemId)
    {
        var row = await context.Inventories
            .FirstOrDefaultAsync(i => i.WarehouseId == warehouseId && i.ItemId == itemId);
        if (row is null)
        {
            row = new Inventory { WarehouseId = warehouseId, ItemId = itemId, Quantity = 0 };
            context.Inventories.Add(row);
            await context.SaveChangesAsync();
        }
        return row;
    }

    public async Task<decimal> AvailableAsync(int warehouseId, int itemId) =>
        await context.Inventories
            .Where(i => i.WarehouseId == warehouseId && i.ItemId == itemId)
            .Select(i => (decimal?)i.Quantity).FirstOrDefaultAsync() ?? 0m;

    public async Task ApplyInAsync(int warehouseId, int itemId, decimal quantity,
        int documentId, string documentCode, int userId)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var row = await GetOrCreateAsync(warehouseId, itemId);
        row.Quantity += quantity;
        context.StockMovements.Add(new StockMovement
        {
            WarehouseId = warehouseId,
            ItemId = itemId,
            MovementType = MovementType.In,
            DocumentType = DocumentType.Receipt,
            DocumentId = documentId,
            DocumentCode = documentCode,
            Quantity = quantity,
            BalanceAfter = row.Quantity,
            UserId = userId,
            OccurredAt = DateTime.UtcNow,
        });
    }

    public async Task ApplyOutAsync(int warehouseId, int itemId, decimal quantity,
        int documentId, string documentCode, int userId)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        var row = await GetOrCreateAsync(warehouseId, itemId);
        if (row.Quantity < quantity)
        {
            throw new BusinessRuleException(
                $"Mặt hàng #{itemId} chỉ còn {row.Quantity:0.###}, không đủ {quantity:0.###}.");
        }
        row.Quantity -= quantity;
        context.StockMovements.Add(new StockMovement
        {
            WarehouseId = warehouseId,
            ItemId = itemId,
            MovementType = MovementType.Out,
            DocumentType = DocumentType.Issue,
            DocumentId = documentId,
            DocumentCode = documentCode,
            Quantity = quantity,
            BalanceAfter = row.Quantity,
            UserId = userId,
            OccurredAt = DateTime.UtcNow,
        });
    }

    public async Task ApplyAdjustAsync(int warehouseId, int itemId, decimal actualQty,
        int documentId, string documentCode, int userId)
    {
        var row = await GetOrCreateAsync(warehouseId, itemId);
        var diff = actualQty - row.Quantity;
        if (diff == 0)
        {
            return;
        }
        row.Quantity = actualQty;
        context.StockMovements.Add(new StockMovement
        {
            WarehouseId = warehouseId,
            ItemId = itemId,
            MovementType = MovementType.Adjust,
            DocumentType = DocumentType.Stocktake,
            DocumentId = documentId,
            DocumentCode = documentCode,
            Quantity = diff,
            BalanceAfter = row.Quantity,
            UserId = userId,
            OccurredAt = DateTime.UtcNow,
        });
    }
}
