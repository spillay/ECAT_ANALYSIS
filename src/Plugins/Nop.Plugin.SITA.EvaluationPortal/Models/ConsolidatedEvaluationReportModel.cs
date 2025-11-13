using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the consolidated evaluation report model containing all evaluation stages
    /// </summary>
    public partial record ConsolidatedEvaluationReportModel : BaseNopModel
    {
        public ConsolidatedEvaluationReportModel()
        {
            AdministrativeResults = new List<AdministrativeEvaluationResultModel>();
            TechnicalResults = new List<TechnicalEvaluationResultModel>();
            SpecialConditionsResults = new List<SpecialConditionsEvaluationResultModel>();
            PricingResults = new List<PricingEvaluationResultModel>();
            PreferentialGoalsResults = new List<PreferentialGoalsEvaluationResultModel>();
            EvaluationSteps = new List<EvaluationStepSummaryModel>();
        }

        #region RFQ Information

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ reference number
        /// </summary>
        public string RFQReference { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Gets or sets the department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the projected budget
        /// </summary>
        public decimal ProjectedBudget { get; set; }

        #endregion

        #region Evaluation Overview

        /// <summary>
        /// Gets or sets the evaluation start date
        /// </summary>
        public DateTime EvaluationStartDate { get; set; }

        /// <summary>
        /// Gets or sets the evaluation completion date
        /// </summary>
        public DateTime? EvaluationCompletionDate { get; set; }

        /// <summary>
        /// Gets or sets the evaluator name
        /// </summary>
        public string EvaluatorName { get; set; }

        /// <summary>
        /// Gets or sets the total number of bids received
        /// </summary>
        public int TotalBidsReceived { get; set; }

        /// <summary>
        /// Gets or sets the number of qualified bids
        /// </summary>
        public int QualifiedBids { get; set; }

        /// <summary>
        /// Gets or sets the number of disqualified bids
        /// </summary>
        public int DisqualifiedBids { get; set; }

        /// <summary>
        /// Gets or sets the overall evaluation progress percentage
        /// </summary>
        public int ProgressPercentage { get; set; }

        #endregion

        #region Evaluation Step Results

        /// <summary>
        /// Gets or sets the administrative evaluation results for all bids
        /// </summary>
        public IList<AdministrativeEvaluationResultModel> AdministrativeResults { get; set; }

        /// <summary>
        /// Gets or sets the technical evaluation results for all bids
        /// </summary>
        public IList<TechnicalEvaluationResultModel> TechnicalResults { get; set; }

        /// <summary>
        /// Gets or sets the special conditions evaluation results for all bids
        /// </summary>
        public IList<SpecialConditionsEvaluationResultModel> SpecialConditionsResults { get; set; }

        /// <summary>
        /// Gets or sets the pricing evaluation results for all bids
        /// </summary>
        public IList<PricingEvaluationResultModel> PricingResults { get; set; }

        /// <summary>
        /// Gets or sets the preferential goals evaluation results for all bids
        /// </summary>
        public IList<PreferentialGoalsEvaluationResultModel> PreferentialGoalsResults { get; set; }

        #endregion

        #region Step Completion Status

        /// <summary>
        /// Gets or sets whether the administrative step is complete
        /// </summary>
        public bool IsAdministrativeStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the technical step is complete
        /// </summary>
        public bool IsTechnicalStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the special conditions step is complete
        /// </summary>
        public bool IsSpecialConditionsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the pricing step is complete
        /// </summary>
        public bool IsPricingStepComplete { get; set; }

        #endregion

        #region Final Results

        /// <summary>
        /// Gets or sets the recommended supplier name
        /// </summary>
        public string RecommendedSupplier { get; set; }

        /// <summary>
        /// Gets or sets the recommended bid amount
        /// </summary>
        public decimal? RecommendedBidAmount { get; set; }

        /// <summary>
        /// Gets or sets the recommended supplier's final score
        /// </summary>
        public decimal? RecommendedSupplierFinalScore { get; set; }

        /// <summary>
        /// Gets or sets the recommended supplier's rank
        /// </summary>
        public int? RecommendedSupplierRank { get; set; }

        /// <summary>
        /// Gets or sets the final recommendation notes
        /// </summary>
        public string RecommendationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation steps summary
        /// </summary>
        public IList<EvaluationStepSummaryModel> EvaluationSteps { get; set; }

        #endregion

        #region Report Generation

        /// <summary>
        /// Gets or sets the report generation date
        /// </summary>
        public DateTime ReportGeneratedDate { get; set; }

        /// <summary>
        /// Gets or sets the name of the person who generated the report
        /// </summary>
        public string GeneratedBy { get; set; }

        #endregion
    }

    /// <summary>
    /// Represents a summary of an evaluation step
    /// </summary>
    public partial record EvaluationStepSummaryModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the step number (1-4)
        /// </summary>
        public int StepNumber { get; set; }

        /// <summary>
        /// Gets or sets the step title
        /// </summary>
        public string StepTitle { get; set; }

        /// <summary>
        /// Gets or sets the step description
        /// </summary>
        public string StepDescription { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete
        /// </summary>
        public bool IsComplete { get; set; }

        /// <summary>
        /// Gets or sets the completion date
        /// </summary>
        public DateTime? CompletionDate { get; set; }

        /// <summary>
        /// Gets or sets the number of bids that passed this step
        /// </summary>
        public int BidsPassed { get; set; }

        /// <summary>
        /// Gets or sets the number of bids that failed this step
        /// </summary>
        public int BidsFailed { get; set; }
    }
}