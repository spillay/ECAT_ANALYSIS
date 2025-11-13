using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class EvaluationReportCsvService : IEvaluationReportCsvService
    {
        /// <summary>
        /// Generates a single CSV file representing all evaluation report sections.
        /// Sections are separated by blank lines and headers.
        /// </summary>
        public async Task<byte[]> GenerateEvaluationReportCsvAsync(ConsolidatedEvaluationReportModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var sb = new StringBuilder();

            // Helper for writing each section
            void WriteSection<T>(string title, string[] headers, IEnumerable<T> items, Func<T, string[]> selector)
            {
                sb.AppendLine(title.ToUpperInvariant());
                sb.AppendLine(string.Join(",", headers));

                foreach (var item in items)
                    sb.AppendLine(string.Join(",", selector(item).Select(EscapeCsv)));

                sb.AppendLine(); // separate sections
            }

            // Administrative
            WriteSection("Administrative Results",
                new[] { "Bid Reference", "Supplier Name", "Administrative Status", "CSD Status", "Comply With Clauses", "Evaluation Date" },
                model.AdministrativeResults,
                r => new[]
                {
                    r.BidReference,
                    r.SupplierName,
                    r.AdministrativeStatus,
                    r.CSDStatus,
                    r.ComplyWithClauses,
                    r.EvaluationDate?.ToString("yyyy-MM-dd") ?? string.Empty
                });

            // Technical
            WriteSection("Technical Results",
                new[] { "Bid Reference", "Supplier Name", "Technical Status", "Evaluation Date" },
                model.TechnicalResults,
                r => new[]
                {
                    r.BidReference,
                    r.SupplierName,
                    r.TechnicalStatus,
                    r.EvaluationDate?.ToString("yyyy-MM-dd") ?? string.Empty
                });

            // Special Conditions
            WriteSection("Special Conditions Results",
                new[] { "Bid Reference", "Supplier Name", "Special Conditions Status", "Rejection Reason", "Evaluation Date" },
                model.SpecialConditionsResults,
                r => new[]
                {
                    r.BidReference,
                    r.SupplierName,
                    r.SpecialConditionsStatus,
                    r.RejectionReason,
                    r.EvaluationDate?.ToString("yyyy-MM-dd") ?? string.Empty
                });

            // Pricing
            // Pricing
            WriteSection("Pricing Results",
                new[] { "Bid Reference", "Supplier Name", "Total Bid Amount", "Pricing Score", "Preferential Goal Score", "Final Score", "Evaluation Date" },
                model.PricingResults,
                r => new[]
                {
                r.BidReference,
                r.SupplierName,
                (r.TotalBidAmount).ToString("F2", CultureInfo.InvariantCulture),
                (r.PricingScore).ToString("F2", CultureInfo.InvariantCulture),
                (r.PreferentialGoalScore ?? 0m).ToString("F2", CultureInfo.InvariantCulture),
                (r.FinalScore ?? 0m).ToString("F2", CultureInfo.InvariantCulture),
                r.EvaluationDate?.ToString("yyyy-MM-dd") ?? string.Empty
                });


            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return await Task.FromResult(bytes);
        }

        /// <summary>
        /// Reads a CSV stream and reconstructs a consolidated evaluation report model.
        /// Expects the file to be structured like the output of GenerateEvaluationReportCsvAsync.
        /// </summary>
        public async Task<ConsolidatedEvaluationReportModel> ReadEvaluationReportCsvAsync(Stream csvStream)
        {
            if (csvStream == null)
                throw new ArgumentNullException(nameof(csvStream));

            using var reader = new StreamReader(csvStream, Encoding.UTF8);
            var model = new ConsolidatedEvaluationReportModel();
            string? currentSection = null;
            string? line;
            bool skipHeader = false;

            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    currentSection = null;
                    continue;
                }

                if (line.EndsWith("Results", StringComparison.OrdinalIgnoreCase))
                {
                    currentSection = line.Trim();
                    skipHeader = true;
                    continue;
                }

                if (skipHeader)
                {
                    skipHeader = false;
                    continue; // skip the column header line
                }

                var cells = ParseCsvLine(line);

                switch (currentSection?.ToLowerInvariant())
                {
                    case "administrative results":
                        model.AdministrativeResults.Add(new AdministrativeEvaluationResultModel
                        {
                            BidReference = cells.ElementAtOrDefault(0),
                            SupplierName = cells.ElementAtOrDefault(1),
                            AdministrativeStatus = cells.ElementAtOrDefault(2),
                            CSDStatus = cells.ElementAtOrDefault(3),
                            ComplyWithClauses = cells.ElementAtOrDefault(4),
                            EvaluationDate = TryParseDate(cells.ElementAtOrDefault(5))
                        });
                        break;

                    case "technical results":
                        model.TechnicalResults.Add(new TechnicalEvaluationResultModel
                        {
                            BidReference = cells.ElementAtOrDefault(0),
                            SupplierName = cells.ElementAtOrDefault(1),
                            TechnicalStatus = cells.ElementAtOrDefault(2),
                            EvaluationDate = TryParseDate(cells.ElementAtOrDefault(3))
                        });
                        break;

                    case "special conditions results":
                        model.SpecialConditionsResults.Add(new SpecialConditionsEvaluationResultModel
                        {
                            BidReference = cells.ElementAtOrDefault(0),
                            SupplierName = cells.ElementAtOrDefault(1),
                            SpecialConditionsStatus = cells.ElementAtOrDefault(2),
                            RejectionReason = cells.ElementAtOrDefault(3),
                            EvaluationDate = TryParseDate(cells.ElementAtOrDefault(4))
                        });
                        break;

                    case "pricing results":
                        model.PricingResults.Add(new PricingEvaluationResultModel
                        {
                            BidReference = cells.ElementAtOrDefault(0),
                            SupplierName = cells.ElementAtOrDefault(1),
                            TotalBidAmount = TryParseDecimal(cells.ElementAtOrDefault(2)),
                            PricingScore = TryParseDecimal(cells.ElementAtOrDefault(3)),
                            PreferentialGoalScore = TryParseDecimal(cells.ElementAtOrDefault(4)),
                            FinalScore = TryParseDecimal(cells.ElementAtOrDefault(5)),
                            EvaluationDate = TryParseDate(cells.ElementAtOrDefault(6))
                        });
                        break;
                }
            }

            return model;
        }

        private static string EscapeCsv(string value)
        {
            if (value == null)
                return string.Empty;

            if (value.Contains('"') || value.Contains(',') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";

            return value;
        }

        private static List<string> ParseCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            foreach (var c in line)
            {
                if (c == '"' && !inQuotes)
                {
                    inQuotes = true;
                    continue;
                }

                if (c == '"' && inQuotes)
                {
                    inQuotes = false;
                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }

            result.Add(sb.ToString());
            return result;
        }

        private static DateTime? TryParseDate(string? s)
        {
            if (DateTime.TryParse(s, out var dt))
                return dt;
            return null;
        }

        private static decimal TryParseDecimal(string? s)
        {
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var val))
                return val;
            return 0m;
        }
    }
}
