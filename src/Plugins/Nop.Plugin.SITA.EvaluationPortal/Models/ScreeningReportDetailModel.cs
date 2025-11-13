using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a screening report detail model for a specific RFQ
    /// </summary>
    public partial record ScreeningReportDetailModel : BaseNopModel
    {
        /// <summary>
        /// Initializes a new instance of the ScreeningReportDetailModel class
        /// </summary>
        public ScreeningReportDetailModel()
        {
            Submissions = new List<ScreeningReportSubmissionModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RfqId { get; set; }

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
        /// Gets or sets the list of submissions
        /// </summary>
        public IList<ScreeningReportSubmissionModel> Submissions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the RFQ was found
        /// </summary>
        public bool RfqFound { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the RFQ is past its closing date
        /// </summary>
        public bool IsPastClosingDate { get; set; }
    }

    /// <summary>
    /// Represents a submission in the screening report detail
    /// </summary>
    public partial record ScreeningReportSubmissionModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the submission identifier
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the supplier identifier
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the bid reference number
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the submission date and time
        /// </summary>
        public DateTime? SubmittedOn { get; set; }

        /// <summary>
        /// Gets or sets the submission date and time formatted as string
        /// </summary>
        public string SubmittedOnString { get; set; }

        /// <summary>
        /// Gets or sets the total bid amount
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Gets or sets the total bid amount formatted as string
        /// </summary>
        public string TotalAmountString { get; set; }

        /// <summary>
        /// Gets or sets the submission status
        /// </summary>
        public string Status { get; set; }
        public string Comments { get; set; }
    }
}
