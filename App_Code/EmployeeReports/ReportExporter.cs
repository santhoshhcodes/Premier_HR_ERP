using System;
using System.Data;
using System.IO;
using System.Web;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using iTextSharp.text;
using iTextSharp.text.pdf;
using PdfColor = iTextSharp.text.Color;
using PdfFont = iTextSharp.text.Font;

public class ReportExporter
{
    public void ExportToExcel(HttpResponse response, DataTable dt, string reportName, string subtitle, string templatePhysicalPath, int? startRow)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        string safeName = SanitizeFileName(string.IsNullOrEmpty(reportName) ? "Report" : reportName);
        string fileName = safeName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xlsx";

        bool useTemplate = !string.IsNullOrEmpty(templatePhysicalPath) && File.Exists(templatePhysicalPath);
        ExcelPackage package = useTemplate
            ? new ExcelPackage(new FileInfo(templatePhysicalPath))
            : new ExcelPackage();

        using (package)
        {
            ExcelWorksheet ws;
            if (useTemplate && package.Workbook.Worksheets.Count > 0)
            {
                ws = package.Workbook.Worksheets[0];
                int rowIndex = startRow.HasValue && startRow.Value > 0 ? startRow.Value : 2;
                if (dt.Rows.Count > 0)
                {
                    ws.Cells[rowIndex, 1].LoadFromDataTable(dt, false);
                }
            }
            else
            {
                ws = package.Workbook.Worksheets.Add("Report");
                int colCount = dt.Columns.Count;

                if (colCount > 0)
                {
                    ws.Cells[1, 1].Value = reportName;
                    ws.Cells[1, 1, 1, colCount].Merge = true;
                    ws.Cells[1, 1].Style.Font.Bold = true;
                    ws.Cells[1, 1].Style.Font.Size = 14;
                    ws.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    string subText = string.IsNullOrEmpty(subtitle)
                        ? "Generated on: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")
                        : subtitle + "   |   Generated on: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");

                    ws.Cells[2, 1].Value = subText;
                    ws.Cells[2, 1, 2, colCount].Merge = true;
                    ws.Cells[2, 1].Style.Font.Italic = true;
                    ws.Cells[2, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    ws.Cells[4, 1].LoadFromDataTable(dt, true);

                    using (ExcelRange header = ws.Cells[4, 1, 4, colCount])
                    {
                        header.Style.Font.Bold = true;
                        header.Style.Font.Color.SetColor(System.Drawing.Color.White);
                        header.Style.Fill.PatternType = ExcelFillStyle.Solid;
                        header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(47, 111, 237));
                        header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    }

                    int lastRow = 4 + dt.Rows.Count;
                    using (ExcelRange fullRange = ws.Cells[4, 1, lastRow, colCount])
                    {
                        fullRange.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        fullRange.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        fullRange.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        fullRange.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }

                    ws.Cells[ws.Dimension.Address].AutoFitColumns();
                }
            }

            byte[] bytes = package.GetAsByteArray();
            response.Clear();
            response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            response.BinaryWrite(bytes);
            response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }

    public void ExportToPdf(HttpResponse response, DataTable dt, string reportName, string subtitle)
    {
        string safeName = SanitizeFileName(string.IsNullOrEmpty(reportName) ? "Report" : reportName);
        string fileName = safeName + "_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";

        using (MemoryStream ms = new MemoryStream())
        {
            Document doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 24f, 24f);
            PdfWriter.GetInstance(doc, ms);
            doc.Open();

            PdfFont titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 14, new PdfColor(31, 42, 68));
            PdfFont subFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, new PdfColor(100, 110, 125));
            PdfFont headFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8, PdfColor.WHITE);
            PdfFont cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, PdfColor.BLACK);
            PdfFont totalFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8, PdfColor.BLACK);

            Paragraph title = new Paragraph(string.IsNullOrEmpty(reportName) ? "Report" : reportName, titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            title.SpacingAfter = 4f;
            doc.Add(title);

            string subText = string.IsNullOrEmpty(subtitle)
                ? "Generated on: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")
                : subtitle + "   |   Generated on: " + DateTime.Now.ToString("dd/MM/yyyy hh:mm tt");
            Paragraph sub = new Paragraph(subText, subFont);
            sub.Alignment = Element.ALIGN_CENTER;
            sub.SpacingAfter = 10f;
            doc.Add(sub);

            if (dt.Columns.Count == 0)
            {
                doc.Add(new Paragraph("No records found.", cellFont));
            }
            else
            {
                PdfPTable table = new PdfPTable(dt.Columns.Count);
                table.WidthPercentage = 100f;
                table.HeaderRows = 1;

                PdfColor headerBg = new PdfColor(47, 111, 237);
                PdfColor altBg = new PdfColor(246, 248, 252);
                PdfColor borderColor = new PdfColor(210, 218, 228);

                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    PdfPCell hCell = new PdfPCell(new Phrase(dt.Columns[c].ColumnName, headFont));
                    hCell.BackgroundColor = headerBg;
                    hCell.BorderColor = borderColor;
                    hCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    hCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                    hCell.Padding = 5f;
                    table.AddCell(hCell);
                }

                decimal[] columnTotals = new decimal[dt.Columns.Count];
                bool[] hasNumericTotal = new bool[dt.Columns.Count];

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        string val = dt.Rows[r][c] == DBNull.Value ? "" : Convert.ToString(dt.Rows[r][c]);
                        string colName = dt.Columns[c].ColumnName;
                        bool isAmountCol = colName.IndexOf("Pay", StringComparison.OrdinalIgnoreCase) >= 0
                            || colName.IndexOf("Amount", StringComparison.OrdinalIgnoreCase) >= 0
                            || colName.IndexOf("Salary", StringComparison.OrdinalIgnoreCase) >= 0;

                        PdfPCell cell = new PdfPCell(new Phrase(val, cellFont));
                        cell.BorderColor = borderColor;
                        cell.Padding = 4f;
                        if (r % 2 == 1)
                        {
                            cell.BackgroundColor = altBg;
                        }

                        if (isAmountCol)
                        {
                            cell.HorizontalAlignment = Element.ALIGN_RIGHT;
                            decimal num;
                            if (decimal.TryParse(val, out num))
                            {
                                columnTotals[c] += num;
                                hasNumericTotal[c] = true;
                            }
                        }
                        else
                        {
                            cell.HorizontalAlignment = Element.ALIGN_LEFT;
                        }

                        table.AddCell(cell);
                    }
                }

                bool anyTotal = false;
                for (int c = 0; c < hasNumericTotal.Length; c++)
                {
                    if (hasNumericTotal[c]) { anyTotal = true; break; }
                }

                if (anyTotal && dt.Rows.Count > 0)
                {
                    PdfColor totalBg = new PdfColor(232, 240, 254);
                    bool labelPlaced = false;
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        string text = "";
                        int align = Element.ALIGN_LEFT;
                        if (hasNumericTotal[c])
                        {
                            text = columnTotals[c].ToString("N2");
                            align = Element.ALIGN_RIGHT;
                        }
                        else if ((!labelPlaced && c + 1 < dt.Columns.Count && hasNumericTotal[c + 1])
                                 || (!labelPlaced && c == dt.Columns.Count - 1))
                        {
                            text = "TOTAL";
                            align = Element.ALIGN_RIGHT;
                            labelPlaced = true;
                        }

                        PdfPCell tCell = new PdfPCell(new Phrase(text, totalFont));
                        tCell.BackgroundColor = totalBg;
                        tCell.BorderColor = borderColor;
                        tCell.HorizontalAlignment = align;
                        tCell.Padding = 5f;
                        table.AddCell(tCell);
                    }
                }

                doc.Add(table);
            }

            doc.Close();

            byte[] bytes = ms.ToArray();
            response.Clear();
            response.ContentType = "application/pdf";
            response.AddHeader("content-disposition", "attachment; filename=" + fileName);
            response.BinaryWrite(bytes);
            response.Flush();
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }

    private string SanitizeFileName(string name)
    {
        foreach (char c in Path.GetInvalidFileNameChars())
        {
            name = name.Replace(c, '_');
        }
        return name.Replace(' ', '_');
    }
}
