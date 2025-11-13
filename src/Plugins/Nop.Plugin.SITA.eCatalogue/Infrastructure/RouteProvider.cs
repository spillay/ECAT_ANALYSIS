using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;
using Nop.Web.Infrastructure;

namespace Nop.Plugin.Sita.eCatalogue.Infrastructure;
/// <summary>
/// Represents plugin route provider
/// </summary>
public class RouteProvider : BaseRouteProvider, IRouteProvider
{
    
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        var lang = GetLanguageRoutePattern();
        
        //Override home page
        endpointRouteBuilder.MapControllerRoute(name: "Homepage",
            pattern: $"{lang}",
        defaults: new { controller = "ECatalogue", action = "Home" });
        endpointRouteBuilder.MapControllerRoute(name: "Homepage",
           pattern: "/",
           defaults: new { controller = "ECatalogue", action = "Home" });
   endpointRouteBuilder.MapControllerRoute(name: "Homepage",
   pattern: "",
          defaults: new { controller = "ECatalogue", action = "Home" });

        //shopping cart
      endpointRouteBuilder.MapControllerRoute(name: "ShoppingCart",
            pattern: $"{lang}/cart/",
          defaults: new { controller = "RFQCart", action = "Cart" });

        // Checkout route
        endpointRouteBuilder.MapControllerRoute(name: "eCatalogue.Checkout",
            pattern: "checkout/",
            defaults: new { controller = "Checkout", action = "Index" });

        // Budget API routes
        endpointRouteBuilder.MapControllerRoute(name: "BudgetApi.GetBudget",
    pattern: "BudgetApi/GetCurrentBudget",
          defaults: new { controller = "BudgetApi", action = "GetCurrentBudget" });

  // Preferential Goals API routes
        endpointRouteBuilder.MapControllerRoute(name: "PreferentialGoalsApi.Save",
     pattern: "PreferentialGoalsApi/SavePreferentialGoals",
     defaults: new { controller = "PreferentialGoalsApi", action = "SavePreferentialGoals" });

        endpointRouteBuilder.MapControllerRoute(name: "PreferentialGoalsApi.Get",
            pattern: "PreferentialGoalsApi/GetPreferentialGoals",
            defaults: new { controller = "PreferentialGoalsApi", action = "GetPreferentialGoals" });

        endpointRouteBuilder.MapControllerRoute(name: "PreferentialGoalsApi.Clear",
       pattern: "PreferentialGoalsApi/ClearPreferentialGoals",
            defaults: new { controller = "PreferentialGoalsApi", action = "ClearPreferentialGoals" });

 // RFQ Cart routes - NEW CONTROLLER with Status 100/110 (Saved/Edited)
        endpointRouteBuilder.MapControllerRoute(name: "RFQCart.GetSavedRfq",
     pattern: "RFQCart/GetSavedRfq",
   defaults: new { controller = "RFQCart", action = "GetSavedRfq" });

      endpointRouteBuilder.MapControllerRoute(name: "RFQCart.DeleteRfq",
            pattern: "RFQCart/DeleteRfq",
  defaults: new { controller = "RFQCart", action = "DeleteRfq" });

        // OLD RfqManagement routes - DEPRECATED (Status 10 Draft)
        // Keeping for backward compatibility but should migrate to RFQCart
        endpointRouteBuilder.MapControllerRoute(name: "RfqManagement.SaveRfq",
   pattern: "RfqManagement/SaveRfq",
            defaults: new { controller = "RfqManagement", action = "SaveRfq" });

    endpointRouteBuilder.MapControllerRoute(name: "RfqManagement.GetSavedRfq",
            pattern: "RfqManagement/GetSavedRfq",
    defaults: new { controller = "RfqManagement", action = "GetSavedRfq" });

      endpointRouteBuilder.MapControllerRoute(name: "RfqManagement.EditRfq",
    pattern: "RfqManagement/EditRfq",
     defaults: new { controller = "RfqManagement", action = "EditRfq" });

        endpointRouteBuilder.MapControllerRoute(name: "RfqManagement.DeleteRfq",
     pattern: "RfqManagement/DeleteRfq",
    defaults: new { controller = "RfqManagement", action = "DeleteRfq" });
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 5000;
}