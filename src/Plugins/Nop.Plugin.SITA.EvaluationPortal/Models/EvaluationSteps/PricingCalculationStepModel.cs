using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;

namespace Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps
{
    /// <summary>
    /// Represents the Pricing Calculation step model
    /// </summary>
    public partial record PricingCalculationStepModel : BaseNopModel
    {
        public PricingCalculationStepModel()
        {
            Bids = new List<BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the list of bids that passed all previous evaluations for pricing calculation
        /// </summary>
        public List<BidEvaluationItemModel> Bids { get; set; }

        /// <summary>
        /// Gets or sets the lowest bid amount for pricing calculation
        /// </summary>
        public decimal LowestBidAmount { get; set; }

        /// <summary>
        /// Gets or sets the highest bid amount for reference
        /// </summary>
        public decimal HighestBidAmount { get; set; }

        /// <summary>
        /// Gets or sets the average bid amount for reference
        /// </summary>
        public decimal AverageBidAmount { get; set; }

        /// <summary>
        /// Gets or sets whether pricing calculation has been completed
        /// </summary>
        public bool PricingCalculationCompleted { get; set; }

        /// <summary>
        /// Gets or sets whether preferential goals have been evaluated
        /// </summary>
        public bool IsPreferentialGoalsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete
        /// </summary>
        public bool IsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets any step-specific instructions or notes
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets whether to show pricing columns (scores, ranks)
        /// </summary>
        public bool ShowPricingColumns { get; set; } = true;

        /// <summary>
        /// Gets or sets whether to show the calculation formula information
        /// </summary>
        public bool ShowCalculationInfo { get; set; } = true;

        /// <summary>
        /// Gets the pricing calculation formula for display
        /// </summary>
        public string CalculationFormula => "Ps = 80 × (1 - (Pt - Pmin) / Pmin)";

        /// <summary>
        /// Gets the formula explanation for display
        /// </summary>
        public string FormulaExplanation => "Where: Ps = Points scored, Pt = Price of tender, Pmin = Lowest acceptable price";

        public SitaDataTableModel BidsTable { get; set; }
    }
}
