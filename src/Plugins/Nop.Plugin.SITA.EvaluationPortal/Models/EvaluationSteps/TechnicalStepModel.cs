using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;

namespace Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps
{
    /// <summary>
    /// Represents the Technical Mandatory Responsiveness step model
    /// </summary>
    public partial record TechnicalStepModel : BaseNopModel
    {
        public TechnicalStepModel()
        {
            Bids = new List<BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the list of qualified bids for technical evaluation (SBD Forms)
        /// </summary>
        public List<BidEvaluationItemModel> Bids { get; set; }

        /// <summary>
        /// Gets or sets the number of bids with verified SBD declarations
        /// </summary>
        public int VerifiedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bids with rejected SBD declarations
        /// </summary>
        public int RejectedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bids still pending SBD evaluation
        /// </summary>
        public int PendingCount { get; set; }

        /// <summary>
        /// Gets or sets whether all qualified bids have had their SBD forms evaluated
        /// </summary>
        public bool AllSBDFormsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete and user can proceed
        /// </summary>
        public bool IsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets any step-specific instructions or notes
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets whether to show SBD evaluation columns
        /// </summary>
        public bool ShowSBDColumns { get; set; } = true;

        /// <summary>
        /// Gets or sets the data table model for bid display
        /// </summary>
        /// 
        public DateTime? TechnicalEvaluationStartDate { get; set; }
        public SitaDataTableModel BidsTable { get; set; }
    }
}
