using System;
using System.IO;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Services.Pdf;
using Nop.Services.Configuration;
using Nop.Services.Directory;
using Nop.Services.Localization;
using QuestPDF.Helpers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class RfqCancellationPdfService : IRfqCancellationPdfService
    {
        #region Fields

        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ILogoService _logoService;

        #endregion

        #region Ctor

        public RfqCancellationPdfService(
            ILocalizationService localizationService,
            ISettingService settingService,
            IStoreContext storeContext,
            IWorkContext workContext,
            IStateProvinceService stateProvinceService,
            ILogoService logoService)
        {
            _localizationService = localizationService;
            _settingService = settingService;
            _storeContext = storeContext;
            _workContext = workContext;
            _stateProvinceService = stateProvinceService;
            _logoService = logoService;
        }

        #endregion

        #region Methods

        public async Task<byte[]> GenerateCancellationPdfAsync(SitaRFQ rfq, string cancellationReason, Customer customer, string companyName)
        {
            try
            {
                if (rfq == null)
                    throw new ArgumentNullException(nameof(rfq));
                if (customer == null)
                    throw new ArgumentNullException(nameof(customer));

                // Get province name
                var province = await _stateProvinceService.GetStateProvinceByIdAsync(rfq.ProvinceId);
                var provinceName = province?.Name ?? "PROVINCE";

                // Get current store and language
                var store = await _storeContext.GetCurrentStoreAsync();
                var language = await _workContext.GetWorkingLanguageAsync();
                var user = await _workContext.GetCurrentCustomerAsync();

                // Get PDF settings
                var pdfSettings = await _settingService.LoadSettingAsync<PdfSettings>(store.Id);

                // Get logo data - this will now use the specific SITA logo file
                byte[] logoData = null;
                try
                {
                    logoData = await _logoService.GetStoreLogoAsync(store.Id);
                }
                catch (Exception logoEx)
                {
                    // Logo is optional, continue without it
                    logoData = null;
                    // You can log this: await _logger.WarningAsync($"Could not load SITA logo: {logoEx.Message}");
                }

                // Build buyer's full name
                var buyerFullName = $"{customer.FirstName} {customer.LastName}".Trim();
                if (string.IsNullOrEmpty(buyerFullName))
                {
                    buyerFullName = customer.Username ?? "Ntombenhle Mkhize";
                }

                // Build PDF source
                var source = new RfqCancellationSource
                {
                    Language = language,
                    PageSize = pdfSettings.LetterPageSizeEnabled ? PageSizes.Letter : PageSizes.A4,
                    FontFamily = pdfSettings.FontFamily ?? "Arial",
                    StoreUrl = store.Url?.Trim('/'),
                    LogoData = logoData,
                    GeneratedBy = $"{user?.FirstName} {user?.LastName}".Trim(),

                    // RFQ specific data
                    OurRef = rfq.RfqNumber ?? "RFQ 5479-AH-2024",
                    Enquiries = customer.Username ?? "Ntombenhle Mkhize",
                    BuyerFullName = buyerFullName,
                    Tel = customer.Phone ?? "+27 33 395 2989",
                    Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    RfqNumber = rfq.RfqNumber ?? "RFQ 5479-AH-2024",
                    RfqTitle = rfq.Title ?? "PROVISION OF CLEANING AND HYGIENE SERVICES",
                    DepartmentName = rfq.Department ?? "STATE-OWNED ENTITY OR GOVERNMENT DEPARTMENT",
                    Province = provinceName,
                    EntityName = companyName ?? rfq.Department ?? "STATE-OWNED ENTITY OR GOVERNMENT DEPARTMENT",
                    CancellationReason = cancellationReason ?? "RFQ has been cancelled"
                };

                // Generate PDF with QuestPDF
                await using var pdfStream = new MemoryStream();
                new RfqCancellationDocument(source, _localizationService).GeneratePdf(pdfStream);

                return pdfStream.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to generate cancellation PDF for RFQ {rfq?.RfqNumber}: {ex.Message}", ex);
            }
        }

        #endregion
    }
}