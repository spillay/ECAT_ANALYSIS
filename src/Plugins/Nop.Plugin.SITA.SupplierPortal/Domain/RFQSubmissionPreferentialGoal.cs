using System;
using Nop.Core;
using Nop.Core.Domain.Media;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents a preferential goal response within an RFQ submission
    /// </summary>
    public class RFQSubmissionPreferentialGoal : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the preferential goal identifier (from SITA.Core)
        /// </summary>
        public int PreferentialGoalId { get; set; }

        /// <summary>
        /// Gets or sets the points claimed by the supplier for this goal
        /// </summary>
        public int ClaimedPoints { get; set; }

        /// <summary>
        /// Gets or sets the points awarded by the evaluator for this goal
        /// </summary>
        public int? AwardedPoints { get; set; }

        /// <summary>
        /// Gets or sets the download identifier for evidence file (nullable)
        /// </summary>
        public int? DownloadId { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this goal response was submitted
        /// </summary>
        public DateTime SubmittedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the date and time when evaluator awarded points (nullable)
        /// </summary>
        public DateTime? EvaluatedOnUtc { get; set; }

        /// <summary>
        /// Navigation property to the parent RFQ submission
        /// </summary>
        public virtual RFQSubmission RFQSubmission { get; set; }

        /// <summary>
        /// Navigation property to the evidence file download
        /// </summary>
        public virtual Download Download { get; set; }
    }
}
