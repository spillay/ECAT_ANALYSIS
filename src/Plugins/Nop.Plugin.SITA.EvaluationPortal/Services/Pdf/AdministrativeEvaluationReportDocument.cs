using System;
using System.Linq;
using DocumentFormat.OpenXml.Bibliography;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Administrative Evaluation Report Document
    /// </summary>
    public partial class AdministrativeEvaluationReportDocument : BaseEvaluationReportDocument
    {
        #region Ctor

        public AdministrativeEvaluationReportDocument(
            ConsolidatedEvaluationReportSource reportSource,
            ILocalizationService localizationService)
            : base(reportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        protected override string GetReportTitle() => "Administrative Evaluation  Report";

        protected override void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Executive Summary
                column.Item().Element(ComposeExecutiveSummary);

                column.Item().PaddingVertical(10);

                // Administrative Section
                column.Item().Element(ComposeAdministrativeEvaluationSection);
            });
        }

        /// <summary>
        /// Compose executive summary
        /// </summary>
        private void ComposeExecutiveSummary(IContainer container)
        {
            var model = Source.ConsolidatedReportModel;

            container.Column(column =>
            {
                column.Item()
                      .Text("Executive Summary")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Department: {model.Department ?? "N/A"}").FontSize(10);
                    row.RelativeItem().Text($"Closing Date: {model.ClosingDate:dd MMM yyyy}").FontSize(10);
                });

                column.Item().PaddingVertical(5);

                var qualifiedCount = model.AdministrativeResults?.Count(r => r.AdministrativeStatus?.ToLower() == "qualified") ?? 0;
                var disqualifiedCount = model.AdministrativeResults?.Count(r => r.AdministrativeStatus?.ToLower() == "disqualified") ?? 0;

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Total Bids: {model.TotalBidsReceived}").FontSize(10);
                    row.RelativeItem().Text($"Qualified: {qualifiedCount}").FontSize(10);
                });

                column.Item().PaddingVertical(5);

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Disqualified: {disqualifiedCount}").FontSize(10);
                    row.RelativeItem().Text($"Evaluation Date: {model.EvaluationStartDate:dd MMM yyyy}").FontSize(10);
                });
            });
        }

        /// <summary>
        /// Compose administrative evaluation section
        /// </summary>
        private void ComposeAdministrativeEvaluationSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("1. Administrative Evaluation ")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                if (Source.ConsolidatedReportModel.AdministrativeResults?.Any() == true)
                {
                    // Create the administrative evaluation table
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2); // Bid Reference
                            columns.RelativeColumn(2); // Supplier
                            columns.RelativeColumn(1.5f); // Amount
                            columns.RelativeColumn(1.5f); // Submitted on
                            //columns.RelativeColumn(1.5f); // CSD Status
                            //columns.RelativeColumn(1.8f); // Clauses Status
                            columns.RelativeColumn(1.2f); // Status
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Bid Reference")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Supplier")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Amount")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Submitted on")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("CSD Status")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Clauses Status")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Status")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);
                        });

                        // Table Rows
                        foreach (var adminResult in Source.ConsolidatedReportModel.AdministrativeResults)
                        {
                            // Determine row background color based on status
                            var rowBackground = adminResult.AdministrativeStatus?.ToLower() == "qualified" ? Colors.White :
                                               adminResult.AdministrativeStatus?.ToLower() == "disqualified" ? Colors.Red.Lighten5 : Colors.White;

                            // Bid Reference
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(adminResult.BidReference ?? "N/A")
                                 .FontSize(9)
                                 .FontColor(Colors.Blue.Darken2);

                            // Supplier
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(adminResult.SupplierName ?? "N/A")
                                 .FontSize(9);

                            // Amount
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text($"R {adminResult.BidAmount?.ToString("N2") ?? "0.00"}")
                                 .FontSize(9);

                            // Submitted on
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(adminResult.EvaluationDate?.ToString("dd/MM/yyyy") ?? "N/A")
                                 .FontSize(9);

                            // CSD Status
                            var csdStatusText = adminResult.CSDStatus ?? "Not Verified";
                            var csdStatusColor = adminResult.CSDStatus == "Passed" ? Colors.Green.Darken2 : Colors.Red.Darken2;

                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(csdStatusText)
                                 .FontSize(9)
                                 .FontColor(csdStatusColor);

                            // Clauses Status
                            var clausesStatusText = adminResult.ComplyWithClauses ?? "Not Verified";
                            var clausesStatusColor = adminResult.ComplyWithClauses?.ToLower() == "compliant" ? Colors.Green.Darken2 : Colors.Orange.Darken2;

                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(clausesStatusText)
                                 .FontSize(9)
                                 .FontColor(clausesStatusColor);

                            // Overall Status
                            var statusText = adminResult.AdministrativeStatus;
                            var statusColor = adminResult.AdministrativeStatus?.ToLower() == "qualified" ? Colors.Green.Darken2 : Colors.Red.Darken2;

                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(statusText)
                                 .FontSize(9)
                                 .FontColor(statusColor);
                        }
                    });
                }
                else
                {
                    column.Item()
                          .Text("No administrative evaluation data available.")
                          .Italic()
                          .FontColor(Colors.Grey.Medium);
                }
            });
        }

        #endregion
    }
}