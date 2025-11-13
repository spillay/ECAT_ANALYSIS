using Nop.Plugin.SITA.EvaluationPortal.Models;
namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface IEvaluationReportPdfService
    {
        /// <summary>
        /// Generate PDF report using existing evaluation reports model
        /// </summary>
        /// <param name="model">Evaluation reports model</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GeneratePdfReportAsync(EvaluationReportsModel model);
        /// <summary>
        /// Generate consolidated evaluation report PDF for a completed RFQ evaluation
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GenerateConsolidatedEvaluationReportAsync(int rfqId, int? bidId = null);

        /// <summary>
        /// Generate Administrative Evaluation Report PDF
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GenerateAdministrativeReportAsync(int rfqId, int? bidId = null);

        /// <summary>
        /// Generate Technical Evaluation Report PDF
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GenerateTechnicalReportAsync(int rfqId, int? bidId = null);

        /// <summary>
        /// Generate Special Conditions Report PDF
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GenerateSpecialConditionsReportAsync(int rfqId, int? bidId = null);

        /// <summary>
        /// Generate Pricing & Preferential Goals Report PDF
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF as byte array</returns>
        Task<byte[]> GeneratePricingReportAsync(int rfqId, int? bidId = null);
    }
}