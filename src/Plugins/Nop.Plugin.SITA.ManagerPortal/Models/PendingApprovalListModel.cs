using Nop.Plugin.SITA.Core.Domain;
using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
/// <summary>
    /// Represents the pending approval list model
    /// </summary>
    public partial record PendingApprovalListModel : BaseNopModel
    {
        public PendingApprovalListModel()
        {
  RFQs = new List<PendingApprovalRfqModel>();
        }

        /// <summary>
        /// Gets or sets the list of RFQs pending approval
     /// </summary>
        public IList<PendingApprovalRfqModel> RFQs { get; set; }

        /// <summary>
        /// Gets or sets the manager name
        /// </summary>
        public string ManagerName { get; set; }

        /// <summary>
        /// Gets or sets the total count of pending RFQs
     /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the urgent count (> 7 days pending)
        /// </summary>
        public int UrgentCount { get; set; }

        /// <summary>
    /// Gets or sets the high priority count (> 5 days pending)
/// </summary>
        public int HighCount { get; set; }

     /// <summary>
        /// Gets or sets the medium priority count (> 3 days pending)
      /// </summary>
  public int MediumCount { get; set; }

 /// <summary>
        /// Gets or sets the normal priority count
        /// </summary>
        public int NormalCount { get; set; }
 }

    /// <summary>
    /// Represents a single RFQ in the pending approval list
    /// </summary>
    public partial record PendingApprovalRfqModel : BaseNopModel
    {
 /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
    public int Id { get; set; }

        /// <summary>
      /// Gets or sets the RFQ number
  /// </summary>
     public string RfqNumber { get; set; }

   /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ description
      /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the department
        /// </summary>
   public string Department { get; set; }

        /// <summary>
        /// Gets or sets the status
        /// </summary>
        public RfqStatus Status { get; set; }

     /// <summary>
        /// Gets or sets the status text
      /// </summary>
public string StatusText { get; set; }

        /// <summary>
        /// Gets or sets the buyer name
        /// </summary>
        public string BuyerName { get; set; }

        /// <summary>
     /// Gets or sets the buyer email
   /// </summary>
   public string BuyerEmail { get; set; }

        /// <summary>
        /// Gets or sets the buyer company
   /// </summary>
     public string BuyerCompany { get; set; }

     /// <summary>
        /// Gets or sets when the RFQ was submitted for approval
        /// </summary>
        public DateTime SubmittedForApprovalOnUtc { get; set; }

        /// <summary>
    /// Gets or sets the number of days pending
        /// </summary>
      public int DaysPending { get; set; }

   /// <summary>
        /// Gets or sets the urgency level
    /// </summary>
        public string UrgencyLevel { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        public DateTime? PublicationDateUtc { get; set; }

     /// <summary>
   /// Gets or sets the closing date
        /// </summary>
    public DateTime? ClosingDateUtc { get; set; }

        /// <summary>
        /// Gets or sets the budget amount
        /// </summary>
        public decimal? BudgetAmount { get; set; }

    /// <summary>
      /// Gets or sets the validity period in days
        /// </summary>
        public int ValidityPeriod { get; set; }

      /// <summary>
  /// Gets or sets when the RFQ was created
  /// </summary>
    public DateTime CreatedOnUtc { get; set; }
    }
}
