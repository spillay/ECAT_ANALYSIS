using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Services.Common.Pdf;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Represents the data source for a consolidated evaluation report document
    /// </summary>
    public partial class ConsolidatedEvaluationReportSource : DocumentSource
    {
        /// <summary>
        /// Gets or sets the consolidated evaluation report model
        /// </summary>
        public ConsolidatedEvaluationReportModel ConsolidatedReportModel { get; set; }

        /// <summary>
        /// Gets or sets the store URL
        /// </summary>
        public string StoreUrl { get; set; }

        /// <summary>
        /// Gets or sets the logo data
        /// </summary>
        public byte[] LogoData { get; set; }

        /// <summary>
        /// Gets or sets the name of the person who generated the report
        /// </summary>
        public string GeneratedBy { get; set; } = "SCM Admin";
    }
}