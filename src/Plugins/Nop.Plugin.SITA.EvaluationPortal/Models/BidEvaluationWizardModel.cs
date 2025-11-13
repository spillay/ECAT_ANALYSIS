using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the bid evaluation wizard model
    /// </summary>
    public partial record BidEvaluationWizardModel : BaseNopModel
    {
        public BidEvaluationWizardModel()
        {

        }

        /// <summary>
        /// Gets or sets the RFQ ID being evaluated
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the Bid ID being evaluated
        /// </summary>
        public int BidId { get; set; }

        /// <summary>
        /// Gets or sets the current wizard step (1-2)
        /// </summary>
        public int CurrentStep { get; set; } = 1;

        /// <summary>
        /// Gets or sets the evaluator ID
        /// </summary>
        public int EvaluatorId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title for display
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Gets or sets the supplier name being evaluated
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the bid reference number
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the bid amount
        /// </summary>
        public decimal BidAmount { get; set; }

        // Step-specific data will be added later for each step

        // Step 1: SBD Documents Data
        /// <summary>
        /// Gets or sets whether SBD declarations are correct (maps to IsSbdDeclarationsCorrect)
        /// </summary>
        public bool SBDDocumentsVerified { get; set; }

        /// <summary>
        /// Gets or sets the SBD verification status for display
        /// </summary>
        public string SBDVerificationStatus { get; set; } = "Pending Review";

        /// <summary>
        /// Gets or sets rejection message (stored as EvaluationMessage, this is for UI binding)
        /// </summary>
        public string SBDRejectionMessage { get; set; }

        // Step 2: Preferential Goals Data
        /// <summary>
        /// Gets or sets whether preferential goals evaluation is complete
        /// </summary>
        public bool PreferentialGoalsEvaluated { get; set; }

        /// <summary>
        /// Gets or sets the preferential goals evaluation status
        /// </summary>
        public string PreferentialGoalsStatus { get; set; } = "Pending Review";

        /// <summary>
        /// Gets or sets the preferential goals score
        /// </summary>
        public decimal PreferentialGoalsScore { get; set; }

        /// <summary>
        /// Gets or sets preferential goals evaluation notes
        /// </summary>
        public string PreferentialGoalsNotes { get; set; }

        /// <summary>
        /// Gets or sets whether the evaluation is complete
        /// </summary>
        public bool IsCompleted { get; set; }

        /// <summary>
        /// Gets or sets the evaluation status
        /// </summary>
        public string EvaluationStatus { get; set; }
    }
}
