using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class EvaluationReportExcelService : IEvaluationReportExcelService
    {
        /// <summary>
        /// Generates an Excel file specifically for evaluation reports
        /// </summary>
        public async Task<byte[]> GenerateEvaluationReportExcelAsync(ConsolidatedEvaluationReportModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            using var workbook = new XLWorkbook();

            // Administrative Results Sheet
            var adminSheet = workbook.Worksheets.Add("Administrative");
            adminSheet.Cell(1, 1).Value = "Bid Reference";
            adminSheet.Cell(1, 2).Value = "Supplier Name";
            adminSheet.Cell(1, 3).Value = "Administrative Status";
            adminSheet.Cell(1, 4).Value = "CSD Status";
            adminSheet.Cell(1, 5).Value = "Comply With Clauses";
            adminSheet.Cell(1, 6).Value = "Evaluation Date";

            int row = 2;
            foreach (var result in model.AdministrativeResults)
            {
                adminSheet.Cell(row, 1).Value = result.BidReference;
                adminSheet.Cell(row, 2).Value = result.SupplierName;
                adminSheet.Cell(row, 3).Value = result.AdministrativeStatus;
                adminSheet.Cell(row, 4).Value = result.CSDStatus;
                adminSheet.Cell(row, 5).Value = result.ComplyWithClauses;
                adminSheet.Cell(row, 6).Value = result.EvaluationDate?.ToString("yyyy-MM-dd");
                row++;
            }

            // Technical Results Sheet
            var techSheet = workbook.Worksheets.Add("Technical");
            techSheet.Cell(1, 1).Value = "Bid Reference";
            techSheet.Cell(1, 2).Value = "Supplier Name";
            techSheet.Cell(1, 3).Value = "Technical Status";
            techSheet.Cell(1, 4).Value = "Evaluation Date";

            row = 2;
            foreach (var result in model.TechnicalResults)
            {
                techSheet.Cell(row, 1).Value = result.BidReference;
                techSheet.Cell(row, 2).Value = result.SupplierName;
                techSheet.Cell(row, 3).Value = result.TechnicalStatus;
                techSheet.Cell(row, 4).Value = result.EvaluationDate?.ToString("yyyy-MM-dd");
                row++;
            }

            // Special Conditions Results Sheet
            var scSheet = workbook.Worksheets.Add("Special Conditions");
            scSheet.Cell(1, 1).Value = "Bid Reference";
            scSheet.Cell(1, 2).Value = "Supplier Name";
            scSheet.Cell(1, 3).Value = "Special Conditions Status";
            scSheet.Cell(1, 4).Value = "Rejection Reason";
            scSheet.Cell(1, 5).Value = "Evaluation Date";

            row = 2;
            foreach (var result in model.SpecialConditionsResults)
            {
                scSheet.Cell(row, 1).Value = result.BidReference;
                scSheet.Cell(row, 2).Value = result.SupplierName;
                scSheet.Cell(row, 3).Value = result.SpecialConditionsStatus;
                scSheet.Cell(row, 4).Value = result.RejectionReason;
                scSheet.Cell(row, 5).Value = result.EvaluationDate?.ToString("yyyy-MM-dd");
                row++;
            }

            // Pricing Results Sheet
            var pricingSheet = workbook.Worksheets.Add("Pricing");
            pricingSheet.Cell(1, 1).Value = "Bid Reference";
            pricingSheet.Cell(1, 2).Value = "Supplier Name";
            pricingSheet.Cell(1, 3).Value = "Total Bid Amount";
            pricingSheet.Cell(1, 4).Value = "Pricing Score";
            pricingSheet.Cell(1, 5).Value = "Preferential Goal Score";
            pricingSheet.Cell(1, 6).Value = "Final Score";
            pricingSheet.Cell(1, 7).Value = "Evaluation Date";

            row = 2;
            foreach (var result in model.PricingResults)
            {
                pricingSheet.Cell(row, 1).Value = result.BidReference;
                pricingSheet.Cell(row, 2).Value = result.SupplierName;
                pricingSheet.Cell(row, 3).Value = (double)result.TotalBidAmount; // double required by XLCell
                pricingSheet.Cell(row, 4).Value = (double)result.PricingScore;
                pricingSheet.Cell(row, 5).Value = (double)result.PreferentialGoalScore;
                pricingSheet.Cell(row, 6).Value = (double)result.FinalScore;
                pricingSheet.Cell(row, 7).Value = result.EvaluationDate?.ToString("yyyy-MM-dd");
                row++;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return await Task.FromResult(stream.ToArray());
        }

        /// <summary>
        /// Reads an evaluation report Excel file into a consolidated report model
        /// Fully reconstructs all sheets.
        /// </summary>
        public async Task<ConsolidatedEvaluationReportModel> ReadEvaluationReportExcelAsync(Stream excelStream)
        {
            if (excelStream == null)
                throw new ArgumentNullException(nameof(excelStream));

            var model = new ConsolidatedEvaluationReportModel();

            using var workbook = new XLWorkbook(excelStream);

            // Helper to safely parse dates
            DateTime? ParseDate(IXLCell cell)
            {
                if (cell.IsEmpty())
                    return null;
                if (DateTime.TryParse(cell.GetString(), out var dt))
                    return dt;
                return null;
            }

            // Administrative Results
            if (workbook.TryGetWorksheet("Administrative", out var adminSheet))
            {
                foreach (var row in adminSheet.RowsUsed().Skip(1))
                {
                    model.AdministrativeResults.Add(new AdministrativeEvaluationResultModel
                    {
                        BidReference = row.Cell(1).GetString(),
                        SupplierName = row.Cell(2).GetString(),
                        AdministrativeStatus = row.Cell(3).GetString(),
                        CSDStatus = row.Cell(4).GetString(),
                        ComplyWithClauses = row.Cell(5).GetString(),
                        EvaluationDate = ParseDate(row.Cell(6))
                    });
                }
            }

            // Technical Results
            if (workbook.TryGetWorksheet("Technical", out var techSheet))
            {
                foreach (var row in techSheet.RowsUsed().Skip(1))
                {
                    model.TechnicalResults.Add(new TechnicalEvaluationResultModel
                    {
                        BidReference = row.Cell(1).GetString(),
                        SupplierName = row.Cell(2).GetString(),
                        TechnicalStatus = row.Cell(3).GetString(),
                        EvaluationDate = ParseDate(row.Cell(4))
                    });
                }
            }

            // Special Conditions Results
            if (workbook.TryGetWorksheet("Special Conditions", out var scSheet))
            {
                foreach (var row in scSheet.RowsUsed().Skip(1))
                {
                    model.SpecialConditionsResults.Add(new SpecialConditionsEvaluationResultModel
                    {
                        BidReference = row.Cell(1).GetString(),
                        SupplierName = row.Cell(2).GetString(),
                        SpecialConditionsStatus = row.Cell(3).GetString(),
                        RejectionReason = row.Cell(4).GetString(),
                        EvaluationDate = ParseDate(row.Cell(5))
                    });
                }
            }

            // Pricing Results
            if (workbook.TryGetWorksheet("Pricing", out var pricingSheet))
            {
                foreach (var row in pricingSheet.RowsUsed().Skip(1))
                {
                    model.PricingResults.Add(new PricingEvaluationResultModel
                    {
                        BidReference = row.Cell(1).GetString(),
                        SupplierName = row.Cell(2).GetString(),
                        TotalBidAmount = (decimal)row.Cell(3).GetDouble(), // cast double → decimal
                        PricingScore = (decimal)row.Cell(4).GetDouble(),
                        PreferentialGoalScore = (decimal)row.Cell(5).GetDouble(),
                        FinalScore = (decimal)row.Cell(6).GetDouble(),
                        EvaluationDate = ParseDate(row.Cell(7))
                    });
                }
            }

            return await Task.FromResult(model);
        }
    }
}
