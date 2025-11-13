using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Model for the Reports view containing evaluation reports data
    /// </summary>
    public partial record EvaluationReportsModel : BaseNopModel
    {
        public EvaluationReportsModel()
        {
            Reports = new List<EvaluationReportItemModel>();
            FilterCriteria = new ReportsFilterModel();
        }

        /// <summary>
        /// List of evaluation reports
        /// </summary>
        public IList<EvaluationReportItemModel> Reports { get; set; }

        /// <summary>
        /// Current filter criteria
        /// </summary>
        public ReportsFilterModel FilterCriteria { get; set; }

        /// <summary>
        /// Total number of reports (for pagination)
        /// </summary>
        public int TotalReports { get; set; }

        /// <summary>
        /// Current page number
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// Total pages
        /// </summary>
        public int TotalPages { get; set; }
    }

    /// <summary>
    /// Individual evaluation report item model
    /// </summary>
    public partial record EvaluationReportItemModel : BaseNopModel
    {
        /// <summary>
        /// Underlying RFQ Id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// RFQ Number
        /// </summary>
        public string RFQNumber { get; set; }

        /// <summary>
        /// RFQ Title
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Evaluation Date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Recommended Supplier
        /// </summary>
        public string RecommendedSupplier { get; set; }

        /// <summary>
        /// Final Price
        /// </summary>
        public decimal? FinalPrice { get; set; }

        /// <summary>
        /// Whether the evaluation has been acknowledged (useful for pending awards UI)
        /// </summary>
        public bool IsEvaluationAcknowledged { get; set; }

		/// <summary>
		/// Preferential Goals Score (calculated or fetched)
		/// </summary>
		public decimal? PreferentialGoalsScore { get; set; }



		/// <summary>
		/// Whether the RFQ has been awarded (nullable until decision)
		/// </summary>
		public bool? IsAwarded { get; set; }

    /// <summary>
    /// Reason when not awarded
    /// </summary>
    public string NotAwardedReason { get; set; }

    /// <summary>
    /// Award amount if awarded
    /// </summary>
    public decimal? AwardAmount { get; set; }

    /// <summary>
    /// When the RFQ was awarded
    /// </summary>
    public DateTime? AwardedOnUtc { get; set; }

        /// <summary>
        /// Currency symbol for display
        /// </summary>
        public string CurrencySymbol { get; set; } = "R";

        /// <summary>
        /// Action URL for viewing details
        /// </summary>
        public string DetailUrl { get; set; }
    }

    /// <summary>
    /// Filter model for reports
    /// </summary>
    public partial record ReportsFilterModel : BaseNopModel
    {
        /// <summary>
        /// Department filter
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Status filter
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Date from filter
        /// </summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Date to filter
        /// </summary>
        public DateTime? DateTo { get; set; }

        /// <summary>
        /// Search term (RFQ Number or Title)
        /// </summary>
        public string SearchTerm { get; set; }

        /// <summary>
        /// Export format (pdf, excel, csv)
        /// </summary>
        public string Format { get; set; }
    }
}
