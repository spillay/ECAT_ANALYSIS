using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class ScreeningReportExcelService : IScreeningReportExcelService
    {
        public async Task<byte[]> GenerateScreeningReportExcelAsync(List<ScreeningReportRFQModel> rfqReports)
        {
            if (rfqReports == null)
                throw new ArgumentNullException(nameof(rfqReports));

            using var workbook = new XLWorkbook();

            // Submissions Sheet (matches PDF)
            var sheet = workbook.Worksheets.Add("Screening Submissions");
            sheet.Cell(1, 1).Value = "RFQ Number";
            sheet.Cell(1, 2).Value = "Title";
            sheet.Cell(1, 3).Value = "Closing Date";
            sheet.Cell(1, 4).Value = "No";
            sheet.Cell(1, 5).Value = "Supplier Name";
            sheet.Cell(1, 6).Value = "Submission Date";
            sheet.Cell(1, 7).Value = "Total Amount";
            sheet.Cell(1, 8).Value = "Status";
            sheet.Cell(1, 9).Value = "Comments";

            int row = 2;

            foreach (var rfq in rfqReports ?? Enumerable.Empty<ScreeningReportRFQModel>())
            {
                if (rfq.Submissions != null && rfq.Submissions.Any())
                {
                    int index = 1;
                    foreach (var sub in rfq.Submissions)
                    {
                        sheet.Cell(row, 1).Value = rfq.RfqNumber;
                        sheet.Cell(row, 2).Value = rfq.Title;
                        sheet.Cell(row, 3).Value = rfq.ClosingDate?.ToString("yyyy-MM-dd");
                        sheet.Cell(row, 4).Value = index;
                        sheet.Cell(row, 5).Value = sub.SupplierName;
                        sheet.Cell(row, 6).Value = sub.SubmittedOn?.ToString("yyyy-MM-dd HH:mm");
                        sheet.Cell(row, 7).Value = sub.TotalAmount;
                        sheet.Cell(row, 8).Value = sub.Status;
                        sheet.Cell(row, 9).Value = sub.Comments ?? "";
                        row++;
                        index++;
                    }
                }
                else
                {
                    // Handle RFQs with no submissions
                    sheet.Cell(row, 1).Value = rfq.RfqNumber;
                    sheet.Cell(row, 2).Value = rfq.Title;
                    sheet.Cell(row, 3).Value = rfq.ClosingDate?.ToString("yyyy-MM-dd");
                    sheet.Cell(row, 5).Value = "No submissions";
                    sheet.Cell(row, 7).Value = 0;
                    sheet.Cell(row, 9).Value = "";
                    row++;
                }
            }

            // Optional: Auto-fit columns
            sheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return await Task.FromResult(stream.ToArray());
        }
    }
}
