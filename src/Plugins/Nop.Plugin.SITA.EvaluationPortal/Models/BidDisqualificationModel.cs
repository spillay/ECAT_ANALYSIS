using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents detailed disqualification information for a bid
    /// </summary>
    public partial record BidDisqualificationModel : BaseNopModel
    {
        public BidDisqualificationModel()
        {
            CSDIssues = new List<string>();
            ClauseViolations = new List<string>();
        }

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
        /// Gets or sets the bid submission date
        /// </summary>
        public DateTime SubmissionDate { get; set; }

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
        /// Gets or sets the list of CSD issues
        /// </summary>
        public IList<string> CSDIssues { get; set; }

        /// <summary>
        /// Gets or sets the list of clause violations
        /// </summary>
        public IList<string> ClauseViolations { get; set; }

        /// <summary>
        /// Gets or sets the disqualification date
        /// </summary>
        public DateTime DisqualifiedDate { get; set; }

        /// <summary>
        /// Gets or sets additional notes
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string RFQTitle { get; set; }
    }
}
