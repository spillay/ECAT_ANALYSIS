using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Represents the manager reports model
    /// </summary>
    public partial record ManagerReportsModel : BaseNopModel
    {
        public ManagerReportsModel()
        {
            AvailableReportTypes = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the manager name
        /// </summary>
        public string ManagerName { get; set; }

        /// <summary>
        /// Gets or sets the report type
        /// </summary>
        public string ReportType { get; set; }

        /// <summary>
        /// Gets or sets the date from
        /// </summary>
        public DateTime? DateFrom { get; set; }

        /// <summary>
        /// Gets or sets the date to
        /// </summary>
        public DateTime? DateTo { get; set; }

        /// <summary>
        /// Gets or sets available report types
        /// </summary>
        public Dictionary<string, string> AvailableReportTypes { get; set; }

        /// <summary>
        /// Gets or sets whether the report has data
        /// </summary>
        public bool HasData { get; set; }

        /// <summary>
        /// Gets or sets error message
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Gets or sets status report data
        /// </summary>
        public object StatusReportData { get; set; }

        /// <summary>
        /// Gets or sets evaluation report data
        /// </summary>
        public object EvaluationReportData { get; set; }

        /// <summary>
        /// Gets or sets spend report data
        /// </summary>
        public object SpendReportData { get; set; }

        /// <summary>
        /// Gets or sets supplier report data
        /// </summary>
        public object SupplierReportData { get; set; }
    }
}