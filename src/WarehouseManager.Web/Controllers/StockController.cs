// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-02/W5-03 – IssueService kiểm tra tồn toàn phiếu, màn hình tồn – lịch sử (tuần 5, nhánh feature/tuan-xuat-tong)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseManager.Services;
using WarehouseManager.Web.Data;

namespace WarehouseManager.Web.Controllers;

[Authorize]
public class StockController(StockQueryService stockQueryService, AppDbContext context) : Controller
{

    public async Task<IActionResult> Index(int? warehouseId, string? q)
    {
        ViewBag.WarehouseId = new SelectList(await context.Warehouses.Where(w => w.IsActive)
            .OrderBy(w => w.Code).ToListAsync(), "Id", "Name", warehouseId);
        ViewBag.Query = q;
        var rows = await stockQueryService.ByWarehouseAsync(warehouseId, q);
        return View(rows);
    }

    public async Task<IActionResult> History(int warehouseId, int itemId,
        DateTime? from, DateTime? to)
    {
        var item = await context.Items.Include(i => i.Unit).FirstOrDefaultAsync(i => i.Id == itemId);
        if (item is null)
        {
            return NotFound();
        }
        ViewBag.Item = item;
        ViewBag.Warehouse = await context.Warehouses.FindAsync(warehouseId);
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");
        return View(await stockQueryService.HistoryAsync(warehouseId, itemId, from, to));
    }
}
