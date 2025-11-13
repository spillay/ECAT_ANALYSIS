using System;
using System.Linq;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Special Conditions Evaluation Report Document
    /// </summary>
    public partial class SpecialConditionsEvaluationReportDocument : BaseEvaluationReportDocument
    {
        #region Ctor

        public SpecialConditionsEvaluationReportDocument(
            ConsolidatedEvaluationReportSource reportSource,
            ILocalizationService localizationService)
            : base(reportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        protected override string GetReportTitle() => "Special Conditions Contract Verification Report";

        protected override void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Executive Summary
                column.Item().Element(ComposeExecutiveSummary);

                column.Item().PaddingVertical(10);

                // Special Conditions Section
                column.Item().Element(ComposeSpecialConditionsSection);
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

                var acceptedCount = model.SpecialConditionsResults?.Count(r => r.SpecialConditionsStatus?.ToLower() == "accepted") ?? 0;
                var rejectedCount = model.SpecialConditionsResults?.Count(r => r.SpecialConditionsStatus?.ToLower() == "rejected") ?? 0;

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Total Bids: {model.TotalBidsReceived}").FontSize(10);
                    row.RelativeItem().Text($"Accepted: {acceptedCount}").FontSize(10);
                });

                column.Item().PaddingVertical(5);

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Rejected: {rejectedCount}").FontSize(10);
                    row.RelativeItem().Text($"Evaluation Date: {model.EvaluationStartDate:dd MMM yyyy}").FontSize(10);
                });
            });
        }

        /// <summary>
        /// Compose special conditions section
        /// </summary>
        private void ComposeSpecialConditionsSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("3. Special Conditions Contract Verification")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                if (Source.ConsolidatedReportModel.SpecialConditionsResults?.Any() == true)
                {
                    // Create the special conditions evaluation table
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2); // Bid Reference
                            columns.RelativeColumn(3); // Supplier
                            columns.RelativeColumn(2); // Status
                            columns.RelativeColumn(4); // Rejection Reason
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

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Rejection Reason")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);
                        });

                        // Table Rows
                        foreach (var specialResult in Source.ConsolidatedReportModel.SpecialConditionsResults)
                        {
                            // Determine row background color and status based on SpecialConditionsAccepted
                            var isAccepted = specialResult.SpecialConditionsStatus?.ToLower() == "accepted";
                            var rowBackground = isAccepted ? Colors.White : Colors.Red.Lighten5;

                            // Bid Reference
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(specialResult.BidReference ?? "N/A")
                                 .FontSize(9)
                                 .FontColor(Colors.Blue.Darken2);

                            // Supplier
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(specialResult.SupplierName ?? "N/A")
                                 .FontSize(9);

                            // Status
                            var statusText = isAccepted ? "Accepted" : "Rejected";
                            var statusColor = isAccepted ? Colors.Green.Darken2 : Colors.Red.Darken2;

                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(statusText)
                                 .FontSize(9)
                                 .FontColor(statusColor);

                            // Rejection Reason
                            var rejectionReason = !isAccepted && !string.IsNullOrEmpty(specialResult.RejectionReason)
                                ? specialResult.RejectionReason
                                : (isAccepted ? "N/A" : "Not specified");

                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(rejectionReason)
                                 .FontSize(9)
                                 .FontColor(isAccepted ? Colors.Grey.Medium : Colors.Red.Darken1);
                        }
                    });
                }
                else
                {
                    column.Item()
                          .Text("No special conditions evaluation data available.")
                          .Italic()
                          .FontColor(Colors.Grey.Medium);
                }
            });
        }

        #endregion
    }
}