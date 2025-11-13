using System;
using System.Linq;
using Nop.Services.Common.Pdf;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Base class for evaluation report documents with shared styling and header/footer
    /// </summary>
    public abstract partial class BaseEvaluationReportDocument : PdfDocument<ConsolidatedEvaluationReportSource>
    {
        #region Ctor

        protected BaseEvaluationReportDocument(
            ConsolidatedEvaluationReportSource reportSource,
            ILocalizationService localizationService)
            : base(reportSource, localizationService)
        {
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get the report title (override in derived classes)
        /// </summary>
        protected abstract string GetReportTitle();

        /// <summary>
        /// Compose document structure
        /// </summary>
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

        /// <summary>
        /// Compose shared header
        /// </summary>
        protected virtual void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item()
                          .Text(GetReportTitle())
                          .FontSize(18)
                          .SemiBold()
                          .FontColor(Colors.Blue.Darken2);

                    column.Item()
                          .Text($"RFQ: {Source.ConsolidatedReportModel.RFQReference}")
                          .FontSize(12)
                          .Medium();

                    column.Item()
                          .Text(Source.ConsolidatedReportModel.RFQTitle)
                          .FontSize(11)
                          .FontColor(Colors.Grey.Darken1);
                });

                row.ConstantItem(120).Column(column =>
                {
                    //if (Source.LogoData?.Any() == true)
                    //{
                    //    column.Item().Image(Source.LogoData, ImageScaling.FitArea);
                    //}

                    column.Item()
                          .AlignRight()
                          .Text($"Generated: {DateTime.Now:dd MMM yyyy}")
                          .FontSize(9)
                          .FontColor(Colors.Grey.Medium);
                });
            });
        }

        /// <summary>
        /// Compose shared footer
        /// </summary>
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

        /// <summary>
        /// Abstract method for content composition (implemented by derived classes)
        /// </summary>
        protected abstract void ComposeContent(IContainer container);

        #endregion
    }
}