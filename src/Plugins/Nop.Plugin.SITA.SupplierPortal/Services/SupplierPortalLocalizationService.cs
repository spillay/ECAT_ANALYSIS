using Nop.Core.Caching;
using Nop.Core.Domain.Localization;
using Nop.Data;
using Nop.Services.Localization;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Provides supplier portal localization services
    /// </summary>
    public partial class SupplierPortalLocalizationService
    {
        #region Fields

        private readonly ILanguageService _languageService;
        private readonly ILocalizationService _localizationService;
        private readonly IRepository<LocaleStringResource> _lsrRepository;
        private readonly IStaticCacheManager _staticCacheManager;

        #endregion

        #region Ctor

        public SupplierPortalLocalizationService(
            ILanguageService languageService,
            ILocalizationService localizationService,
            IRepository<LocaleStringResource> lsrRepository,
            IStaticCacheManager staticCacheManager)
        {
            _languageService = languageService;
            _localizationService = localizationService;
            _lsrRepository = lsrRepository;
            _staticCacheManager = staticCacheManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Install localization resources
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InstallResourcesAsync()
        {
            await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            {
                ["SupplierPortal.Title"] = "Supplier Portal",
                ["SupplierPortal.Dashboard"] = "Supplier Dashboard",
                ["SupplierPortal.Dashboard.MetaDescription"] = "Supplier portal dashboard for managing orders and products",
                ["SupplierPortal.Dashboard.MetaKeywords"] = "supplier, portal, dashboard, orders, products",
                ["SupplierPortal.Dashboard.Overview"] = "Overview",
                ["SupplierPortal.Dashboard.WelcomeMessage"] = "Welcome to your supplier dashboard. Here you can manage your orders, products, and view reports.",
                ["SupplierPortal.Dashboard.QuickActions"] = "Quick Actions",
                ["SupplierPortal.Dashboard.RecentActivity"] = "Recent Activity",
                ["SupplierPortal.Dashboard.NoRecentActivity"] = "No recent activity to display.",
                ["SupplierPortal.ViewOrders"] = "View Orders",
                ["SupplierPortal.ManageProducts"] = "Manage Products",
                ["SupplierPortal.ViewReports"] = "View Reports",
                ["SupplierPortal.AccessDenied"] = "Access denied. You do not have permission to access the supplier portal.",
                ["SupplierPortal.Orders.Title"] = "Orders",
                ["SupplierPortal.Products.Title"] = "Products",
                ["SupplierPortal.Reports.Title"] = "Reports"
            });
        }

        /// <summary>
        /// Uninstall localization resources
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UninstallResourcesAsync()
        {
            await _localizationService.DeleteLocaleResourcesAsync("SupplierPortal");
        }

        #endregion
    }
}
