using System;
using System.IO;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Plugin.SITA.EvaluationPortal.Models; // adjust namespace as needed
using Nop.Plugin.SITA.EvaluationPortal.Services.Pdf;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using QuestPDF.Fluent;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class ScreeningReportPdfService : IScreeningReportPdfService
    {
        #region Fields

        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public ScreeningReportPdfService(
            ILocalizationService localizationService,
            ISettingService settingService,
            IStoreContext storeContext,
            IWorkContext workContext)
        {
            _localizationService = localizationService;
            _settingService = settingService;
            _storeContext = storeContext;
            _workContext = workContext;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Generate PDF report for Screening without logo
        /// </summary>
        /// <param name="model">Screening report model</param>
        /// <returns>PDF as byte array</returns>
        public async Task<byte[]> GeneratePdfReportAsync(ScreeningReportModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            // Get current store and language
            var store = await _storeContext.GetCurrentStoreAsync();
            var language = await _workContext.GetWorkingLanguageAsync();
            var user = await _workContext.GetCurrentCustomerAsync();

            // Get PDF settings (font, page size, etc.)
            var pdfSettings = await _settingService.LoadSettingAsync<PdfSettings>(store.Id);

            // Build PDF source
            var source = new ScreeningReportSource
            {
                Language = language,
                PageSize = pdfSettings.LetterPageSizeEnabled ? QuestPDF.Helpers.PageSizes.Letter : QuestPDF.Helpers.PageSizes.A4,
                FontFamily = pdfSettings.FontFamily,
                ReportsModel = model,
                StoreUrl = store.Url?.Trim('/'),
                LogoData = null, // No logo
                GeneratedBy = $"{user?.FirstName} {user?.LastName}"
            };

            // Generate PDF with QuestPDF
            await using var pdfStream = new MemoryStream();
            new ScreeningReportDocument(source, _localizationService).GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        #endregion
    }
}
