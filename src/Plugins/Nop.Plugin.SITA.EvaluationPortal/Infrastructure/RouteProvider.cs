using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.EvaluationPortal.Infrastructure;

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
        // Evaluation Portal Dashboard
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortal",
            pattern: "evaluation-portal",
            defaults: new { controller = "EvaluationPortal", action = "Index" });

        // Evaluation Portal Screening Report
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalScreeningReport",
            pattern: "evaluation-portal/screening-report",
            defaults: new { controller = "EvaluationPortal", action = "ScreeningReport" });

        // Evaluation Portal Evaluation
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalEvaluation",
            pattern: "evaluation-portal/evaluation",
            defaults: new { controller = "EvaluationPortal", action = "Evaluation" });

        // Evaluation Portal Evaluate Bids
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalEvaluateBids",
            pattern: "evaluation-portal/evaluate-bids/{rfqId:int}",
            defaults: new { controller = "EvaluationPortal", action = "EvaluateBids" });

        // Evaluation Portal Review Submissions
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalReviewSubmissions",
            pattern: "evaluation-portal/review-submissions/{rfqId:int}",
            defaults: new { controller = "EvaluationPortal", action = "ReviewSubmissions" });

        // Evaluation Portal Screening Report Detail
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalScreeningReportDetail",
            pattern: "evaluation-portal/screening-report-detail/{rfqId:int}",
            defaults: new { controller = "EvaluationPortal", action = "ScreeningReportDetail" });

        // Evaluation Portal Bid Evaluation Wizard (with step)
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalBidEvaluationWizardWithStep",
            pattern: "evaluation-portal/evaluate-bid/{rfqId:int}/bid/{bidId:int}/step/{step:int}",
            defaults: new { controller = "EvaluationPortal", action = "BidEvaluationWizard" });

        // Evaluation Portal Bid Evaluation Wizard (without step - defaults to 1)
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalBidEvaluationWizard",
            pattern: "evaluation-portal/evaluate-bid/{rfqId:int}/bid/{bidId:int}",
            defaults: new { controller = "EvaluationPortal", action = "BidEvaluationWizard", step = 1 });

        // Evaluation Portal Evaluate Single Bid
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalEvaluateBid",
            pattern: "evaluation-portal/evaluate-bid/{bidSubmissionId:int}",
            defaults: new { controller = "EvaluationPortal", action = "EvaluateBid" });

        // Evaluation Portal Administrative Evaluation Actions
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalStartAdministrativeEvaluation",
            pattern: "evaluation-portal/start-administrative-evaluation",
            defaults: new { controller = "EvaluationPortal", action = "StartAdministrativeEvaluation" });

        // Alternative route matching MVC pattern (for backward compatibility with JavaScript)
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalActions",
            pattern: "EvaluationPortal/{action}",
            defaults: new { controller = "EvaluationPortal" },
            constraints: new { action = "(StartAdministrativeEvaluation|StartTechnicalEvaluation|StartContractVerification|StartPricingCalculation)" });

        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalStartTechnicalEvaluation",
            pattern: "evaluation-portal/start-technical-evaluation",
            defaults: new { controller = "EvaluationPortal", action = "StartTechnicalEvaluation" });

        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalStartContractVerification",
            pattern: "evaluation-portal/start-contract-verification",
            defaults: new { controller = "EvaluationPortal", action = "StartContractVerification" });

        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationPortalStartPricingCalculation",
            pattern: "evaluation-portal/start-pricing-calculation",
            defaults: new { controller = "EvaluationPortal", action = "StartPricingCalculation" });

        // EvaluationWizard Routes - More specific routes first
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationWizardWithStep",
            pattern: "evaluation-wizard/{rfqId:int}/step/{step:int}",
            defaults: new { controller = "EvaluationWizard", action = "Index" });

        // EvaluationWizard AJAX Actions - specific actions
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationWizardActions",
            pattern: "evaluation-wizard/{action}",
            defaults: new { controller = "EvaluationWizard" },
            constraints: new { action = "(StartAdministrativeEvaluationWizard|SaveTechnicalEvaluation|SaveSpecialConditionsEvaluation|GetTechnicalEvaluationScores|GetSpecialConditionsEvaluation)" });

        // EvaluationWizard - Main route (should be last)
        endpointRouteBuilder.MapControllerRoute(
            name: "EvaluationWizard",
            pattern: "evaluation-wizard/{rfqId:int}",
            defaults: new { controller = "EvaluationWizard", action = "Index", step = 1 });
    }

    /// <summary>
    /// Gets a priority of route provider
    /// </summary>
    public int Priority => 0;
}
