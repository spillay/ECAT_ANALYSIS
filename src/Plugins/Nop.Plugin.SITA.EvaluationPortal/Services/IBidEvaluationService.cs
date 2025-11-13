using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.Core.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the bid evaluation service interface
    /// </summary>
    public interface IBidEvaluationService
    {
        /// <summary>
        /// Gets a bid evaluation by identifier
        /// </summary>
        /// <param name="bidEvaluationId">Bid evaluation identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation
        /// </returns>
        Task<BidEvaluation> GetBidEvaluationByIdAsync(int bidEvaluationId);

        /// <summary>
        /// Gets all bid evaluations for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of bid evaluations
        /// </returns>
        Task<IList<BidEvaluation>> GetBidEvaluationsByBidSubmissionIdAsync(int bidSubmissionId);

        /// <summary>
        /// Gets the first bid evaluation for a bid submission (for pre-evaluation purposes)
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation or null if not found
        /// </returns>
        Task<BidEvaluation> GetBidEvaluationByBidSubmissionIdAsync(int bidSubmissionId);

        /// <summary>
        /// Gets the evaluation status for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the evaluation status or null if not found
        /// </returns>
        Task<EvaluationStatus?> GetBidEvaluationStatusAsync(int bidSubmissionId);

        /// <summary>
        /// Gets all bid evaluations by evaluator
        /// </summary>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of bid evaluations
        /// </returns>
        Task<IList<BidEvaluation>> GetBidEvaluationsByEvaluatorIdAsync(int evaluatorId);

        /// <summary>
        /// Gets bid evaluation by bid submission and evaluator
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation
        /// </returns>
        Task<BidEvaluation> GetBidEvaluationAsync(int bidSubmissionId, int evaluatorId);

        /// <summary>
        /// Inserts a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task InsertBidEvaluationAsync(BidEvaluation bidEvaluation);

        /// <summary>
        /// Updates a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateBidEvaluationAsync(BidEvaluation bidEvaluation);

        /// <summary>
        /// Deletes a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task DeleteBidEvaluationAsync(BidEvaluation bidEvaluation);

        /// <summary>
        /// Calculate and update final scores for all evaluations of a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task CalculateFinalScoresAsync(int bidSubmissionId);

        /// <summary>
        /// Update rankings for all evaluations of a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        Task UpdateRankingsAsync(int bidSubmissionId);

        /// <summary>
        /// Gets the evaluation summary for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the evaluation summary model
        /// </returns>
        Task<BidEvaluationSummaryModel> GetEvaluationSummaryAsync(int bidSubmissionId);

        /// <summary>
        /// Validates if user can evaluate a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains whether the user can evaluate
        /// </returns>
        Task<bool> CanEvaluateBidAsync(int bidSubmissionId, int evaluatorId);

        /// <summary>
        /// Submits a bid evaluation
        /// </summary>
        /// <param name="model">Bid evaluation model</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the operation result
        /// </returns>
        Task<(bool Success, string Message)> SubmitEvaluationAsync(BidEvaluationModel model, int evaluatorId);
    }
}
