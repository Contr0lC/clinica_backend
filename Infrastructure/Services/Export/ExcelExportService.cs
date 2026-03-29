using OfficeOpenXml;
using System.Drawing;
using OfficeOpenXml.Style;

namespace Infrastructure.Export
{
    public class ExcelExportService : IExcelExportService
    {
        public ExcelExportService()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public Task<byte[]> ExportAsync(string sheetName, string[] headers, IEnumerable<object?[]> rows)
        {
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add(sheetName);

            var headerColor = Color.FromArgb(37, 66, 184);
            for (var col = 0; col < headers.Length; col++)
            {
                var cell = sheet.Cells[1, col + 1];
                cell.Value = headers[col];
                cell.Style.Font.Bold = true;
                cell.Style.Font.Color.SetColor(Color.White);
                cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                cell.Style.Fill.BackgroundColor.SetColor(headerColor);
            }

            var rowIndex = 2;
            foreach (var row in rows)
            {
                for (var col = 0; col < row.Length && col < headers.Length; col++)
                    sheet.Cells[rowIndex, col + 1].Value = row[col];
                rowIndex++;
            }

            var lastRow = rowIndex > 2 ? rowIndex - 1 : 1;
            var lastCol = headers.Length;
            var dataRange = sheet.Cells[1, 1, lastRow, lastCol];

            dataRange.AutoFitColumns();

            dataRange.AutoFilter = true;

            for (var r = 1; r <= lastRow; r++)
            {
                for (var c = 1; c <= lastCol; c++)
                {
                    var cell = sheet.Cells[r, c];
                    cell.Style.Border.Top.Style     = ExcelBorderStyle.Thin;
                    cell.Style.Border.Bottom.Style  = ExcelBorderStyle.Thin;
                    cell.Style.Border.Left.Style    = ExcelBorderStyle.Thin;
                    cell.Style.Border.Right.Style   = ExcelBorderStyle.Thin;
                }
            }

            return Task.FromResult(package.GetAsByteArray());
        }
    }
}
