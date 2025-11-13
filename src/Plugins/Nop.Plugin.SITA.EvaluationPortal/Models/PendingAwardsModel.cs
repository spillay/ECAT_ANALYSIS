using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Model for the Pending Awards view containing RFQs that are ready to be awarded
    /// </summary>
    public partial record PendingAwardsModel : BaseNopModel
    {
        public PendingAwardsModel()
        {
            Awards = new List<EvaluationReportItemModel>();
            FilterCriteria = new ReportsFilterModel();
        }

        /// <summary>
        /// List of RFQs pending award
        /// </summary>
        public IList<EvaluationReportItemModel> Awards { get; set; }

        /// <summary>
        /// Current filter criteria (reuse ReportsFilterModel for parity)
        /// </summary>
        public ReportsFilterModel FilterCriteria { get; set; }

        // Award-related fields copied from SitaRFQ domain (exposed here for display and binding)

        /// <summary>
        /// Recommended submission id (if any)
        /// </summary>
        public int RecommendedBidSubmissionId { get; set; }

        /// <summary>
        /// Evaluation started timestamp (UTC)
        /// </summary>
        public DateTime? EvaluationStartedOnUtc { get; set; }

        /// <summary>
        /// Evaluation completed timestamp (UTC)
        /// </summary>
        public DateTime? EvaluationCompletedOnUtc { get; set; }

        /// <summary>
        /// User id who evaluated
        /// </summary>
        public int? EvaluatedBy { get; set; }

        /// <summary>
        /// Whether the evaluation has been acknowledged by procurement
        /// </summary>
        public bool IsEvaluationAcknowledged { get; set; }

        /// <summary>
        /// Whether the RFQ has been awarded (nullable until decision)
        /// </summary>
        public bool? IsAwarded { get; set; }

        /// <summary>
        /// Reason when not awarded
        /// </summary>
        public string NotAwardedReason { get; set; }

        /// <summary>
        /// Award timestamp (UTC)
        /// </summary>
        public DateTime? AwardedOnUtc { get; set; }

        /// <summary>
        /// Supplier id awarded to
        /// </summary>
        public int? AwardedToSupplierId { get; set; }

        /// <summary>
        /// User id who performed award
        /// </summary>
        public int? AwardedBy { get; set; }

        /// <summary>
        /// Supplier classification id awarded
        /// </summary>
        public int? AwardedSupplierClassificationId { get; set; }

        /// <summary>
        /// Total number of items
        /// </summary>
        public int TotalItems { get; set; }

        /// <summary>
        /// Current page number
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// Total pages
        /// </summary>
        public int TotalPages { get; set; }
    }
}
