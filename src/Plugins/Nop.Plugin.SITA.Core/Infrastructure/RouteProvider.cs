using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.Core.Infrastructure
{
    /// <summary>
    /// Represents plugin route provider
    /// </summary>
    public partial class RouteProvider : IRouteProvider
    {
        /// <summary>
        /// Register routes
        /// </summary>
        /// <param name="endpointRouteBuilder">Route builder</param>
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            // Custom checkout validation routes
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.ValidateAllCheckoutData",
                pattern: "plugins/sita-core/customshoppingcart/validateallcheckoutdata",
                defaults: new { controller = "CustomShoppingCart", action = "ValidateAllCheckoutData" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.ValidateCheckoutAttributes",
                pattern: "plugins/sita-core/customshoppingcart/validatecheckoutattributes",
                defaults: new { controller = "CustomShoppingCart", action = "ValidateCheckoutAttributes" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.ValidatePreferentialGoals",
                pattern: "plugins/sita-core/customshoppingcart/validatepreferentialgoals",
                defaults: new { controller = "CustomShoppingCart", action = "ValidatePreferentialGoals" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.ValidateDateAttribute",
                pattern: "plugins/sita-core/customshoppingcart/validatedateattribute",
                defaults: new { controller = "CustomShoppingCart", action = "ValidateDateAttribute" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.ValidateDecimalAttribute",
                pattern: "plugins/sita-core/customshoppingcart/validatedecimalattribute",
                defaults: new { controller = "CustomShoppingCart", action = "ValidateDecimalAttribute" });

            endpointRouteBuilder.MapControllerRoute(
               name: "Plugin.SITA.Core.ValidateTimeAttribute",
               pattern: "plugins/sita-core/customshoppingcart/validatetimeattribute",
               defaults: new { controller = "CustomShoppingCart", action = "ValidateTimeAttribute" });

            // RFQ Management routes
            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.SaveRfq",
                pattern: "RfqManagement/SaveRfq",
                defaults: new { controller = "RfqManagement", action = "SaveRfq" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.GetSavedRfq",
                pattern: "RfqManagement/GetSavedRfq",
                defaults: new { controller = "RfqManagement", action = "GetSavedRfq" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.EditRfq",
                pattern: "RfqManagement/EditRfq",
                defaults: new { controller = "RfqManagement", action = "EditRfq" });

            endpointRouteBuilder.MapControllerRoute(
                name: "Plugin.SITA.Core.DeleteRfq",
                pattern: "RfqManagement/DeleteRfq",
                defaults: new { controller = "RfqManagement", action = "DeleteRfq" });
        }

        /// <summary>
        /// Gets a priority of route provider
        /// </summary>
        public int Priority => 0;
    }
}