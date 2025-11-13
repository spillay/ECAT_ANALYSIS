using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Interface for bid pre-evaluation service
    /// </summary>
    public interface IBidPreEvaluationService
    {
        /// <summary>
        /// Performs pre-evaluation of all bids for an RFQ (RFQ-level process)
        /// Business Rules:
        /// - Single bid (1): Always passes pre-evaluation
        /// - Two bids (2): First bid passes, second bid fails  
        /// - Multiple bids (3+): Realistic distribution with ~70% pass rate
        /// Results are automatically saved to database.
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns>List of pre-evaluation results for all bids</returns>
        Task<IList<BidPreEvaluationModel>> PerformRFQPreEvaluationAsync(int rfqId);

        /// <summary>
        /// Gets saved pre-evaluation results for an RFQ from the database
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns>List of saved pre-evaluation results, or null if not yet evaluated</returns>
        Task<IList<BidPreEvaluationModel>> GetSavedPreEvaluationResultsAsync(int rfqId);

        /// <summary>
        /// Saves pre-evaluation results to the database
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="results">Pre-evaluation results to save</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task SavePreEvaluationResultsAsync(int rfqId, IList<BidPreEvaluationModel> results);

        /// <summary>
        /// Gets pre-evaluation result for a specific bid
        /// </summary>
        /// <param name="bidId">Bid ID</param>
        /// <returns>Pre-evaluation result</returns>
        Task<BidPreEvaluationModel> GetPreEvaluationResultAsync(int bidId);

        /// <summary>
        /// Gets detailed disqualification reasons for a bid
        /// </summary>
        /// <param name="bidId">Bid ID</param>
        /// <returns>Detailed disqualification information</returns>
        Task<BidDisqualificationModel> GetDisqualificationReasonsAsync(int bidId);

        /// <summary>
        /// Checks if a bid is qualified for manual evaluation
        /// </summary>
        /// <param name="bidId">Bid ID</param>
        /// <returns>True if qualified, false if disqualified</returns>
        Task<bool> IsBidQualifiedAsync(int bidId);

        /// <summary>
        /// Checks if RFQ pre-evaluation has been completed
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns>True if pre-evaluation is complete</returns>
        Task<bool> IsRFQPreEvaluationCompleteAsync(int rfqId);
    }
}
