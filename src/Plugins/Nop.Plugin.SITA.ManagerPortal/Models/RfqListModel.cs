using Nop.Plugin.SITA.Core.Domain;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    public class RfqListModel
    {
        public RfqListModel()
        {
            RFQs = new List<RfqItemModel>();
  }

        public string ManagerName { get; set; }
        public string PageTitle { get; set; }
     public string PageDescription { get; set; }
        public List<RfqItemModel> RFQs { get; set; }
        public int TotalCount { get; set; }
    }

    public class RfqItemModel
    {
public int Id { get; set; }
        public string RfqNumber { get; set; }
     public string Title { get; set; }
     public string Description { get; set; }
        public string Department { get; set; }
        public RfqStatus Status { get; set; }
        public string StatusText { get; set; }
        
    // Buyer information
        public string BuyerName { get; set; }
        public string BuyerEmail { get; set; }
      public string BuyerCompany { get; set; }
        
     // Dates
        public DateTime? SubmittedForApprovalOnUtc { get; set; }
        public DateTime? ApprovedOnUtc { get; set; }
        public DateTime? RejectedOnUtc { get; set; }
 public DateTime? PublishedOnUtc { get; set; }
        public DateTime? CancelledDateUtc { get; set; }
        public DateTime? PublicationDateUtc { get; set; }
     public DateTime? ClosingDateUtc { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        
        // Days counters
        public int DaysPending { get; set; }
        public int DaysApproved { get; set; }
        public int DaysRejected { get; set; }
        public int DaysPublished { get; set; }
        public int DaysCancelled { get; set; }
        public int DaysUntilClosing { get; set; }
        
    // Additional fields
        public string RejectionReason { get; set; }
        public int ValidityPeriod { get; set; }
        public decimal? BudgetAmount { get; set; }
    }
}
