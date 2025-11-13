using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Extensions
{
    /// <summary>
    /// HTML helper extensions for SITA components
    /// </summary>
    public static class SitaHtmlExtensions
    {
        /// <summary>
        /// Renders a SITA data table component
        /// </summary>
        /// <param name="htmlHelper">The HTML helper</param>
        /// <param name="model">The data table model</param>
        /// <returns>HTML content for the data table</returns>
        public static async Task<IHtmlContent> SitaDataTableAsync(this IHtmlHelper htmlHelper, SitaDataTableModel model)
        {
            //return await htmlHelper.PartialAsync("~/Themes/eCatalogue/Views/Shared/_SitaDataTable.cshtml", model);
            return await htmlHelper.PartialAsync("~/Plugins/SITA.EvaluationPortal/Views/Shared/_SitaDataTable.cshtml",model);
        }
    }
}
