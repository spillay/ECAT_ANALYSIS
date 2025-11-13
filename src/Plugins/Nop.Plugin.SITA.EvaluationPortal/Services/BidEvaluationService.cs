using Nop.Core;
using Nop.Data;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Services.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the bid evaluation service implementation
    /// </summary>
    public class BidEvaluationService : IBidEvaluationService
    {
        #region Fields

        private readonly IRepository<BidEvaluation> _bidEvaluationRepository;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public BidEvaluationService(
            IRepository<BidEvaluation> bidEvaluationRepository,
            ILogger logger)
        {
            _bidEvaluationRepository = bidEvaluationRepository;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets a bid evaluation by identifier
        /// </summary>
        /// <param name="bidEvaluationId">Bid evaluation identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation
        /// </returns>
        public virtual async Task<BidEvaluation> GetBidEvaluationByIdAsync(int bidEvaluationId)
        {
            return await _bidEvaluationRepository.GetByIdAsync(bidEvaluationId);
        }

        /// <summary>
        /// Gets all bid evaluations for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of bid evaluations
        /// </returns>
        public virtual async Task<IList<BidEvaluation>> GetBidEvaluationsByBidSubmissionIdAsync(int bidSubmissionId)
        {
            var query = from be in _bidEvaluationRepository.Table
                        where be.BidSubmissionId == bidSubmissionId
                        orderby be.Rank, be.FinalScore descending
                        select be;

            return await query.ToListAsync();
        }

        /// <summary>
        /// Gets the first bid evaluation for a bid submission (for pre-evaluation purposes)
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation or null if not found
        /// </returns>
        public virtual async Task<BidEvaluation> GetBidEvaluationByBidSubmissionIdAsync(int bidSubmissionId)
        {
            var query = from be in _bidEvaluationRepository.Table
                        where be.BidSubmissionId == bidSubmissionId
                        orderby be.CreatedOnUtc
                        select be;

            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets the evaluation status for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the evaluation status or null if not found
        /// </returns>
        public virtual async Task<EvaluationStatus?> GetBidEvaluationStatusAsync(int bidSubmissionId)
        {
            var evaluation = await GetBidEvaluationByBidSubmissionIdAsync(bidSubmissionId);
            return evaluation?.EvaluationStatus;
        }

        /// <summary>
        /// Gets all bid evaluations by evaluator
        /// </summary>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of bid evaluations
        /// </returns>
        public virtual async Task<IList<BidEvaluation>> GetBidEvaluationsByEvaluatorIdAsync(int evaluatorId)
        {
            var query = from be in _bidEvaluationRepository.Table
                        where be.EvaluatorId == evaluatorId
                        orderby be.Id descending
                        select be;

            return await query.ToListAsync();
        }

        /// <summary>
        /// Gets bid evaluation by bid submission and evaluator
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the bid evaluation
        /// </returns>
        public virtual async Task<BidEvaluation> GetBidEvaluationAsync(int bidSubmissionId, int evaluatorId)
        {
            var query = from be in _bidEvaluationRepository.Table
                        where be.BidSubmissionId == bidSubmissionId && be.EvaluatorId == evaluatorId
                        select be;

            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Inserts a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task InsertBidEvaluationAsync(BidEvaluation bidEvaluation)
        {
            ArgumentNullException.ThrowIfNull(bidEvaluation);

            bidEvaluation.CreatedOnUtc = DateTime.UtcNow;

            await _bidEvaluationRepository.InsertAsync(bidEvaluation);

            await _logger.InformationAsync($"Bid evaluation created for BidSubmissionId: {bidEvaluation.BidSubmissionId}, EvaluatorId: {bidEvaluation.EvaluatorId}");
        }

        /// <summary>
        /// Updates a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateBidEvaluationAsync(BidEvaluation bidEvaluation)
        {
            ArgumentNullException.ThrowIfNull(bidEvaluation);

            bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

            await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

            await _logger.InformationAsync($"Bid evaluation updated for BidSubmissionId: {bidEvaluation.BidSubmissionId}, EvaluatorId: {bidEvaluation.EvaluatorId}");
        }

        /// <summary>
        /// Deletes a bid evaluation
        /// </summary>
        /// <param name="bidEvaluation">Bid evaluation</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task DeleteBidEvaluationAsync(BidEvaluation bidEvaluation)
        {
            ArgumentNullException.ThrowIfNull(bidEvaluation);

            await _bidEvaluationRepository.DeleteAsync(bidEvaluation);

            await _logger.InformationAsync($"Bid evaluation deleted for BidSubmissionId: {bidEvaluation.BidSubmissionId}, EvaluatorId: {bidEvaluation.EvaluatorId}");
        }

        /// <summary>
        /// Calculate and update final scores for all evaluations of a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task CalculateFinalScoresAsync(int bidSubmissionId)
        {
            var evaluations = await GetBidEvaluationsByBidSubmissionIdAsync(bidSubmissionId);

            foreach (var evaluation in evaluations)
            {
                // Simple calculation: Final Score = (Pricing Score + Preferential Goals Score) / 2
                // This can be customized based on business requirements
                evaluation.FinalScore = (evaluation.PricingScore + evaluation.PreferentialGoalsScore) / 2;
                await UpdateBidEvaluationAsync(evaluation);
            }

            await _logger.InformationAsync($"Final scores calculated for BidSubmissionId: {bidSubmissionId}");
        }

        /// <summary>
        /// Update rankings for all evaluations of a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public virtual async Task UpdateRankingsAsync(int bidSubmissionId)
        {
            var evaluations = await GetBidEvaluationsByBidSubmissionIdAsync(bidSubmissionId);

            // Order by final score descending and assign ranks
            var rankedEvaluations = evaluations.OrderByDescending(e => e.FinalScore).ToList();

            for (int i = 0; i < rankedEvaluations.Count; i++)
            {
                rankedEvaluations[i].Rank = i + 1;
                await UpdateBidEvaluationAsync(rankedEvaluations[i]);
            }

            await _logger.InformationAsync($"Rankings updated for BidSubmissionId: {bidSubmissionId}");
        }

        /// <summary>
        /// Gets the evaluation summary for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the evaluation summary model
        /// </returns>
        public virtual async Task<BidEvaluationSummaryModel> GetEvaluationSummaryAsync(int bidSubmissionId)
        {
            var evaluations = await GetBidEvaluationsByBidSubmissionIdAsync(bidSubmissionId);

            var summary = new BidEvaluationSummaryModel
            {
                BidSubmissionId = bidSubmissionId,
                TotalEvaluations = evaluations.Count,
                CompletedEvaluations = evaluations.Count(e => e.EvaluationStatus == EvaluationStatus.Qualified),
                AveragePricingScore = evaluations.Any() ? evaluations.Average(e => e.PricingScore) : 0,
                AveragePreferentialScore = evaluations.Any() ? evaluations.Average(e => e.PreferentialGoalsScore) : 0,
                AverageFinalScore = evaluations.Any() ? evaluations.Average(e => e.FinalScore) : 0,
                HighestScore = evaluations.Any() ? evaluations.Max(e => e.FinalScore) : 0,
                LowestScore = evaluations.Any() ? evaluations.Min(e => e.FinalScore) : 0
            };

            return summary;
        }

        /// <summary>
        /// Validates if user can evaluate a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains whether the user can evaluate
        /// </returns>
        public virtual async Task<bool> CanEvaluateBidAsync(int bidSubmissionId, int evaluatorId)
        {
            // Check if evaluation already exists
            var existingEvaluation = await GetBidEvaluationAsync(bidSubmissionId, evaluatorId);

            // Allow evaluation if no existing evaluation or if it's not completed
            return existingEvaluation == null || existingEvaluation.EvaluationStatus != EvaluationStatus.Qualified;
        }

        /// <summary>
        /// Submits a bid evaluation
        /// </summary>
        /// <param name="model">Bid evaluation model</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the operation result
        /// </returns>
        public virtual async Task<(bool Success, string Message)> SubmitEvaluationAsync(BidEvaluationModel model, int evaluatorId)
        {
            try
            {
                ArgumentNullException.ThrowIfNull(model);

                if (!await CanEvaluateBidAsync(model.BidSubmissionId, evaluatorId))
                {
                    return (false, "You are not authorized to evaluate this bid or evaluation is already completed.");
                }

                var existingEvaluation = await GetBidEvaluationAsync(model.BidSubmissionId, evaluatorId);

                if (existingEvaluation == null)
                {
                    // Create new evaluation
                    var newEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = model.BidSubmissionId,
                        EvaluatorId = evaluatorId,
                        PricingScore = model.PricingScore,
                        PreferentialGoalsScore = model.PreferentialGoalsScore,
                        CSDStatus = model.CSDStatus,
                        EvaluationStatusId = (int)EvaluationStatus.Qualified,
                        ComplyWithClauses = model.ComplyWithClauses,
                        Comments = model.Comments
                    };

                    // Calculate final score
                    newEvaluation.FinalScore = (newEvaluation.PricingScore + newEvaluation.PreferentialGoalsScore) / 2;

                    await InsertBidEvaluationAsync(newEvaluation);
                }
                else
                {
                    // Update existing evaluation
                    existingEvaluation.PricingScore = model.PricingScore;
                    existingEvaluation.PreferentialGoalsScore = model.PreferentialGoalsScore;
                    existingEvaluation.CSDStatus = model.CSDStatus;
                    existingEvaluation.EvaluationStatusId = (int)EvaluationStatus.Qualified;
                    existingEvaluation.ComplyWithClauses = model.ComplyWithClauses;
                    existingEvaluation.Comments = model.Comments;

                    // Recalculate final score
                    existingEvaluation.FinalScore = (existingEvaluation.PricingScore + existingEvaluation.PreferentialGoalsScore) / 2;

                    await UpdateBidEvaluationAsync(existingEvaluation);
                }

                // Update rankings for all evaluations of this bid submission
                await UpdateRankingsAsync(model.BidSubmissionId);

                return (true, "Evaluation submitted successfully.");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error submitting bid evaluation: {ex.Message}", ex);
                return (false, "An error occurred while submitting the evaluation.");
            }
        }

        #endregion
    }
}
