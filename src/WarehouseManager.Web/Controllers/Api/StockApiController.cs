// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W5-01 – phiếu xuất nhiều dòng, API tồn khả dụng theo kho (tuần 5, nhánh feature/tuan-xuat)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WarehouseManager.Services;

namespace WarehouseManager.Web.Controllers.Api;

[ApiController]
[Route("api/stock")]
[Authorize]
public class StockApiController(StockQueryService stockQueryService) : ControllerBase
{

    /// <summary>Tồn khả dụng của một mặt hàng trong một kho (dùng cho form phiếu xuất).</summary>
    [HttpGet("available")]
    public async Task<IActionResult> Available(int warehouseId, int itemId)
    {
        if (warehouseId <= 0 || itemId <= 0)
        {
            return BadRequest(new { message = "Thiếu warehouseId hoặc itemId." });
        }
        var qty = await stockQueryService.AvailableAsync(warehouseId, itemId);
        return Ok(new { warehouseId, itemId, available = qty });
    }

    /// <summary>Tồn của cả kho, phục vụ ô tìm nhanh trên màn hình tồn.</summary>
    [HttpGet("by-warehouse/{warehouseId:int}")]
    public async Task<IActionResult> ByWarehouse(int warehouseId)
    {
        var rows = await stockQueryService.ByWarehouseAsync(warehouseId);
        return Ok(rows);
    }
}
