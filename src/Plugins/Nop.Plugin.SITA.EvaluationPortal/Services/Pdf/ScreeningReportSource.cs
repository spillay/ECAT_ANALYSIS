using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Services.Common.Pdf;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    /// <summary>
    /// Represents the data source for a screening report document
    /// </summary>
    public partial class ScreeningReportSource : DocumentSource
    {
        /// <summary>
        /// Gets or sets the screening reports model
        /// </summary>
        public ScreeningReportModel ReportsModel { get; set; }

        public string StoreUrl { get; set; }
        public byte[] LogoData { get; set; }
        public string GeneratedBy { get; set; } = "SCM Admin";
    }
}