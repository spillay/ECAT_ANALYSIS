using System.IO;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    public abstract class PdfDocument<T> where T : DocumentSource
    {
        #region Fields

        protected readonly T Source;
        protected readonly ILocalizationService LocalizationService;

        #endregion

        #region Ctor

        protected PdfDocument(T source, ILocalizationService localizationService)
        {
            Source = source;
            LocalizationService = localizationService;
        }

        #endregion

        #region Methods

        public abstract void Compose(IDocumentContainer container);

        public void GeneratePdf(Stream stream)
        {
            var document = Document.Create(container =>
            {
                Compose(container);
            });

            document.GeneratePdf(stream);
        }

        protected string Localize(string resourceKey)
        {
            // Use the correct NopCommerce localization method
            return LocalizationService.GetResourceAsync(resourceKey, Source.Language?.Id ?? 0,
                logIfNotFound: false, defaultValue: resourceKey, returnEmptyIfNotFound: true).Result;
        }

        protected string Localize(string resourceKey, params object[] args)
        {
            var resource = LocalizationService.GetResourceAsync(resourceKey, Source.Language?.Id ?? 0,
                logIfNotFound: false, defaultValue: resourceKey, returnEmptyIfNotFound: true).Result;
            return string.Format(resource, args);
        }

        #endregion
    }
}