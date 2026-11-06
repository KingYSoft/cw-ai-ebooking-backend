using Facade;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using SjcEBooking.Application.Pdf.Internal;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Booking
{
    public class ExcelOcrPdfConverter : Abp.Dependency.ITransientDependency
    {
        private readonly PdfGenerator _pdfGenerator;

        public ExcelOcrPdfConverter(PdfGenerator pdfGenerator)
        {
            _pdfGenerator = pdfGenerator;
        }

        public async Task<byte[]> ConvertAsync(string fileName, byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length == 0)
            {
                throw new AppException("Missing file.");
            }

            var workbook = OpenWorkbook(fileName, fileBytes);
            try
            {
                var html = BuildHtml(workbook);
                var outputPath = Path.Combine(Path.GetTempPath(), $"ebooking-ocr-{Guid.NewGuid():N}.pdf");
                try
                {
                    await _pdfGenerator.GenerateAsync(html, outputPath);
                    return await File.ReadAllBytesAsync(outputPath);
                }
                finally
                {
                    if (File.Exists(outputPath))
                    {
                        File.Delete(outputPath);
                    }
                }
            }
            finally
            {
                workbook.Close();
            }
        }

        private static IWorkbook OpenWorkbook(string fileName, byte[] fileBytes)
        {
            using var stream = new MemoryStream(fileBytes, writable: false);
            return string.Equals(Path.GetExtension(fileName), ".xls", StringComparison.OrdinalIgnoreCase)
                ? new HSSFWorkbook(stream)
                : new XSSFWorkbook(stream);
        }

        private static string BuildHtml(IWorkbook workbook)
        {
            var html = new StringBuilder();
            html.Append("<!doctype html><html><head><meta charset=\"utf-8\"><style>");
            html.Append("@page{size:A4 landscape;margin:8mm}body{font-family:Arial,'Microsoft YaHei',sans-serif;font-size:9pt;color:#111}h1{font-size:14pt;margin:0 0 8px}section{page-break-after:always}section:last-child{page-break-after:auto}table{border-collapse:collapse;width:100%;table-layout:fixed}td{border:1px solid #777;padding:3px;vertical-align:top;white-space:pre-wrap;overflow-wrap:anywhere}tr{page-break-inside:avoid}");
            html.Append("</style></head><body>");

            for (var sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
            {
                var sheet = workbook.GetSheetAt(sheetIndex);
                html.Append("<section><h1>");
                html.Append(WebUtility.HtmlEncode(sheet.SheetName));
                html.Append("</h1><table>");

                var firstRow = sheet.FirstRowNum;
                var lastRow = sheet.LastRowNum;
                var maxCell = 0;
                for (var rowIndex = firstRow; rowIndex <= lastRow; rowIndex++)
                {
                    var row = sheet.GetRow(rowIndex);
                    if (row != null && row.LastCellNum > maxCell)
                    {
                        maxCell = row.LastCellNum;
                    }
                }

                for (var rowIndex = firstRow; rowIndex <= lastRow; rowIndex++)
                {
                    var row = sheet.GetRow(rowIndex);
                    if (row == null)
                    {
                        continue;
                    }

                    html.Append("<tr>");
                    for (var cellIndex = 0; cellIndex < maxCell; cellIndex++)
                    {
                        var cell = row.GetCell(cellIndex);
                        html.Append("<td>");
                        if (cell != null)
                        {
                            html.Append(WebUtility.HtmlEncode(cell.ToString()));
                        }
                        html.Append("</td>");
                    }
                    html.Append("</tr>");
                }

                html.Append("</table></section>");
            }

            html.Append("</body></html>");
            return html.ToString();
        }
    }
}
