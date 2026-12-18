// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using ClosedXML.Excel;
using WarehouseManager.Services;

namespace WarehouseManager.Services;

public class ExcelExporter
{
    private static string GetColumnLetter(int columnNumber)
    {
        string columnLetter = "";
        while (columnNumber > 0)
        {
            int modulo = (columnNumber - 1) % 26;
            columnLetter = Convert.ToChar('A' + modulo) + columnLetter;
            columnNumber = (columnNumber - modulo) / 26;
        }
        return columnLetter;
    }

    public byte[] ExportInventoryReport(IEnumerable<ReportService.InventoryReportRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Báo cáo Nhập - Xuất - Tồn");

        // Title
        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 10).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 10).Merge();

        // Headers
        var headers = new[] { "Mã kho", "Tên kho", "Mã hàng", "Tên hàng", "ĐVT",
            "Đầu kỳ", "Nhập trong kỳ", "Xuất trong kỳ", "Điều chỉnh", "Cuối kỳ" };

        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        // Data
        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.WarehouseCode;
            ws.Cell(row, 2).Value = r.WarehouseName;
            ws.Cell(row, 3).Value = r.ItemCode;
            ws.Cell(row, 4).Value = r.ItemName;
            ws.Cell(row, 5).Value = r.UnitName;
            ws.Cell(row, 6).Value = r.OpeningQty;
            ws.Cell(row, 7).Value = r.InQty;
            ws.Cell(row, 8).Value = r.OutQty;
            ws.Cell(row, 9).Value = r.AdjustQty;
            ws.Cell(row, 10).Value = r.ClosingQty;

            for (int i = 1; i <= 10; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(row, i).Style.Alignment.Horizontal = i >= 6 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Left;
            }
            row++;
        }

        // Totals
        ws.Cell(row, 1).Value = "TỔNG CỘNG";
        ws.Range(row, 1, row, 5).Merge();
        ws.Cell(row, 1).Style.Font.Bold = true;
        ws.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        for (int i = 6; i <= 10; i++)
        {
            string colLetter = GetColumnLetter(i);
            ws.Cell(row, i).FormulaA1 = $"=SUM({colLetter}{headerRow + 1}:{colLetter}{row - 1})";
            ws.Cell(row, i).Style.Font.Bold = true;
            ws.Cell(row, i).Style.NumberFormat.Format = "#,##0.###";
        }

        ws.Columns().AdjustToContents();
        ws.Column(2).Width = Math.Max(ws.Column(2).Width, 30);
        ws.Column(4).Width = Math.Max(ws.Column(4).Width, 40);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportReceiptSummary(IEnumerable<ReportService.ReceiptSummaryRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Báo cáo Phiếu nhập");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 7).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 7).Merge();

        var headers = new[] { "Mã phiếu", "Ngày", "Kho", "Đối tác", "Trạng thái", "Số dòng", "Tổng SL" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.Code;
            ws.Cell(row, 2).Value = r.Date.ToString("dd/MM/yyyy");
            ws.Cell(row, 3).Value = r.Warehouse;
            ws.Cell(row, 4).Value = r.Partner;
            ws.Cell(row, 5).Value = r.Status.ToString();
            ws.Cell(row, 6).Value = r.LineCount;
            ws.Cell(row, 7).Value = r.TotalQty;

            for (int i = 1; i <= 7; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportIssueSummary(IEnumerable<ReportService.IssueSummaryRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Báo cáo Phiếu xuất");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 7).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 7).Merge();

        var headers = new[] { "Mã phiếu", "Ngày", "Kho", "Đối tác", "Trạng thái", "Số dòng", "Tổng SL" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.Code;
            ws.Cell(row, 2).Value = r.Date.ToString("dd/MM/yyyy");
            ws.Cell(row, 3).Value = r.Warehouse;
            ws.Cell(row, 4).Value = r.Partner;
            ws.Cell(row, 5).Value = r.Status.ToString();
            ws.Cell(row, 6).Value = r.LineCount;
            ws.Cell(row, 7).Value = r.TotalQty;

            for (int i = 1; i <= 7; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportTransferSummary(IEnumerable<ReportService.TransferSummaryRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Báo cáo Điều chuyển");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 7).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 7).Merge();

        var headers = new[] { "Mã phiếu", "Ngày", "Kho nguồn", "Kho đích", "Trạng thái", "Số dòng", "Tổng SL" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.Code;
            ws.Cell(row, 2).Value = r.Date.ToString("dd/MM/yyyy");
            ws.Cell(row, 3).Value = r.FromWarehouse;
            ws.Cell(row, 4).Value = r.ToWarehouse;
            ws.Cell(row, 5).Value = r.Status.ToString();
            ws.Cell(row, 6).Value = r.LineCount;
            ws.Cell(row, 7).Value = r.TotalQty;

            for (int i = 1; i <= 7; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportStocktakeSummary(IEnumerable<ReportService.StocktakeSummaryRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Báo cáo Kiểm kê");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 6).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 6).Merge();

        var headers = new[] { "Mã phiếu", "Ngày", "Kho", "Trạng thái", "Số dòng", "Số chênh lệch" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.Code;
            ws.Cell(row, 2).Value = r.Date.ToString("dd/MM/yyyy");
            ws.Cell(row, 3).Value = r.Warehouse;
            ws.Cell(row, 4).Value = r.Status.ToString();
            ws.Cell(row, 5).Value = r.LineCount;
            ws.Cell(row, 6).Value = r.DiffCount;

            for (int i = 1; i <= 6; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportTopItems(IEnumerable<ReportService.TopItemRow> data, string title, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Top mặt hàng biến động");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 6).Merge();

        ws.Cell(2, 1).Value = $"Từ ngày: {from:dd/MM/yyyy}  Đến ngày: {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 6).Merge();

        var headers = new[] { "Mã hàng", "Tên hàng", "ĐVT", "Tổng nhập", "Tổng xuất", "Biến động ròng" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#2563eb");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.ItemCode;
            ws.Cell(row, 2).Value = r.ItemName;
            ws.Cell(row, 3).Value = r.UnitName;
            ws.Cell(row, 4).Value = r.TotalIn;
            ws.Cell(row, 5).Value = r.TotalOut;
            ws.Cell(row, 6).Value = r.NetChange;

            for (int i = 1; i <= 6; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(row, i).Style.Alignment.Horizontal = i >= 4 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Left;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportLowStock(IEnumerable<ReportService.LowStockRow> data, string title)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Cảnh báo tồn kho thấp");

        ws.Cell(1, 1).Value = title;
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Range(1, 1, 1, 8).Merge();

        ws.Cell(2, 1).Value = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        ws.Range(2, 1, 2, 8).Merge();

        var headers = new[] { "Mã kho", "Tên kho", "Mã hàng", "Tên hàng", "ĐVT", "Tồn khả dụng", "Tối thiểu", "Thiếu" };
        var headerRow = 4;
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(headerRow, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#ef4444");
            cell.Style.Font.FontColor = XLColor.White;
            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
        }

        int row = headerRow + 1;
        foreach (var r in data)
        {
            ws.Cell(row, 1).Value = r.WarehouseCode;
            ws.Cell(row, 2).Value = r.WarehouseName;
            ws.Cell(row, 3).Value = r.ItemCode;
            ws.Cell(row, 4).Value = r.ItemName;
            ws.Cell(row, 5).Value = r.UnitName;
            ws.Cell(row, 6).Value = r.Quantity;
            ws.Cell(row, 7).Value = r.MinStock;
            ws.Cell(row, 8).Value = r.Shortage;

            for (int i = 1; i <= 8; i++)
            {
                ws.Cell(row, i).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                ws.Cell(row, i).Style.Alignment.Horizontal = i >= 6 ? XLAlignmentHorizontalValues.Right : XLAlignmentHorizontalValues.Left;
            }
            row++;
        }

        ws.Columns().AdjustToContents();
        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}