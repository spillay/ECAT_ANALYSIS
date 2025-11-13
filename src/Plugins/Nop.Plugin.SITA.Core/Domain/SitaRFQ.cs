using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;

namespace Nop.Plugin.SITA.Core.Domain
{
    ///// <summary>
    ///// Represents the supplier selection mode
    ///// </summary>
    //public enum SupplierSelectionMode
    //{
    //    /// <summary>
    //    /// Invite all suppliers in the province
    //    /// </summary>
    //    AllSuppliers = 0,

    //    /// <summary>
    //    /// Use rotation to select a specific number of suppliers
    //    /// </summary>
    //    SupplierRotation = 1
    //}
    /// <summary>
    /// Represents an RFQ (Request for Quotation) entity
    /// </summary>
    [Table("SitaRFQ")]
    public partial class SitaRFQ : BaseEntity
    {
        public string RfqNumber { get; set; }
        // 20251111: THIS WAS REMOVED TO ENSURE NO CHECKS IS DONE FROM THE MODEL ---> [Required]
        public string Title { get; set; }
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the RFQ status identifier
        /// </summary>
        public int StatusId { get; set; }

        public DateTime CreatedOnUtc { get; set; }
        public DateTime? PublicationDateUtc { get; set; }
        public DateTime? PublishedOnUtc { get; set; }
        public DateTime? ClosingDateUtc { get; set; }
        public DateTime? CancelledDateUtc { get; set; }
        public string? CancellationReason { get; set; }
        public int? CancelledByUser { get; set; } // Customer.Id
        
        /// <summary>
        /// Gets or sets whether a briefing session is required (Yes/No)
        /// </summary>
        public string BriefingSessionRequired { get; set; }
        public DateTime? BriefingDateUtc { get; set; }

        /// <summary>
        /// Gets or sets the scoring model identifier
        /// </summary>
        
        public int ScoringModelId { get; set; }
        [Required]
        public int ValidityPeriod { get; set; }
        public string Department { get; set; }
        public int ProvinceId { get; set; } // References StateProvince.Id
        public int CreatedBy { get; set; } // Customer.Id
        public int OrderId { get; set; } // References Order.Id
        public bool IsActive { get; set; }
        public int RecommendedBidSubmissionId { get; set; } // SupplierPortal.RFQSubmission.Id
        public DateTime? EvaluationStartedOnUtc { get; set; }
        public DateTime? EvaluationCompletedOnUtc { get; set; }
        public int? EvaluatedBy { get; set; } // Customer.Id
        public bool IsEvaluationAcknowledged { get; set; }
        public bool? IsAwarded { get; set; }
        public string? NotAwardedReason { get; set; }
        public DateTime? AwardedOnUtc { get; set; }
        public int? AwardedToSupplierId { get; set; } // Supplier (Customer.Id)
        public int? AwardedBy { get; set; } // Customer.Id

        /// <summary>
        /// Optional reference to a NopCommerce Download record containing the award letter
        /// </summary>
        public int? AwardLetterDownloadId { get; set; }
        
        /// <summary>
        /// Final award amount recorded when an RFQ is awarded
        /// </summary>
        public decimal? AwardAmount { get; set; }

        /// <summary>
        /// Approved budget amount recorded when an RFQ is created
        /// </summary>
        public decimal? ApprovedBudget { get; set; }

        /// <summary>
        /// Gets or sets the supplier selection mode (All=0, Rotation=1)
        /// </summary>
        public int SupplierSelectionMode { get; set; }

        /// <summary>
        /// Gets or sets the number of suppliers to select when using rotation mode
        /// Only applicable when SupplierSelectionMode = Rotation
        /// </summary>
        public int? RotationSupplierCount { get; set; }

        /// <summary>
        /// Gets or sets when the RFQ was submitted for manager approval
        /// </summary>
        public DateTime? SubmittedForApprovalOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the manager who should approve this RFQ (Customer.Id)
        /// </summary>
        public int? SubmittedToManagerId { get; set; }

        /// <summary>
        /// Gets or sets the manager who approved this RFQ (Customer.Id)
        /// </summary>
        public int? ApprovedByManagerId { get; set; }

        /// <summary>
        /// Gets or sets when the RFQ was approved by a manager
        /// </summary>
        public DateTime? ApprovedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets when the RFQ was rejected by a manager
        /// </summary>
        public DateTime? RejectedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the reason for rejecting the RFQ
        /// </summary>
        public string? RejectionReason { get; set; }

        /// <summary>
        /// Gets or sets whether the RFQ was edited after manager approval
        /// </summary>
        public bool IsEditedAfterApproval { get; set; }

        /// <summary>
        /// Gets or sets the RFQ status
        /// </summary>
        public RfqStatus Status
        {
            get => (RfqStatus)StatusId;
            set => StatusId = (int)value;
        }

        /// <summary>
        /// Gets or sets the scoring model
        /// </summary>
        public ScoringModel ScoringModel
        {
            get => (ScoringModel)ScoringModelId;
            set => ScoringModelId = (int)value;
        }

        public string ScoringModelDisplay
        {
            get
            {
                return ScoringModel switch
                {
                    ScoringModel.Model8020 => "80/20",
                    ScoringModel.Model9010 => "90/10",
                    _ => "Unknown",
                };
            }
        }

        /// <summary>
        /// Gets or sets the supplier selection mode as enum
        /// </summary>
        public SupplierSelectionMode SupplierSelectionModeEnum
        {
            get => (SupplierSelectionMode)SupplierSelectionMode;
            set => SupplierSelectionMode = (int)value;
        }
        public string SpecialCondition { get; set; }
        }
}
