using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;

namespace Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps
{
    /// <summary>
    /// Represents the Special Conditions Verification step model
    /// </summary>
    public partial record SpecialConditionsStepModel : BaseNopModel
    {
        public SpecialConditionsStepModel()
        {
            Bids = new List<Models.BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the list of bids that passed technical evaluation for special conditions review
        /// </summary>
        public List<Models.BidEvaluationItemModel> Bids { get; set; }

        /// <summary>
        /// Gets or sets the number of bids with accepted special conditions
        /// </summary>
        public int AcceptedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bids with rejected special conditions
        /// </summary>
        public int RejectedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bids still pending special conditions evaluation
        /// </summary>
        public int PendingCount { get; set; }

        /// <summary>
        /// Gets or sets whether all qualified bids have had their special conditions evaluated
        /// </summary>
        public bool AllSpecialConditionsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete and user can proceed
        /// </summary>
        public bool IsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets any step-specific instructions or notes
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets whether to show special conditions evaluation columns
        /// </summary>
        public bool ShowSpecialConditionsColumns { get; set; } = true;

        /// <summary>
        /// Gets or sets whether to show supplier response details
        /// </summary>
        public bool ShowSupplierResponses { get; set; } = true;

        /// <summary>
        /// Gets or sets the data table model for bid display
        /// </summary>
        public SitaDataTableModel BidsTable { get; set; }
    }
}
