using Nop.Plugin.SITA.Core.Domain;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Represents the detailed RFQ model for manager review
    /// </summary>
    public partial record ManagerRfqDetailModel : BaseNopModel
    {
        /// <summary>
 /// Gets or sets the RFQ identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ description
        /// </summary>
        public string Description { get; set; }
        
        /// <summary>
        /// Gets or sets the buyer name
    /// </summary>
        public string BuyerName { get; set; }

        /// <summary>
        /// Gets or sets the buyer email
     /// </summary>
        public string BuyerEmail { get; set; }

     /// <summary>
        /// Gets or sets the manager name
        /// </summary>
        public string ManagerName { get; set; }

        /// <summary>
        /// Gets or sets the RFQ number
        /// </summary>
      public string RfqNumber { get; set; }
        
        /// <summary>
/// Gets or sets the department
        /// </summary>
      public string Department { get; set; }

        /// <summary>
        /// Gets or sets the buyer company
        /// </summary>
    public string BuyerCompany { get; set; }
        
        /// <summary>
        /// Gets or sets the status text
  /// </summary>
   public string StatusText { get; set; }
        
     /// <summary>
    /// Gets or sets the number of days pending
     /// </summary>
        public int DaysPending { get; set; }
        
        /// <summary>
    /// Gets or sets the urgency level
        /// </summary>
        public string UrgencyLevel { get; set; }
        
        /// <summary>
        /// Gets or sets the validity period
        /// </summary>
 public int ValidityPeriod { get; set; }
        
        /// <summary>
     /// Gets or sets the rejection reason
/// </summary>
      public string RejectionReason { get; set; }

        /// <summary>
      /// Gets or sets the province name
        /// </summary>
        public string ProvinceName { get; set; }

        /// <summary>
  /// Gets or sets the budget amount
 /// </summary>
   public decimal? BudgetAmount { get; set; }

        /// <summary>
   /// Gets or sets whether the manager can approve this RFQ
        /// </summary>
        public bool CanApprove { get; set; }

        /// <summary>
        /// Gets or sets whether the manager can reject this RFQ
     /// </summary>
        public bool CanReject { get; set; }

        /// <summary>
        /// Gets or sets the created date
    /// </summary>
        public DateTime CreatedOnUtc { get; set; }
        
        /// <summary>
        /// Gets or sets the closing date (nullable in case it's not set)
/// </summary>
      public DateTime? ClosingDateUtc { get; set; }
 
   /// <summary>
 /// Gets or sets the publication date (nullable in case it's not set)
    /// </summary>
        public DateTime? PublicationDateUtc { get; set; }
        
        /// <summary>
        /// Gets or sets the date when submitted for approval
        /// </summary>
        public DateTime SubmittedForApprovalOnUtc { get; set; }
        
      /// <summary>
        /// Gets or sets the date when approved (nullable in case it's not set)
 /// </summary>
        public DateTime? ApprovedOnUtc { get; set; }
        
        /// <summary>
      /// Gets or sets the date when rejected (nullable in case it's not set)
        /// </summary>
        public DateTime? RejectedOnUtc { get; set; }
      
        /// <summary>
 /// Gets or sets the RFQ status
      /// </summary>
        public RfqStatus Status { get; set; }
    }
}
