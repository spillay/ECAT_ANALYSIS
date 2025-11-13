using System;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    public class RfqCancellationDocument : PdfDocument<RfqCancellationSource>
    {
        public RfqCancellationDocument(RfqCancellationSource source, ILocalizationService localizationService)
            : base(source, localizationService)
        {
        }

        public override void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(25);
                page.Size(Source.PageSize);
                page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Source.FontFamily));

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);
                page.Footer().Element(ComposeFooter);
            });
        }

        protected virtual void ComposeHeader(IContainer container)
        {
            container.Column(column =>
            {
                // RESTRICTED header
                column.Item().PaddingBottom(10).AlignCenter().Text(text =>
                {
                    text.Span("RESTRICTED")
                        .FontSize(12)
                        .Bold()
                        .FontColor(Colors.Red.Medium);
                });

                // Logo - centered below RESTRICTED
                if (Source.LogoData != null && Source.LogoData.Length > 0)
                {
                    // Logo with max height and centered
                    column.Item()
                        .PaddingBottom(15)
                        .AlignCenter()
                        .MaxWidth(200) // Limit logo width
                        .MaxHeight(80) // Limit logo height
                        .Image(Source.LogoData, ImageScaling.FitArea);
                }
                else
                {
                    // Fallback: SITA text logo
                    column.Item().PaddingBottom(15).AlignCenter().Column(fallbackColumn =>
                    {
                        fallbackColumn.Item().AlignCenter().Text(text =>
                        {
                            text.Span("SITA")
                                .FontSize(18)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);
                        });
                        fallbackColumn.Item().AlignCenter().Text(text =>
                        {
                            text.Span("SOUTH AFRICA")
                                .FontSize(12)
                                .SemiBold()
                                .FontColor(Colors.Blue.Medium);
                        });
                    });
                }

                // SITA address
                column.Item().AlignCenter().Text(text =>
                {
                    text.Span("SITA SOC Ltd, 459 Tsitsa Street, Erasmuskloof, Pretoria, South Africa • ");
                    text.Span("PO Box 26100, Monument Park, 0105, South Africa").Italic();
                });

                column.Item().PaddingBottom(20).AlignCenter().Text(text =>
                {
                    text.Span("Tel: +27 12 482 3000 • Fax +27 12 367 5151 • Reg. No 1999/001899/30 • www.sita.co.za");
                });
            });
        }

        protected virtual void ComposeContent(IContainer container)
        {
            container.Column(column =>
            {
                // Reference information - aligned t mbj   fyyo right
                column.Item().Element(ComposeReferenceSection);
                column.Item().PaddingTop(15).Element(ComposeRfqTitle);
                column.Item().PaddingTop(15).Element(ComposeCancellationNotice);
                column.Item().PaddingTop(10).Element(ComposeDebriefingInfo);
                column.Item().PaddingTop(10).Element(ComposeCancellationReason);
                column.Item().PaddingTop(15).Element(ComposeFutureOpportunities);
                column.Item().PaddingTop(30).Element(ComposeSignatureSection);
            });
        }

        protected virtual void ComposeReferenceSection(IContainer container)
        {
            container.AlignRight().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(80); // Label
                    columns.RelativeColumn(2);  // Value - make it wider for full name
                });

                // Our Ref
                table.Cell().Element(CellStyle).Text(text => text.Span("Our Ref:").Bold());
                table.Cell().Element(CellStyle).Text(Source.OurRef);

                // Enquiries (Buyer's email/username)
                table.Cell().Element(CellStyle).Text(text => text.Span("Enquiries:").Bold());
                table.Cell().Element(CellStyle).Text(Source.Enquiries);

                // Buyer's Full Name
                table.Cell().Element(CellStyle).Text(text => text.Span("Buyer:").Bold());
                table.Cell().Element(CellStyle).Text(Source.BuyerFullName);

                // Tel
                table.Cell().Element(CellStyle).Text(text => text.Span("Tel:").Bold());
                table.Cell().Element(CellStyle).Text(Source.Tel);

                // Date
                table.Cell().Element(CellStyle).Text(text => text.Span("Date:").Bold());
                table.Cell().Element(CellStyle).Text(Source.Date);
            });

            static IContainer CellStyle(IContainer container) =>
                container.PaddingVertical(2);
        }

        protected virtual void ComposeRfqTitle(IContainer container)
        {
            container.Text(text =>
            {
                text.Span($"{Source.RfqNumber}: {Source.RfqTitle} AT {Source.DepartmentName} ({Source.Province}) OFFICES FOR A PERIOD THIRTY-SIX (36) MONTHS.")
                    .FontSize(11)
                    .Bold();
            });
        }

        protected virtual void ComposeCancellationNotice(IContainer container)
        {
            container.Text(text =>
            {
                text.Span("We regret to inform you that the above-mentioned ");
                text.Span(Source.RfqNumber).Bold();
                text.Span(" has been cancelled. As a result, your response to this request is no longer under consideration. ");
                text.Span(Source.EntityName).Bold();
                text.Span(" would like to thank you for the interest that your company has shown in this ");
                text.Span(Source.RfqNumber).Bold();
                text.Span(".");
            });
        }

        protected virtual void ComposeDebriefingInfo(IContainer container)
        {
            container.Text(text =>
            {
                text.Span($"Should your company require a debriefing, a written request must be submitted to {Source.EntityName} Supply Chain Management within a period of fourteen (14) days after receipt of this letter. Please note that no requests will be considered after this period has lapsed. The RFQ results will be published on the SITA Website.");
            });
        }

        protected virtual void ComposeCancellationReason(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text(text =>
                {
                    text.Span("Cancellation Reason:")
                        .Bold()
                        .FontSize(10);
                });

                column.Item().PaddingTop(5).Background(Colors.Grey.Lighten3)
                    .BorderLeft(2)
                    .BorderColor(Colors.Grey.Medium)
                    .Padding(10)
                    .Text(Source.CancellationReason)
                    .FontSize(10);
            });
        }

        protected virtual void ComposeFutureOpportunities(IContainer container)
        {
            container.Text(text =>
            {
                text.Span("We hope that there will be more opportunities to do business with you in future.");
            });
        }

        protected virtual void ComposeSignatureSection(IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Text("Yours sincerely.").FontSize(10);
                column.Item().PaddingTop(30).Text("..............................").FontSize(10);
                column.Item().PaddingTop(5).Text(text =>
                {
                    text.Span("Mphikeleli Radebe")
                        .Bold()
                        .FontSize(10);
                });
                column.Item().Text("Procurement Manager Acting").FontSize(10);
            });
        }

        protected virtual void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm:ss} by {Source.GeneratedBy}")
                    .FontSize(8)
                    .FontColor(Colors.Grey.Medium);
            });
        }
    }
}