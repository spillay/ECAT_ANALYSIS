using Nop.Plugin.SITA.SupplierPortal.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Model for the PendingEvaluation view containing all required data
    /// </summary>
    public class PendingEvaluationModel
    {
        public PendingEvaluationModel()
        {
            RFQs = new List<RFQEvaluationCardModel>();
            SummaryStatistics = new EvaluationSummaryModel();
        }

        /// <summary>
        /// List of RFQs pending evaluation
        /// </summary>
        public IList<RFQEvaluationCardModel> RFQs { get; set; }

        /// <summary>
        /// Summary statistics for the dashboard
        /// </summary>
        public EvaluationSummaryModel SummaryStatistics { get; set; }

        /// <summary>
        /// Current filter criteria
        /// </summary>
        public PendingEvaluationFilterModel FilterCriteria { get; set; } = new PendingEvaluationFilterModel();
    }

    /// <summary>
    /// Model for RFQ card display in evaluation portal
    /// </summary>
    public class RFQEvaluationCardModel
    {
        /// <summary>
        /// RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// RFQ reference number
        /// </summary>
        public string RfqNumber { get; set; } = string.Empty;

        /// <summary>
        /// RFQ title
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Department name
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// RFQ submission deadline
        /// </summary>
        public DateTime? SubmissionDeadline { get; set; }

        /// <summary>
        /// Number of submissions received
        /// </summary>
        public int SubmissionCount { get; set; }

        /// <summary>
        /// Created date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Priority level (High, Medium, Low)
        /// </summary>
        public string Priority { get; set; } = "Medium";

        /// <summary>
        /// Days since RFQ was created
        /// </summary>
        public int DaysOld => (DateTime.UtcNow - CreatedOnUtc).Days;

        public string Status { get; set; } = "PENDING EVALUATION";

        public string StatusClass { get; set; } = "pending-evaluation";

        /// <summary>
        /// Formatted submission deadline text
        /// </summary>
        public string SubmissionDeadlineText => SubmissionDeadline?.ToString("MMM dd, yyyy") ?? "Not set";

        /// <summary>
        /// Urgency indicator based on submission deadline
        /// </summary>
        public string UrgencyLevel
        {
            get
            {
                if (!SubmissionDeadline.HasValue) return "normal";
                var daysUntilDeadline = (SubmissionDeadline.Value - DateTime.UtcNow).Days;
                return daysUntilDeadline <= 3 ? "urgent" : daysUntilDeadline <= 7 ? "moderate" : "normal";
            }
        }
    }

    /// <summary>
    /// Summary statistics model for evaluation dashboard
    /// </summary>
    public class EvaluationSummaryModel
    {
        /// <summary>
        /// Total number of RFQs pending evaluation
        /// </summary>
        public int TotalRFQs { get; set; }

        /// <summary>
        /// Number of unique departments
        /// </summary>
        public int DepartmentCount { get; set; }

        /// <summary>
        /// Total submissions across all RFQs
        /// </summary>
        public int TotalSubmissions { get; set; }

        /// <summary>
        /// Number of urgent RFQs (deadline within 3 days)
        /// </summary>
        public int UrgentRFQs { get; set; }
    }

    /// <summary>
    /// Filter criteria for pending evaluation RFQs
    /// </summary>
    public class PendingEvaluationFilterModel
    {
        /// <summary>
        /// Filter by department
        /// </summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>
        /// Search term for title/reference
        /// </summary>
        public string SearchTerm { get; set; } = string.Empty;

        /// <summary>
        /// Checks if any filters are applied
        /// </summary>
        public bool HasFilters =>
            !string.IsNullOrEmpty(Department) ||
            !string.IsNullOrEmpty(SearchTerm);

        /// <summary>
        /// Gets a display summary of active filters
        /// </summary>
        public string GetFilterSummary()
        {
            var filters = new List<string>();

            if (!string.IsNullOrEmpty(Department))
                filters.Add($"Department: {Department}");

            if (!string.IsNullOrEmpty(SearchTerm))
                filters.Add($"Search: {SearchTerm}");

            return string.Join(", ", filters);
        }
    }
}
