using System;
using System.Linq;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Pricing & Preferential Goals Evaluation Report Document
    /// </summary>
    public partial class PricingEvaluationReportDocument : BaseEvaluationReportDocument
    {
        #region Ctor

        public PricingEvaluationReportDocument(
            ConsolidatedEvaluationReportSource reportSource,
            ILocalizationService localizationService)
            : base(reportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        protected override string GetReportTitle() => "Pricing & Preferential Goals Evaluation Report";

        protected override void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Executive Summary
                column.Item().Element(ComposeExecutiveSummary);

                column.Item().PaddingVertical(10);

                // Pricing Section
                column.Item().Element(ComposePricingAndPreferentialGoalsSection);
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

                var totalBids = model.PricingResults?.Count ?? 0;

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Total Bids Evaluated: {totalBids}").FontSize(10);
                    row.RelativeItem().Text($"Projected Budget: R {model.ProjectedBudget:N2}").FontSize(10);
                });

                if (!string.IsNullOrEmpty(model.RecommendedSupplier))
                {
                    column.Item().PaddingVertical(5);
                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"Recommended Supplier: {model.RecommendedSupplier}").FontSize(10).SemiBold();
                        row.RelativeItem().Text($"Recommended Amount: R {model.RecommendedBidAmount:N2}").FontSize(10).SemiBold();
                    });
                }
            });
        }

        /// <summary>
        /// Compose pricing and preferential goals section
        /// </summary>
        private void ComposePricingAndPreferentialGoalsSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("4. Pricing & Preference Goals")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                // Pricing Results Table
                if (Source.ConsolidatedReportModel.PricingResults?.Any() == true)
                {
                    column.Item()
                          .Text("Pricing Evaluation")
                          .FontSize(14)
                          .Medium()
                          .FontColor(Colors.Blue.Darken1);

                    column.Item().PaddingBottom(10);

                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2); // Bid Reference
                            columns.RelativeColumn(2); // Supplier
                            columns.RelativeColumn(2); // Total Bid Amount
                            columns.RelativeColumn(1); // Price Ranking
                            columns.RelativeColumn(1.5f); // Pricing Score
                            columns.RelativeColumn(1.5f); // Preference Points
                            columns.RelativeColumn(1); // Rank
                            columns.RelativeColumn(1.5f); // Final Score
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
                                  .Text("Total Amount")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Price Rank")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Pricing Score")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Pref. Points")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Rank")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Final Score")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);
                        });

                        // Table Rows
                        foreach (var pricingResult in Source.ConsolidatedReportModel.PricingResults.OrderBy(p => p.Rank ?? 999))
                        {
                            // Determine row background color based on ranking
                            var rowBackground = pricingResult.Rank == 1 ? Colors.Green.Lighten5 : Colors.White;

                            // Bid Reference
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(pricingResult.BidReference ?? "N/A")
                                 .FontSize(9)
                                 .FontColor(Colors.Blue.Darken2);

                            // Supplier
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(pricingResult.SupplierName ?? "N/A")
                                 .FontSize(9);

                            // Total Bid Amount
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text($"R {pricingResult.TotalBidAmount:N2}")
                                 .FontSize(9);

                            // Price Ranking
                            var priceRankColor = pricingResult.PriceRanking == 1 ? Colors.Green.Darken2 : Colors.Grey.Medium;
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.PriceRanking.ToString())
                                 .FontSize(9)
                                 .FontColor(priceRankColor);

                            // Pricing Score
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.PricingScore.ToString("F2"))
                                 .FontSize(9);

                            // Preference Points
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.PreferentialGoalScore?.ToString("F2") ?? "0.00")
                                 .FontSize(9);

                            // Final Rank
                            var rankColor = pricingResult.Rank == 1 ? Colors.Green.Darken2 : Colors.Grey.Medium;
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.Rank?.ToString() ?? "N/A")
                                 .FontSize(9)
                                 .FontColor(rankColor);

                            // Final Score
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.FinalScore?.ToString("F2") ?? "0.00")
                                 .FontSize(9);
                        }
                    });
                }
                else
                {
                    column.Item()
                          .Text("No pricing evaluation data available.")
                          .Italic()
                          .FontColor(Colors.Grey.Medium);
                }
            });
        }

        #endregion
    }
}