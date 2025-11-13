using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.ManagerPortal.Infrastructure
{
    /// <summary>
    /// Route provider for Manager Portal
    /// </summary>
    public partial class RouteProvider : IRouteProvider
    {
        public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
        {
            // Manager Portal Dashboard
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortal",
                pattern: "manager-portal",
                defaults: new { controller = "ManagerPortal", action = "Index" });

            // Pending Approvals List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalPendingApprovals",
                pattern: "manager-portal/pending-approvals",
                defaults: new { controller = "ManagerPortal", action = "PendingApprovals" });

            // Approved RFQs List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalApprovedRFQs",
                pattern: "manager-portal/approved-rfqs",
                defaults: new { controller = "ManagerPortal", action = "ApprovedRFQs" });

            // Published RFQs List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalPublishedRFQs",
                pattern: "manager-portal/published-rfqs",
                defaults: new { controller = "ManagerPortal", action = "PublishedRFQs" });

            // Rejected RFQs List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalRejectedRFQs",
                pattern: "manager-portal/rejected-rfqs",
                defaults: new { controller = "ManagerPortal", action = "RejectedRFQs" });

            // Cancelled RFQs List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalCancelledRFQs",
                pattern: "manager-portal/cancelled-rfqs",
                defaults: new { controller = "ManagerPortal", action = "CancelledRFQs" });

            // Under Evaluation RFQs List
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalUnderEvaluationRFQs",
                pattern: "manager-portal/under-evaluation",
                defaults: new { controller = "ManagerPortal", action = "UnderEvaluationRFQs" });

            // View RFQ Details
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalViewRFQ",
                pattern: "manager-portal/view/{id:int}",
                defaults: new { controller = "ManagerPortal", action = "ViewRFQ" });

            // Approve RFQ
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalApprove",
                pattern: "manager-portal/approve/{id:int}",
                defaults: new { controller = "ManagerPortal", action = "Approve" });

            // Reject RFQ
            endpointRouteBuilder.MapControllerRoute(
                name: "ManagerPortalReject",
                pattern: "manager-portal/reject",
                defaults: new { controller = "ManagerPortal", action = "Reject" });
        }

        public int Priority => 100;
    }
}
