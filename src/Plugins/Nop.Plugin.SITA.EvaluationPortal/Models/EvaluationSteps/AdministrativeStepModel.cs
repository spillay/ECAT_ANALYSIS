using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.Shared;

namespace Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps
{
    /// <summary>
    /// Represents the Administrative Responsiveness step model
    /// </summary>
    public partial record AdministrativeStepModel : BaseNopModel
    {
        public AdministrativeStepModel()
        {
            Bids = new List<BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the list of bids for administrative evaluation
        /// </summary>
        public List<BidEvaluationItemModel> Bids { get; set; }

        /// <summary>
        /// Gets or sets the number of bids qualified in this step
        /// </summary>
        public int QualifiedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of bids disqualified in this step
        /// </summary>
        public int DisqualifiedCount { get; set; }

        /// <summary>
        /// Gets or sets whether all bids have been evaluated in this step
        /// </summary>
        public bool AllBidsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete and user can proceed
        /// </summary>
        public bool IsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets any step-specific instructions or notes
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets the data table model for bid display
        /// </summary>
        public SitaDataTableModel BidsTable { get; set; }

        public DateTime? AdministrativeEvaluationStartDate { get; set; }
    }
}
