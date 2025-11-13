using System;
using System.Linq;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Technical Evaluation Report Document
    /// </summary>
    public partial class TechnicalEvaluationReportDocument : BaseEvaluationReportDocument
    {
        #region Ctor

        public TechnicalEvaluationReportDocument(
            ConsolidatedEvaluationReportSource reportSource,
            ILocalizationService localizationService)
            : base(reportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        protected override string GetReportTitle() => "Technical SBD Forms Verification Report";

        protected override void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Executive Summary
                column.Item().Element(ComposeExecutiveSummary);

                column.Item().PaddingVertical(10);

                // Technical Section
                column.Item().Element(ComposeTechnicalEvaluationSection);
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

                var qualifiedCount = model.TechnicalResults?.Count(r => r.TechnicalStatus?.ToLower() == "qualified") ?? 0;
                var disqualifiedCount = model.TechnicalResults?.Count(r => r.TechnicalStatus?.ToLower() == "disqualified") ?? 0;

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
        /// Compose technical evaluation section
        /// </summary>
        private void ComposeTechnicalEvaluationSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("2. Technical SBD Forms Verification")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                if (Source.ConsolidatedReportModel.TechnicalResults?.Any() == true)
                {
                    // Create the technical evaluation table
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(3); // Bid Reference
                            columns.RelativeColumn(3); // Supplier
                            columns.RelativeColumn(2); // Status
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
                                  .Text("Status")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);
                        });

                        // Table Rows
                        foreach (var techResult in Source.ConsolidatedReportModel.TechnicalResults)
                        {
                            // Determine row background color based on status
                            var isQualified = techResult.TechnicalStatus?.ToLower() == "qualified";
                            var rowBackground = isQualified ? Colors.White : Colors.Red.Lighten5;

                            // Bid Reference
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(techResult.BidReference ?? "N/A")
                                 .FontSize(9)
                                 .FontColor(Colors.Blue.Darken2);

                            // Supplier
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(techResult.SupplierName ?? "N/A")
                                 .FontSize(9);

                            // Status
                            var statusText = isQualified ? "Qualified" : "Disqualified";
                            var statusColor = isQualified ? Colors.Green.Darken2 : Colors.Red.Darken2;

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
                          .Text("No technical evaluation data available.")
                          .Italic()
                          .FontColor(Colors.Grey.Medium);
                }
            });
        }

        #endregion
    }
}