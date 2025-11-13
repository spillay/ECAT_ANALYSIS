using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a screening report model
    /// </summary>
    public partial record ScreeningReportModel : BaseNopModel
    {
        /// <summary>
        /// Initializes a new instance of the ScreeningReportModel class
        /// </summary>
        public ScreeningReportModel()
        {
            RFQs = new List<ScreeningReportRFQModel>();
        }

        /// <summary>
        /// Gets or sets the list of RFQs with submission data
        /// </summary>
        public IList<ScreeningReportRFQModel> RFQs { get; set; }

        /// <summary>
        /// Gets or sets the total number of RFQs with submissions
        /// </summary>
        public int TotalRFQsWithSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the total number of submissions across all RFQs
        /// </summary>
        public int TotalSubmissions { get; set; }
    }

    /// <summary>
    /// Represents an RFQ in the screening report
    /// </summary>
    public partial record ScreeningReportRFQModel : BaseNopModel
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
        /// Gets or sets the department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the publication date
        /// </summary>
        public DateTime? PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the publication date formatted as string
        /// </summary>
        public string PublicationDateString { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime? ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the closing date formatted as string
        /// </summary>
        public string ClosingDateString { get; set; }

        /// <summary>
        /// Gets or sets the number of submissions received
        /// </summary>
        public int SubmissionCount { get; set; }

        /// <summary>
        /// Gets or sets the projected budget amount
        /// </summary>
        public decimal? ProjectedBudget { get; set; }

        /// <summary>
        /// Gets or sets the projected budget formatted as string
        /// </summary>
        public string ProjectedBudgetString { get; set; }

        /// <summary>
        /// Gets or sets the average bid amount
        /// </summary>
        public decimal? AverageBidAmount { get; set; }

        /// <summary>
        /// Gets or sets the average bid amount formatted as string
        /// </summary>
        public string AverageBidAmountString { get; set; }

        /// <summary>
        /// Gets or sets the status display text
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the CSS class for status styling
        /// </summary>
        public string StatusClass { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the RFQ is past its closing date
        /// </summary>
        public bool IsPastClosingDate { get; set; }

        public IList<ScreeningReportSubmissionModel> Submissions { get; set; } = new List<ScreeningReportSubmissionModel>();
    }
}
