using Nop.Plugin.SITA.Core.Domain;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Represents the manager dashboard model
    /// </summary>
    public partial record ManagerDashboardModel : BaseNopModel
    {
        public ManagerDashboardModel()
        {
            PendingRFQs = new List<ManagerRfqItemModel>();
        }

        /// <summary>
        /// Gets or sets the list of pending RFQs
        /// </summary>
        public IList<ManagerRfqItemModel> PendingRFQs { get; set; }

        /// <summary>
        /// Gets or sets the manager name
        /// </summary>
        public string ManagerName { get; set; }

        /// <summary>
        /// Gets or sets the total pending count
        /// </summary>
        public int TotalPendingCount { get; set; }

        /// <summary>
        /// Gets or sets filter status
        /// </summary>
        public string FilterStatus { get; set; }
    }

    /// <summary>
    /// Represents a single RFQ item in the manager dashboard
    /// </summary>
    public partial record ManagerRfqItemModel : BaseNopModel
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
        /// Gets or sets the buyer name
        /// </summary>
        public string BuyerName { get; set; }

        /// <summary>
        /// Gets or sets the buyer email
        /// </summary>
        public string BuyerEmail { get; set; }

        /// <summary>
        /// Gets or sets the submitted date
        /// </summary>
        public DateTime SubmittedForApprovalOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the RFQ status
        /// </summary>
        public RfqStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the status display text
        /// </summary>
        public string StatusText { get; set; }

        /// <summary>
        /// Gets or sets the budget amount
        /// </summary>
        public decimal? BudgetAmount { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime? ClosingDateUtc { get; set; }

        /// <summary>
        /// Gets or sets days pending
        /// </summary>
        public int DaysPending { get; set; }
    }
}
