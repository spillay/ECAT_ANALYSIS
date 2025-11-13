using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the bid pre-evaluation result model
    /// </summary>
    public partial record BidPreEvaluationModel : BaseNopModel
    {
        public BidPreEvaluationModel()
        {

        }

        /// <summary>
        /// Gets or sets the Bid ID
        /// </summary>
        public int BidId { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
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

        /// <summary>
        /// Gets or sets the bid submission date
        /// </summary>
        public DateTime SubmissionDate { get; set; }

        /// <summary>
        /// Gets or sets whether the bid is qualified for manual evaluation
        /// </summary>
        public bool IsQualified { get; set; }

        /// <summary>
        /// Gets or sets the overall pre-evaluation status
        /// </summary>
        public string PreEvaluationStatus { get; set; }

        // CSD Status Results (Pre-Evaluation)
        /// <summary>
        /// Gets or sets whether CSD evaluation passed
        /// </summary>
        public bool CSDPassed { get; set; }

        /// <summary>
        /// Gets or sets the CSD evaluation result
        /// </summary>
        public string CSDResult { get; set; }

        /// <summary>
        /// Gets or sets CSD disqualification reason if failed
        /// </summary>
        public string CSDDisqualificationReason { get; set; }

        // Clauses Compliance Results (Pre-Evaluation)
        /// <summary>
        /// Gets or sets whether clauses evaluation passed
        /// </summary>
        public bool ClausesPassed { get; set; }

        /// <summary>
        /// Gets or sets the clauses evaluation result
        /// </summary>
        public string ClausesResult { get; set; }

        /// <summary>
        /// Gets or sets clauses disqualification reason if failed
        /// </summary>
        public string ClausesDisqualificationReason { get; set; }

        /// <summary>
        /// Gets or sets the pre-evaluation date
        /// </summary>
        public DateTime PreEvaluationDate { get; set; } = DateTime.Now;
    }
}
