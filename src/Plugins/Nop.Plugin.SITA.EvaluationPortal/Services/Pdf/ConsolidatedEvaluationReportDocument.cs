using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Services.Common.Pdf;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Linq;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Represents the consolidated evaluation report document
    /// </summary>
    public partial class ConsolidatedEvaluationReportDocument : PdfDocument<ConsolidatedEvaluationReportSource>
    {
        #region Ctor

        public ConsolidatedEvaluationReportDocument(ConsolidatedEvaluationReportSource consolidatedReportSource, ILocalizationService localizationService)
            : base(consolidatedReportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Compose document's structure
        /// </summary>
        /// <param name="container">Document container</param>
        public override void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Margin(25);
                    page.Size(Source.PageSize);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Source.FontFamily));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);
                });
        }

        /// <summary>
        /// Compose the header
        /// </summary>
        /// <param name="container">Header container</param>
        protected virtual void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item()
                          .Text("Consolidated RFQ Evaluation Report")
                          .FontSize(18)
                          .SemiBold()
                          .FontColor(Colors.Blue.Darken2);

                    column.Item()
                          .Text($"{Source.ConsolidatedReportModel.RFQReference} - {Source.ConsolidatedReportModel.RFQTitle}")
                          .FontSize(12)
                          .Medium();

                    //column.Item()
                    //       .Text(text =>
                    //       {
                    //           text.Span($"RFQ: {Source.ConsolidatedReportModel.RFQReference} - ").FontSize(12).Medium();
                    //           text.Span(Source.ConsolidatedReportModel.RFQTitle).FontSize(12).FontColor(Colors.Grey.Darken1);
                    //       });


                    //column.Item()
                    //      .Text(Source.ConsolidatedReportModel.RFQTitle)
                    //      .FontSize(11)
                    //      .FontColor(Colors.Grey.Darken1);
                });

                row.ConstantItem(120).Column(column =>
                {
                    if (Source.LogoData?.Any() == true)
                    {
                        //column.Item().Image(Source.LogoData, ImageScaling.FitArea);
                    }

                    column.Item()
                          .AlignRight()
                          .Text($"Generated: {DateTime.Now:dd MMM yyyy HH:mm}")
                          .FontSize(9)
                          .FontColor(Colors.Grey.Medium);
                });
            });
        }

        /// <summary>
        /// Compose the content
        /// </summary>
        /// <param name="container">Content container</param>
        protected virtual void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Executive Summary
                column.Item().Element(ComposeExecutiveSummary);

                // Administrative Evaluation Section
                if (Source.ConsolidatedReportModel.IsAdministrativeStepComplete)
                {
                    column.Item().PageBreak();
                    column.Item().Element(ComposeAdministrativeEvaluationSection);
                }

                // Technical Evaluation Section
                if (Source.ConsolidatedReportModel.IsTechnicalStepComplete)
                {
                    column.Item().PageBreak();
                    column.Item().Element(ComposeTechnicalEvaluationSection);
                }

                // Special Conditions Section
                if (Source.ConsolidatedReportModel.IsSpecialConditionsStepComplete)
                {
                    column.Item().PageBreak();
                    column.Item().Element(ComposeSpecialConditionsSection);
                }

                // Pricing & Preferential Goals Section
                if (Source.ConsolidatedReportModel.IsPricingStepComplete)
                {
                    column.Item().PageBreak();
                    column.Item().Element(ComposePricingAndPreferentialGoalsSection);
                }

                // Final Summary & Recommendation
                column.Item().PageBreak();
                column.Item().Element(ComposeFinalSummarySection);
            });
        }

        /// <summary>
        /// Compose executive summary section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposeExecutiveSummary(IContainer container)
        {
            var model = Source.ConsolidatedReportModel;

            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("Evaluation Summary")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                // Basic RFQ Information
                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Department: {model.Department ?? "N/A"}");
                    row.RelativeItem().Text($"Closing Date: {model.ClosingDate:dd MMM yyyy HH:mm}");
                });

                column.Item().Row(row =>
                {
                    row.RelativeItem().Text($"Projected Budget: R {model.ProjectedBudget:N2}");
                    row.RelativeItem().Text($"Total Bids Received: {model.TotalBidsReceived}");
                });

                // Recommended Supplier (if available)
                if (!string.IsNullOrEmpty(model.RecommendedSupplier))
                {
                    column.Item()
                          .PaddingTop(20)
                          .Background(Colors.Green.Lighten5)
                          .BorderColor(Colors.Green.Medium)
                          .BorderHorizontal(1)
                          .BorderVertical(1)
                          .Padding(15)
                          .Column(recColumn =>
                          {
                              recColumn.Item()
                                       .Text("Recommended Supplier")
                                       .FontSize(14)
                                       .SemiBold()
                                       .FontColor(Colors.Green.Darken3);

                              recColumn.Item()
                                       .Text(model.RecommendedSupplier)
                                       .FontSize(12)
                                       .Medium();

                              if (model.RecommendedBidAmount.HasValue)
                              {
                                  recColumn.Item()
                                           .Text($"Recommended Bid Amount: R {model.RecommendedBidAmount.Value:N2}")
                                           .FontSize(11)
                                           .FontColor(Colors.Grey.Darken1);
                              }

                              // Show final score and rank if available
                              if (model.RecommendedSupplierFinalScore.HasValue || model.RecommendedSupplierRank.HasValue)
                              {
                                  recColumn.Item().Row(scoreRow =>
                                  {
                                      if (model.RecommendedSupplierFinalScore.HasValue)
                                      {
                                          scoreRow.RelativeItem()
                                                  .Text($"Final Score: {model.RecommendedSupplierFinalScore.Value:F1}")
                                                  .FontSize(11)
                                                  .FontColor(Colors.Grey.Darken1);
                                      }

                                      if (model.RecommendedSupplierRank.HasValue)
                                      {
                                          scoreRow.RelativeItem()
                                                  .Text($"Rank: {model.RecommendedSupplierRank.Value}")
                                                  .FontSize(11)
                                                  .FontColor(Colors.Grey.Darken1);
                                      }
                                  });
                              }
                          });
                }
            });
        }

        /// <summary>
        /// Compose administrative evaluation section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposeAdministrativeEvaluationSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("1. Administrative Evaluation")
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
                            /* columns.RelativeColumn(2); */// Bid Reference
                            columns.RelativeColumn(2); // Supplier
                            columns.RelativeColumn(1.5f); // SBD Forms
                            columns.RelativeColumn(1.5f); // Submitted on
                            //columns.RelativeColumn(1.5f); // CSD Status
                            //columns.RelativeColumn(2); // Clauses Status
                            columns.RelativeColumn(2);//Comments
                            columns.RelativeColumn(1.2f); // Status
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            //header.Cell()
                            //      .Background(Colors.Blue.Darken2)
                            //      .Padding(8)
                            //      .Text("Bid Reference")
                            //      .FontSize(10)
                            //      .SemiBold()
                            //      .FontColor(Colors.White);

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
                                  .Text("SBD Forms")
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

                            /*header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("CSD Status")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("All General Condition Of Contract Accepted")
                                  .FontSize(10)
                                  .SemiBold()
                                  .FontColor(Colors.White);*/

                            header.Cell()
                                  .Background(Colors.Blue.Darken2)
                                  .Padding(8)
                                  .Text("Comments")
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
                            //CSD Status
                            var isQualified = adminResult.AdministrativeStatus?.ToLower() == "Compliant";
                            var csd = adminResult.CSDStatus?.ToLower() == "Compliant";
                            var clausestatusyn = adminResult.AdministrativeStatus?.ToLower() == "Yes";

                            var csdRaw = adminResult.CSDStatus?.Trim().ToLower();
                            var clauseRaw = adminResult.ComplyWithClauses?.Trim().ToLower();







                            // Determine row background color based on status
                            var rowBackground = adminResult.AdministrativeStatus?.ToLower() == "qualified" ? Colors.White :
                                               adminResult.AdministrativeStatus?.ToLower() == "disqualified" ? Colors.Red.Lighten5 : Colors.White;

                            // Bid Reference
                            //table.Cell()
                            //     .Background(rowBackground)
                            //     .Padding(6)
                            //     .Text(adminResult.BidReference ?? "N/A")
                            //     .FontSize(9)
                            //     .FontColor(Colors.Blue.Darken2);

                            // Supplier
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(adminResult.SupplierName ?? "N/A")
                                 .FontSize(9);

                            // Amount (using sample data - this would come from bid data)
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text($"R {adminResult.BidAmount?.ToString("N2") ?? "0.00"}")
                                 .FontSize(9);

                            // Submitted on
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(adminResult.EvaluationDate?.ToString("dd/MM/yyyy HH:mm") ?? "N/A")
                                 .FontSize(9);

                            // CSD Status
                            //var csdStatusText = adminResult.CSDStatus ?? "Not Verified";
                            //var csdStatusColor = adminResult.CSDStatus == "Passed" ? Colors.Green.Darken2 : Colors.Red.Darken2;


                            var csdstatusText = csdRaw switch
                            {
                                "passed" => "Compliant",
                                "failed" => "Non-Compliant",
                                "not verified" => "Non-Compliant",
                                "compliant" => "Compliant",
                                "non-compliant" => "Non-Compliant",
                                _ => "Non-Compliant"
                            };
                            var csdstatusColor = csd ? Colors.Green.Darken2 : Colors.Red.Darken2;

                            /*table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(csdstatusText)
                                 .FontSize(9)
                                 .FontColor(csdstatusColor);*/

                            // Clauses Status

                            var clausesStatusText = clauseRaw switch
                            {
                                "yes" => "Yes",
                                "accepted" => "Yes",
                                "true" => "Yes",
                                "no" => "No",
                                "rejected" => "No",
                                "false" => "No",
                                "Compliant" => "Yes",
                                "Non-Complaint" => "No",
                                _ => "No"
                            };

                            var clausesStatusColor = adminResult.ComplyWithClauses?.ToLower() == "Yes" ? Colors.Green.Darken2 : Colors.Orange.Darken2;

                            /*table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text(clausesStatusText)
                                 .FontSize(9)
                                 .FontColor(clausesStatusColor);*/

                            // Comments
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .Text("Comments for non compliance")
                                 .FontSize(9);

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

        /// <summary>
        /// Compose technical evaluation section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposeTechnicalEvaluationSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("2. Technical Evaluation - RFQ Clauses")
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
                            /* columns.RelativeColumn(3);*/ // Bid Reference
                            columns.RelativeColumn(3); // Supplier
                            columns.RelativeColumn(2); // Status
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            //header.Cell()
                            //      .Background(Colors.Blue.Darken2)
                            //      .Padding(8)
                            //      .Text("Bid Reference")
                            //      .FontSize(10)
                            //      .SemiBold()
                            //      .FontColor(Colors.White);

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
                            //table.Cell()
                            //     .Background(rowBackground)
                            //     .Padding(6)
                            //     .Text(techResult.BidReference ?? "N/A")
                            //     .FontSize(9)
                            //     .FontColor(Colors.Blue.Darken2);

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

        /// <summary>
        /// Compose special conditions section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposeSpecialConditionsSection(IContainer container)
        {
            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("3. Special Conditions Of Contract Verification")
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
                            /* columns.RelativeColumn(2);*/ // Bid Reference
                            columns.RelativeColumn(3); // Supplier
                            columns.RelativeColumn(2); // Status
                            columns.RelativeColumn(4); // Rejection Reason
                        });

                        // Table Header
                        table.Header(header =>
                        {
                            //header.Cell()
                            //      .Background(Colors.Blue.Darken2)
                            //      .Padding(8)
                            //      .Text("Bid Reference")
                            //      .FontSize(10)
                            //      .SemiBold()
                            //      .FontColor(Colors.White);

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
                            //table.Cell()
                            //     .Background(rowBackground)
                            //     .Padding(6)
                            //     .Text(specialResult.BidReference ?? "N/A")
                            //     .FontSize(9)
                            //     .FontColor(Colors.Blue.Darken2);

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

        /// <summary>
        /// Compose pricing and preferential goals section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposePricingAndPreferentialGoalsSection(IContainer container)
        {
			

			container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("4. Pricing & Preferential Goals")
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
                                 .Text(pricingResult.PriceRanking)
                                 .FontSize(9)
                                 .FontColor(priceRankColor);

                            // Pricing Score
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.PricingScore)
                                 .FontSize(9);

                            // Preference Points
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.PreferentialGoalScore ?? 20m)
                                 .FontSize(9);

                            // Final Rank
                            var rankColor = pricingResult.Rank == 1 ? Colors.Green.Darken2 : Colors.Grey.Medium;
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.Rank)
                                 .FontSize(9)
                                 .FontColor(rankColor);

                            // Final Score
                            table.Cell()
                                 .Background(rowBackground)
                                 .Padding(6)
                                 .AlignCenter()
                                 .Text(pricingResult.FinalScore)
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

        /// <summary>
        /// Compose final summary section
        /// </summary>
        /// <param name="container">Container</param>
        protected virtual void ComposeFinalSummarySection(IContainer container)
        {
            var model = Source.ConsolidatedReportModel;

            container.Column(column =>
            {
                // Section Title
                column.Item()
                      .Text("Evaluation Summary & Recommendation")
                      .FontSize(16)
                      .SemiBold()
                      .FontColor(Colors.Blue.Darken2);

                column.Item().PaddingBottom(15);

                // Final Recommendation
                if (!string.IsNullOrEmpty(model.RecommendedSupplier))
                {
                    column.Item()
                          .Background(Colors.Green.Lighten5)
                          .BorderColor(Colors.Green.Darken2)
                          .BorderHorizontal(2)
                          .BorderVertical(2)
                          .Padding(20)
                          .Column(recColumn =>
                          {
                              recColumn.Item()
                                       .AlignCenter()
                                       .Text("FINAL EVALUATION OUTCOME RECOMMENDATION")
                                       .FontSize(16)
                                       .SemiBold()
                                       .FontColor(Colors.Green.Darken3);

                              recColumn.Item()
                                       .PaddingTop(10)
                                       .AlignCenter()
                                       .Text($"Recommended Bidder: {model.RecommendedSupplier}")
                                       .FontSize(14)
                                       .SemiBold();

                              if (model.RecommendedBidAmount.HasValue)
                              {
                                  recColumn.Item()
                                           .AlignCenter()
                                           .Text($"Recommended Bid Amount: R {model.RecommendedBidAmount.Value:N2}")
                                           .FontSize(12)
                                           .Medium();
                              }

                              // Show final score and rank in final summary
                              if (model.RecommendedSupplierFinalScore.HasValue || model.RecommendedSupplierRank.HasValue)
                              {
                                  recColumn.Item()
                                           .PaddingTop(5)
                                           .AlignCenter()
                                           .Row(scoreRow =>
                                           {
                                               if (model.RecommendedSupplierFinalScore.HasValue)
                                               {
                                                   scoreRow.RelativeItem()
                                                           .AlignCenter()
                                                           .Text($"Final Score: {model.RecommendedSupplierFinalScore.Value:F1}")
                                                           .FontSize(11)
                                                           .Medium();
                                               }

                                               if (model.RecommendedSupplierRank.HasValue)
                                               {
                                                   scoreRow.RelativeItem()
                                                           .AlignCenter()
                                                           .Text($"Rank: {model.RecommendedSupplierRank.Value}")
                                                           .FontSize(11)
                                                           .Medium();
                                               }
                                           });
                              }

                              if (!string.IsNullOrEmpty(model.RecommendationNotes))
                              {
                                  recColumn.Item()
                                           .PaddingTop(10)
                                           .Text(model.RecommendationNotes)
                                           .FontSize(10)
                                           .FontColor(Colors.Grey.Darken1);
                              }
                          });
                }

                // Report Generation Information
                column.Item()
                      .PaddingTop(30)
                      .BorderColor(Colors.Grey.Medium)
                      .BorderHorizontal(1)
                      .BorderVertical(1)
                      .Padding(15)
                      .Column(infoColumn =>
                      {
                          infoColumn.Item()
                                   .Text("Report Generation Information")
                                   .FontSize(12)
                                   .SemiBold()
                                   .FontColor(Colors.Blue.Darken2);

                          infoColumn.Item()
                                   .Text($"Generated by: Buyer/ SCM Admin")
                                   .FontSize(10);

                          infoColumn.Item()
                                   .Text($"Generated on: {model.ReportGeneratedDate:dd MMM yyyy HH:mm}")
                                   .FontSize(10);

                          infoColumn.Item()
                                   .Text($"Evaluator: {model.EvaluatorName ?? "N/A"}")
                                   .FontSize(10)
                                   .FontColor(Colors.Grey.Darken1);
                      });
            });
        }

        /// <summary>
        /// Compose the footer
        /// </summary>
        /// <param name="container">Footer container</param>
        protected virtual void ComposeFooter(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem()
                   .Text($"RFQ Evaluation Report - {Source.ConsolidatedReportModel.RFQReference}")
                   .FontSize(8)
                   .FontColor(Colors.Grey.Medium);

                row.ConstantItem(100)
                   .AlignRight()
                   .Text(text =>
                   {
                       text.CurrentPageNumber().FontSize(8).FontColor(Colors.Grey.Medium);
                       text.Span(" / ").FontSize(8).FontColor(Colors.Grey.Medium);
                       text.TotalPages().FontSize(8).FontColor(Colors.Grey.Medium);
                   });
            });
        }

        #endregion
    }
}