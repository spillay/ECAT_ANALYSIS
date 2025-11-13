using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.SupplierPortal.Infrastructure;

/// <summary>
/// Represents plugin route provider
/// </summary>
public class RouteProvider : IRouteProvider
{
    /// <summary>
    /// Register routes
    /// </summary>
    /// <param name="endpointRouteBuilder">Route builder</param>
    public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
    {
        // Supplier Portal Dashboard
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierPortal",
            pattern: "supplier-portal",
            defaults: new { controller = "SupplierPortal", action = "Index" });

        // Supplier Newly Published RFQs
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierNewlyPublishedRFQs",
            pattern: "supplier-portal/newly-published-rfqs",
            defaults: new { controller = "SupplierPortal", action = "NewlyPublishedRFQs" });

        // Supplier RFQs
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierRFQs",
            pattern: "supplier-portal/rfqs",
            defaults: new { controller = "SupplierPortal", action = "RFQs" });

        // Supplier Pending Submissions
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierPendingSubmissions",
            pattern: "supplier-portal/pending-submissions",
            defaults: new { controller = "SupplierPortal", action = "PendingSubmissions" });

        // Supplier Submitted Bids
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierSubmittedBids",
            pattern: "supplier-portal/submitted-bids",
            defaults: new { controller = "SupplierPortal", action = "SubmittedBids" });

        // Supplier Reports
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierReports",
            pattern: "supplier-portal/reports",
            defaults: new { controller = "SupplierPortal", action = "Reports" });

        // RFQ Details
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierRFQDetails",
            pattern: "supplier-portal/rfq/{id:int}",
            defaults: new { controller = "SupplierPortal", action = "RFQDetails" });

        // Submit Bid
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierSubmitBid",
            pattern: "supplier-portal/rfq/{rfqId:int}/submit-bid",
            defaults: new { controller = "SupplierPortal", action = "SubmitBid" });

        // Acknowledge RFQ (AJAX)
        endpointRouteBuilder.MapControllerRoute(
            name: "SupplierAcknowledgeRFQ",
            pattern: "supplier-portal/acknowledge-rfq",
            defaults: new { controller = "SupplierPortal", action = "AcknowledgeRFQ" });
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;
}