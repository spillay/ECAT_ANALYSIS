using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a model for RFQs with evaluations in progress
    /// </summary>
    public partial record EvaluationInProgressModel : BaseNopModel
    {
        public EvaluationInProgressModel()
        {
            InProgressRFQs = new List<RFQEvaluationProgressModel>();
            FilterCriteria = new InProgressFilterModel();
            SummaryStatistics = new InProgressSummaryModel();
        }

        /// <summary>
        /// Gets or sets the list of RFQs with evaluations in progress
        /// </summary>
        public IList<RFQEvaluationProgressModel> InProgressRFQs { get; set; }

        /// <summary>
        /// Gets or sets the filter criteria
        /// </summary>
        public InProgressFilterModel FilterCriteria { get; set; }

        /// <summary>
        /// Gets or sets the summary statistics
        /// </summary>
        public InProgressSummaryModel SummaryStatistics { get; set; }
    }

    /// <summary>
    /// Represents an RFQ with evaluation in progress
    /// </summary>
    public partial record RFQEvaluationProgressModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the RFQ number/reference
        /// </summary>
        public string RFQNumber { get; set; }

        /// <summary>
        /// Gets or sets the department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        public DateTime PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the projected budget
        /// </summary>
        public decimal ProjectedBudget { get; set; }

        /// <summary>
        /// Gets or sets the total number of submissions
        /// </summary>
        public int TotalSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the number of evaluated submissions
        /// </summary>
        public int EvaluatedSubmissions { get; set; }

        /// <summary>
        /// Gets the evaluation progress percentage
        /// </summary>
        public decimal ProgressPercentage => TotalSubmissions > 0 ? (decimal)EvaluatedSubmissions / TotalSubmissions * 100 : 0;

        /// <summary>
        /// Gets the progress category for filtering
        /// </summary>
        public string ProgressCategory
        {
            get
            {
                var percentage = ProgressPercentage;
                return percentage switch
                {
                    <= 25 => "just-started",
                    <= 75 => "in-progress",
                    _ => "almost-complete"
                };
            }
        }

        /// <summary>
        /// Gets or sets the created date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }
    }

    /// <summary>
    /// Filter criteria for in-progress evaluations
    /// </summary>
    public class InProgressFilterModel
    {
        /// <summary>
        /// Gets or sets the department filter
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the progress filter
        /// </summary>
        public string Progress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the search term
        /// </summary>
        public string SearchTerm { get; set; } = string.Empty;

        /// <summary>
        /// Checks if any filters are applied
        /// </summary>
        public bool HasFilters =>
            !string.IsNullOrEmpty(Department) ||
            !string.IsNullOrEmpty(Progress) ||
            !string.IsNullOrEmpty(SearchTerm);
    }

    /// <summary>
    /// Summary statistics for in-progress evaluations
    /// </summary>
    public class InProgressSummaryModel
    {
        /// <summary>
        /// Gets or sets the total number of RFQs in progress
        /// </summary>
        public int TotalInProgressRFQs { get; set; }

        /// <summary>
        /// Gets or sets the total number of submissions being evaluated
        /// </summary>
        public int TotalSubmissionsInProgress { get; set; }

        /// <summary>
        /// Gets or sets the total number of completed evaluations
        /// </summary>
        public int TotalEvaluatedSubmissions { get; set; }

        /// <summary>
        /// Gets the overall progress percentage
        /// </summary>
        public decimal OverallProgressPercentage =>
            TotalSubmissionsInProgress > 0 ?
            (decimal)TotalEvaluatedSubmissions / TotalSubmissionsInProgress * 100 : 0;
    }
}
