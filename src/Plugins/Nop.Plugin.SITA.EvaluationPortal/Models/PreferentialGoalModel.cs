using Nop.Plugin.SITA.SupplierPortal.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Model for Preferential Goal data in the evaluation portal
    /// </summary>
    public class PreferentialGoalModel
    {
        /// <summary>
        /// Gets or sets the Preferential Goal ID
        /// </summary>
        public int PreferentialGoalId { get; set; }

        /// <summary>
        /// Gets or sets the Preferential Goal Name
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Preferential Goal Description
        /// </summary>
        public string Description { get; set; } = string.Empty;

        public string Percentage { get; set; }

        public int DownloadId { get; set; }

        public bool HasEvidence => DownloadId > 0;

        public DateTime? SubmittedOn { get; set; }

        public DateTime? EvaluatedOn { get; set; }

        /// <summary>
        /// Gets or sets the maximum points available for this goal
        /// </summary>
        public int MaxPoints { get; set; }

        /// <summary>
        /// Gets or sets the points claimed by the supplier
        /// </summary>
        public int ClaimedPoints { get; set; }

        /// <summary>
        /// Gets or sets the points awarded by the evaluator (nullable)
        /// </summary>
        public int? AwardedPoints { get; set; }

        /// <summary>
        /// Gets or sets the evidence file name (if any)
        /// </summary>
        public string EvidenceFileName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether this goal has been evaluated
        /// </summary>
        public bool IsEvaluated => EvaluatedOn != null;
    }
}