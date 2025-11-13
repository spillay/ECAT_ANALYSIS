using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.SITA.SupplierPortal.Models.Shared;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Extensions
{
    /// <summary>
    /// HTML extension methods for SITA shared components
    /// Provides easy-to-use helper methods for rendering SITA components consistently across both plugins
    /// </summary>
    public static class SitaHtmlExtensions
    {
        /// <summary>
        /// Renders a SITA breadcrumb navigation component
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="model">The breadcrumb model containing navigation items</param>
        /// <returns>HTML content for the breadcrumb navigation</returns>
        public static async Task<IHtmlContent> SitaBreadcrumbAsync(this IHtmlHelper htmlHelper, SitaBreadcrumbModel model)
        {
            if (model == null || model.Items == null || !model.Items.Any())
            {
                return HtmlString.Empty;
            }

            return await htmlHelper.PartialAsync("~/Plugins/SITA.SupplierPortal/Views/Shared/Components/_SitaBreadcrumb.cshtml", model);
        }

        /// <summary>
        /// Creates and renders a simple SITA breadcrumb with home + current page
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="homeText">Text for the home breadcrumb (default: "Home")</param>
        /// <param name="homeUrl">URL for the home breadcrumb</param>
        /// <param name="currentPageText">Text for the current page</param>
        /// <param name="homeIcon">Optional icon for the home breadcrumb (default: "fas fa-home")</param>
        /// <returns>HTML content for the breadcrumb navigation</returns>
        public static async Task<IHtmlContent> SitaSimpleBreadcrumbAsync(this IHtmlHelper htmlHelper,
            string homeText, string homeUrl, string currentPageText, string homeIcon = "fas fa-home")
        {
            var breadcrumb = new SitaBreadcrumbModel();
            breadcrumb.AddItem(homeText, homeUrl, isActive: false, icon: homeIcon);
            breadcrumb.AddItem(currentPageText, isActive: true);

            return await htmlHelper.SitaBreadcrumbAsync(breadcrumb);
        }

        /// <summary>
        /// Renders a SITA RFQ card component
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="model">The RFQ card model containing card data</param>
        /// <returns>HTML content for the RFQ card</returns>
        public static async Task<IHtmlContent> SitaRfqCardAsync(this IHtmlHelper htmlHelper, SitaRfqCardModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Title))
            {
                return HtmlString.Empty;
            }

            return await htmlHelper.PartialAsync("~/Plugins/SITA.SupplierPortal/Views/Shared/Components/_SitaRfqCard.cshtml", model);
        }

        /// <summary>
        /// Renders a SITA filter controls component
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="model">The filter model containing filter configuration</param>
        /// <returns>HTML content for the filter controls</returns>
        public static async Task<IHtmlContent> SitaFilterAsync(this IHtmlHelper htmlHelper, SitaFilterModel model)
        {
            if (model == null)
            {
                return HtmlString.Empty;
            }

            return await htmlHelper.PartialAsync("~/Plugins/SITA.SupplierPortal/Views/Shared/Components/_SitaFilter.cshtml", model);
        }

        /// <summary>
        /// Renders a SITA page header component with breadcrumb and title
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="model">The page header model containing header configuration</param>
        /// <returns>HTML content for the page header</returns>
        public static async Task<IHtmlContent> SitaPageHeaderAsync(this IHtmlHelper htmlHelper, SitaPageHeaderModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Title))
            {
                return HtmlString.Empty;
            }

            return await htmlHelper.PartialAsync("~/Plugins/SITA.SupplierPortal/Views/Shared/Components/_SitaPageHeader.cshtml", model);
        }

        /// <summary>
        /// Creates and renders a simple SITA page header with title and description
        /// </summary>
        /// <param name="htmlHelper">The HTML helper instance</param>
        /// <param name="title">The page title</param>
        /// <param name="description">The page description</param>
        /// <param name="icon">Optional icon for the title</param>
        /// <returns>HTML content for the page header</returns>
        public static async Task<IHtmlContent> SitaSimplePageHeaderAsync(this IHtmlHelper htmlHelper,
            string title, string description = null, string icon = null)
        {
            var headerModel = SitaPageHeaderModel.Create(title, description, icon);
            return await htmlHelper.SitaPageHeaderAsync(headerModel);
        }

        // TODO: Add more SITA component extension methods here as we implement them
        // - SitaDataTableAsync  
        // - SitaStatusBadgeAsync
    }
}
