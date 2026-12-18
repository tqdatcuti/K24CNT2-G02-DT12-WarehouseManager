// ============================================================
// Người thực hiện: Tống Quang Đạt – MSSV 2410900022
// Công việc: W6-01/W6-02/W6-04 – kiểm kê, ba báo cáo nhập – xuất – tồn, xuất Excel (tuần 6, nhánh feature/tuan-kiem-ke-bao-cao)
// Đề tài DT12 WarehouseManager – Nhóm 02 – K24CNT2
// ============================================================

using ClosedXML.Excel;

namespace WarehouseManager.Services;

/// <summary>Xuất báo cáo ra Excel bằng ClosedXML, mỗi báo cáo một sheet.</summary>
public class ExcelExporter
{
    public byte[] ExportReceipts(IReadOnlyList<ReceiptReportRow> rows, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Nhap");
        ws.Cell(1, 1).Value = "BÁO CÁO NHẬP KHO";
        ws.Range(1, 1, 1, 7).Merge().Style.Font.SetBold().Font.SetFontSize(14);
        ws.Cell(2, 1).Value = $"Từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}";
        ws.Range(2, 1, 2, 7).Merge().Style.Font.SetItalic();

        string[] headers = { "Số phiếu", "Ngày", "Kho", "Nhà cung cấp", "Số dòng", "Số lượng", "Thành tiền" };
        for (var c = 0; c < headers.Length; c++)
        {
            ws.Cell(4, c + 1).Value = headers[c];
        }
        ws.Range(4, 1, 4, headers.Length).Style.Font.SetBold()
            .Fill.SetBackgroundColor(XLColor.FromHtml("#1F3864"))
            .Font.SetFontColor(XLColor.White);

        var r = 5;
        foreach (var row in rows)
        {
            ws.Cell(r, 1).Value = row.Code;
            ws.Cell(r, 2).Value = row.Date;
            ws.Cell(r, 3).Value = row.Warehouse;
            ws.Cell(r, 4).Value = row.Partner ?? "";
            ws.Cell(r, 5).Value = row.LineCount;
            ws.Cell(r, 6).Value = row.TotalQuantity;
            ws.Cell(r, 7).Value = row.TotalAmount;
            r++;
        }
        ws.Cell(r, 6).Value = rows.Sum(x => x.TotalQuantity);
        ws.Cell(r, 7).Value = rows.Sum(x => x.TotalAmount);
        ws.Range(r, 1, r, 7).Style.Font.SetBold();
        ws.Columns().AdjustToContents();
        ws.Column(2).Style.DateFormat.Format = "dd/MM/yyyy";
        ws.Column(7).Style.NumberFormat.Format = "#,##0";

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    public byte[] ExportIssues(IReadOnlyList<IssueReportRow> rows, DateTime from, DateTime to)
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Xuat");
        ws.Cell(1, 1).Value = "BÁO CÁO XUẤT KHO";
        ws.Range(1, 1, 1, 6).Merge().Style.Font.SetBold().Font.SetFontSize(14);
        ws.Cell(2, 1).Value = $"Từ {from:dd/MM/yyyy} đến {to:dd/MM/yyyy}";

        string[] headers = { "Số phiếu", "Ngày", "Kho", "Người nhận", "Số dòng", "Số lượng" };
        for (var c = 0; c < headers.Length; c++)
        {
            ws.Cell(4, c + 1).Value = headers[c];
        }
        ws.Range(4, 1, 4, headers.Length).Style.Font.SetBold();

        var r = 5;
        foreach (var row in rows)
        {
            ws.Cell(r, 1).Value = row.Code;
            ws.Cell(r, 2).Value = row.Date;
            ws.Cell(r, 3).Value = row.Warehouse;
            ws.Cell(r, 4).Value = row.Recipient;
            ws.Cell(r, 5).Value = row.LineCount;
            ws.Cell(r, 6).Value = row.TotalQuantity;
            r++;
        }
        ws.Columns().AdjustToContents();
        ws.Column(2).Style.DateFormat.Format = "dd/MM/yyyy";

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
