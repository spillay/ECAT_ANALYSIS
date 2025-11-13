using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Interface for RFQ evaluation service
    /// </summary>
    public interface IRFQEvaluationService
    {
        /// <summary>
        /// Gets RFQs that are pending evaluation
        /// </summary>
        /// <param name="filterCriteria">Filter criteria for the search</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the pending evaluation model
        /// </returns>
        Task<PendingEvaluationModel> GetPendingEvaluationDataAsync(
            PendingEvaluationFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50);

        /// <summary>
        /// Gets the count of submissions for an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the submission count
        /// </returns>
        Task<int> GetRFQSubmissionCountAsync(int rfqId);

        /// <summary>
        /// Gets summary statistics for the evaluation dashboard
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the summary statistics
        /// </returns>
        Task<EvaluationSummaryModel> GetEvaluationSummaryAsync();

        /// <summary>
        /// Gets available departments from pending RFQs
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        Task<IList<string>> GetAvailableDepartmentsAsync();

        /// <summary>
        /// Gets RFQ evaluation data for a specific RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the RFQ evaluation details
        /// </returns>
        Task<RFQEvaluationDetailsModel> GetRFQEvaluationDetailsAsync(SitaRFQ rfq);

        Task<SitaRFQ> GetRFQByIdAsync(int rfqId);

        Task StartEvaluationAsync(SitaRFQ rfq, int customerId);
        /// <summary>
        /// Gets RFQs with evaluations in progress
        /// </summary>
        /// <param name="filterCriteria">Filter criteria for the search</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the in-progress evaluation model
        /// </returns>
        Task<EvaluationInProgressModel> GetInProgressEvaluationDataAsync(
            InProgressFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50);

        /// <summary>
        /// Gets RFQs with completed evaluations
        /// </summary>
        /// <param name="filterCriteria">Filter criteria for the search</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the completed evaluation model
        /// </returns>
        Task<CompletedEvaluationModel> GetCompletedEvaluationDataAsync(
            CompletedEvaluationFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50);

        /// <summary>
        /// Gets screening report data for RFQs that have received bid submissions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the screening report model
        /// </returns>
        Task<ScreeningReportModel> GetScreeningReportDataAsync();

        /// <summary>
        /// Gets detailed screening report data for a specific RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the screening report detail model
        /// </returns>
        Task<ScreeningReportDetailModel> GetScreeningReportDetailAsync(int rfqId);

        Task<ScreeningReportModel> GetAllRFQsWithSubmissionsAsync();
    }
}
