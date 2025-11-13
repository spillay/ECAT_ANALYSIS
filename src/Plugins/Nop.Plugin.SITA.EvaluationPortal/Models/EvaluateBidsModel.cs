using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a model for evaluating bids for an RFQ
    /// </summary>
    public partial record EvaluateBidsModel : BaseNopModel
    {
        public EvaluateBidsModel()
        {
            Bids = new List<BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Gets or sets the RFQ reference
        /// </summary>
        public string RFQReference { get; set; }

        /// <summary>
        /// Gets or sets the Department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the projected budget
        /// </summary>
        public decimal ProjectedBudget { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets whether pre-evaluation has been completed
        /// NOTE: This property is deprecated as we're moving to manual wizard-based evaluation
        /// TODO: Remove this property once manual evaluation stages are fully implemented
        /// </summary>
        [Obsolete("Pre-evaluation is being replaced with manual wizard stages")]
        public bool PreEvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets whether pre-evaluation is in progress
        /// NOTE: This property is deprecated as we're moving to manual wizard-based evaluation
        /// TODO: Remove this property once manual evaluation stages are fully implemented
        /// </summary>
        [Obsolete("Pre-evaluation is being replaced with manual wizard stages")]
        public bool PreEvaluationInProgress { get; set; }

        /// <summary>
        /// Gets or sets the list of bids for evaluation
        /// </summary>
        public IList<BidEvaluationItemModel> Bids { get; set; }

        /// <summary>
        /// Gets or sets the total number of bids received
        /// </summary>
        public int TotalBids { get; set; }

        /// <summary>
        /// Gets or sets the number of qualified bids
        /// </summary>
        public int QualifiedBids { get; set; }

        /// <summary>
        /// Gets or sets the number of disqualified bids
        /// </summary>
        public int DisqualifiedBids { get; set; }

        /// <summary>
        /// Gets or sets whether all qualified bids have been evaluated
        /// </summary>
        public bool AllQualifiedBidsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets the current evaluation phase
        /// </summary>
        public int EvaluationPhase { get; set; }

        /// <summary>
        /// Gets or sets whether to show the wizard button (for parallel development)
        /// </summary>
        public bool ShowWizardButton { get; set; } = true;
    }

    /// <summary>
    /// Represents a bid item in the evaluation list
    /// </summary>
    public partial record BidEvaluationItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the bid ID
        /// </summary>
        public int BidId { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the bid reference
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the bid amount
        /// </summary>
        public decimal BidAmount { get; set; }

        /// <summary>
        /// Gets or sets the submission date
        /// </summary>
        public DateTime SubmissionDate { get; set; }

        /// <summary>
        /// Gets or sets the evaluation status
        /// </summary>
        public string EvaluationStatus { get; set; }

        /// <summary>
        /// Gets or sets whether the bid is qualified
        /// </summary>
        public bool IsQualified { get; set; }

        /// <summary>
        /// Gets or sets whether CSD verification passed
        /// </summary>
        public bool CSDPassed { get; set; }

        /// <summary>
        /// Gets or sets whether clauses verification passed
        /// </summary>
        public bool ClausesPassed { get; set; }

        /// <summary>
        /// Gets or sets the evaluation progress percentage
        /// </summary>
        public int ProgressPercentage { get; set; }

        /// <summary>
        /// Gets or sets whether this bid can be evaluated (qualified and not already completed)
        /// </summary>
        public bool CanStartEvaluation { get; set; }

        /// <summary>
        /// Gets or sets whether to show "View Reasons" button for disqualified bids
        /// </summary>
        public bool ShowViewReasons { get; set; }

        /// <summary>
        /// Gets or sets whether SBD declarations are correct (from IsSbdDeclarationsCorrect)
        /// </summary>
        public bool SBDEvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the SBD evaluation status for display (Pending, Verified, Rejected)
        /// </summary>
        public string SBDEvaluationStatus { get; set; } = "Pending";

        /// <summary>
        /// Gets or sets whether the bid declares compliance with SBD declarations
        /// </summary>
        public bool? IsSbdDeclarationsCorrect { get; set; }

        /// <summary>
        /// Gets or sets the compliance status with clauses (Compliant, Non-Compliant, or null if not evaluated)
        /// </summary>
        public string ComplyWithClauses { get; set; }

        /// <summary>
        /// Gets or sets whether special conditions are accepted by supplier
        /// </summary>
        public bool AcceptAllSpecialConditions { get; set; }

        /// <summary>
        /// Gets or sets the non-accepted conditions
        /// </summary>
        public string NonAcceptedConditions { get; set; }

        /// <summary>
        /// Gets or sets the alternative solution
        /// </summary>
        public string AlternativeSolution { get; set; }

        /// <summary>
        /// Gets or sets whether special conditions were accepted by evaluator
        /// </summary>
        public bool? SpecialConditionsAccepted { get; set; }

        /// <summary>
        /// Gets or sets special conditions evaluation status for display
        /// </summary>
        public string SpecialConditionsStatus { get; set; } = "Pending";

        /// <summary>
        /// Gets or sets the pricing score calculated using the formula
        /// </summary>
        public int PricingScore { get; set; }

        /// <summary>
        /// Gets or sets the preferential goals score (20% weight)
        /// </summary>
        public int PreferentialGoalsScore { get; set; }

        public DateTime? PreferentialGoalsEvaluationDate { get; set; }

        /// <summary>
        /// Gets or sets the final score (pricing + preferential goals)
        /// </summary>
        public int FinalScore { get; set; }

        /// <summary>
        /// Gets or sets the total technical score (for display purposes)
        /// </summary>
        public decimal TotalScore { get; set; }

        /// <summary>
        /// Gets or sets the rank based on final score
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// Gets or sets the technical evaluation score (0-100)
        /// </summary>
        public decimal TechnicalScore { get; set; }
    }
}
