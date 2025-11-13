using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Models
{
    /// <summary>
    /// Represents an RFQ model
    /// </summary>
    public partial record RfqModel : BaseNopEntityModel
    {
        #region Ctor

        public RfqModel()
        {

        }

        #endregion

        #region Properties

        public string RfqNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public RfqStatus Status { get; set; }
        public string StatusName { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? PublicationDateUtc { get; set; }
        public DateTime? PublishedOnUtc { get; set; }
        public DateTime? ClosingDateUtc { get; set; }
        public DateTime? CancelledDateUtc { get; set; }
        public string CancellationReason { get; set; }
        public int? CancelledByUser { get; set; }
        public string BriefingSessionRequired { get; set; }
        public DateTime? BriefingDateUtc { get; set; }
        public ScoringModel ScoringModel { get; set; }
        public string ScoringModelName { get; set; }
        public int ValidityPeriod { get; set; }
        public string Department { get; set; }
        public int ProvinceId { get; set; }
        public string ProvinceName { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedByName { get; set; }
        public int OrderId { get; set; }
        public bool IsActive { get; set; }

        public SupplierSelectionMethod SupplierSelectionMethod { get; set; }
        public string SupplierSelectionMethodName { get; set; }

        public int? SupplierRotationCount { get; set; }

        /// <summary>
        /// Approved budget amount for this RFQ
        /// </summary>
        public decimal? ApprovedBudget { get; set; }

        /// <summary>
        /// Award amount when RFQ is awarded
        /// </summary>
        public decimal? AwardAmount { get; set; }

        /// <summary>
        /// Recommended bid submission ID
        /// </summary>
        public int RecommendedBidSubmissionId { get; set; }

        /// <summary>
        /// Evaluation start date
        /// </summary>
        public DateTime? EvaluationStartedOnUtc { get; set; }

        /// <summary>
        /// Evaluation completion date
        /// </summary>
        public DateTime? EvaluationCompletedOnUtc { get; set; }

        /// <summary>
        /// User who evaluated the RFQ
        /// </summary>
        public int? EvaluatedBy { get; set; }
        public string EvaluatedByName { get; set; }

        /// <summary>
        /// Whether evaluation results are acknowledged
        /// </summary>
        public bool IsEvaluationAcknowledged { get; set; }

        /// <summary>
        /// Whether RFQ was awarded
        /// </summary>
        public bool? IsAwarded { get; set; }

        /// <summary>
        /// Reason for not awarding
        /// </summary>
        public string NotAwardedReason { get; set; }

        /// <summary>
        /// Date RFQ was awarded
        /// </summary>
        public DateTime? AwardedOnUtc { get; set; }

        /// <summary>
        /// Supplier ID who won the award
        /// </summary>
        public int? AwardedToSupplierId { get; set; }
        public string AwardedToSupplierName { get; set; }

        /// <summary>
        /// User who awarded the RFQ
        /// </summary>
        public int? AwardedBy { get; set; }
        public string AwardedByName { get; set; }

        /// <summary>
        /// Award letter download ID
        /// </summary>
        public int? AwardLetterDownloadId { get; set; }

        /// <summary>
        /// Date submitted for manager approval
        /// </summary>
        public DateTime? SubmittedForApprovalOnUtc { get; set; }

        /// <summary>
        /// Manager who should approve this RFQ
        /// </summary>
        public int? SubmittedToManagerId { get; set; }
        public string SubmittedToManagerName { get; set; }

        /// <summary>
        /// Manager who approved this RFQ
        /// </summary>
        public int? ApprovedByManagerId { get; set; }
        public string ApprovedByManagerName { get; set; }

        /// <summary>
        /// Date approved by manager
        /// </summary>
        public DateTime? ApprovedOnUtc { get; set; }

        /// <summary>
        /// Date rejected by manager
        /// </summary>
        public DateTime? RejectedOnUtc { get; set; }

        /// <summary>
        /// Reason for manager rejection
        /// </summary>
        public string RejectionReason { get; set; }

        /// <summary>
        /// Whether RFQ was edited after manager approval
        /// </summary>
        public bool IsEditedAfterApproval { get; set; }

        #endregion
    }
}
