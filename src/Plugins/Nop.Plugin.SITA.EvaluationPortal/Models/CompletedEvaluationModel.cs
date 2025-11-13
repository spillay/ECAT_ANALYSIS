using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a model for completed evaluations listing
    /// </summary>
    public partial record CompletedEvaluationModel : BaseNopModel
    {
        /// <summary>
        /// Ctor
        /// </summary>
        public CompletedEvaluationModel()
        {
            CompletedRFQs = new List<CompletedRFQModel>();
            FilterCriteria = new CompletedEvaluationFilterModel();
            SummaryStatistics = new CompletedEvaluationSummaryModel();
        }

        /// <summary>
        /// Gets or sets the list of RFQs with completed evaluations
        /// </summary>
        public IList<CompletedRFQModel> CompletedRFQs { get; set; }

        /// <summary>
        /// Gets or sets the filter criteria
        /// </summary>
        public CompletedEvaluationFilterModel FilterCriteria { get; set; }

        /// <summary>
        /// Gets or sets the summary statistics
        /// </summary>
        public CompletedEvaluationSummaryModel SummaryStatistics { get; set; }

        /// <summary>
        /// Gets or sets the total count of completed RFQs
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// Gets or sets the current page index
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// Gets or sets the page size
        /// </summary>
        public int PageSize { get; set; }
    }

    /// <summary>
    /// Represents a completed RFQ model
    /// </summary>
    public partial record CompletedRFQModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ reference number
        /// </summary>
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the department name
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the completion date
        /// </summary>
        public DateTime CompletionDate { get; set; }

        /// <summary>
        /// Gets or sets the total number of submissions
        /// </summary>
        public int TotalSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the total budget amount
        /// </summary>
        public decimal TotalBudget { get; set; }

        /// <summary>
        /// Gets or sets the number of qualified submissions
        /// </summary>
        public int QualifiedSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the winning supplier name
        /// </summary>
        public string WinningSupplier { get; set; }

        /// <summary>
        /// Gets or sets the winning bid amount
        /// </summary>
        public decimal? WinningBidAmount { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether reports are available
        /// </summary>
        public bool HasReports { get; set; }
    }

    /// <summary>
    /// Represents the filter criteria for completed evaluations
    /// </summary>
    public partial record CompletedEvaluationFilterModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the department filter
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the time period filter
        /// </summary>
        public string TimePeriod { get; set; }

        /// <summary>
        /// Gets or sets the search term
        /// </summary>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Gets or sets the completion date from
        /// </summary>
        public DateTime? CompletionDateFrom { get; set; }

        /// <summary>
        /// Gets or sets the completion date to
        /// </summary>
        public DateTime? CompletionDateTo { get; set; }
    }

    /// <summary>
    /// Represents summary statistics for completed evaluations
    /// </summary>
    public partial record CompletedEvaluationSummaryModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the total number of completed RFQs
        /// </summary>
        public int TotalCompletedRFQs { get; set; }

        /// <summary>
        /// Gets or sets the total value of completed RFQs
        /// </summary>
        public decimal TotalValue { get; set; }

        /// <summary>
        /// Gets or sets the average number of submissions per RFQ
        /// </summary>
        public decimal AverageSubmissionsPerRFQ { get; set; }

        /// <summary>
        /// Gets or sets the completion rate percentage
        /// </summary>
        public decimal CompletionRate { get; set; }

        /// <summary>
        /// Gets or sets the number of RFQs completed this month
        /// </summary>
        public int CompletedThisMonth { get; set; }
    }
}
