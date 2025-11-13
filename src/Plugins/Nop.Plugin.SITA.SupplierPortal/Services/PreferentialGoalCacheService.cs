using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core.Caching;
using Nop.Data;
using Nop.Services.Logging;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Services.Media;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Represents the preferential goal cache service implementation
    /// </summary>
    public class PreferentialGoalCacheService : IPreferentialGoalCacheService
    {
        #region Fields

        private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalRepository;
        private readonly IRepository<RFQSubmissionPreferentialGoal> _submissionPreferentialGoalRepository;
        private readonly IStaticCacheManager _staticCacheManager;
        private readonly IDownloadService _downloadService;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public PreferentialGoalCacheService(
            IRepository<SitaRFQPreferentialGoals> preferentialGoalRepository,
            IRepository<RFQSubmissionPreferentialGoal> submissionPreferentialGoalRepository,
            IStaticCacheManager staticCacheManager,
            IDownloadService downloadService,
            ILogger logger)
        {
            _preferentialGoalRepository = preferentialGoalRepository;
            _submissionPreferentialGoalRepository = submissionPreferentialGoalRepository;
            _staticCacheManager = staticCacheManager;
            _downloadService = downloadService;
            _logger = logger;
        }

        #endregion

        #region Constants

        /// <summary>
        /// Cache key for preferential goals by RFQ ID
        /// </summary>
        /// <remarks>
        /// {0} : RFQ ID
        /// </remarks>
        private static readonly CacheKey PREFERENTIAL_GOALS_BY_RFQ_KEY = new("SITA.SUPPLIER.PREFERENTIAL.GOALS.RFQ.{0}");

        /// <summary>
        /// Cache key for preferential goals by Order ID
        /// </summary>
        /// <remarks>
        /// {0} : Order ID
        /// </remarks>
        private static readonly CacheKey PREFERENTIAL_GOALS_BY_ORDER_KEY = new("SITA.SUPPLIER.PREFERENTIAL.GOALS.ORDER.{0}");

        /// <summary>
        /// Cache key for all preferential goals
        /// </summary>
        private static readonly CacheKey PREFERENTIAL_GOALS_ALL_KEY = new("SITA.SUPPLIER.PREFERENTIAL.GOALS.ALL");

        /// <summary>
        /// Cache key for enriched preferential goal responses by submission ID
        /// </summary>
        /// <remarks>
        /// {0} : Submission ID
        /// </remarks>
        private static readonly CacheKey PREFERENTIAL_GOAL_RESPONSES_BY_SUBMISSION_KEY = new("SITA.SUPPLIER.PREFERENTIAL.GOAL.RESPONSES.SUBMISSION.{0}");

        /// <summary>
        /// Cache key pattern for clearing RFQ-related caches
        /// </summary>
        private const string PREFERENTIAL_GOALS_RFQ_PATTERN_KEY = "SITA.SUPPLIER.PREFERENTIAL.GOALS.RFQ.";

        /// <summary>
        /// Cache key pattern for clearing Order-related caches
        /// </summary>
        private const string PREFERENTIAL_GOALS_ORDER_PATTERN_KEY = "SITA.SUPPLIER.PREFERENTIAL.GOALS.ORDER.";

        /// <summary>
        /// Cache key pattern for clearing all preferential goals caches
        /// </summary>
        private const string PREFERENTIAL_GOALS_PATTERN_KEY = "SITA.SUPPLIER.PREFERENTIAL.GOALS.";

        #endregion

        #region Methods

        /// <summary>
        /// Gets preferential goals for an RFQ with caching
        /// </summary>
        public virtual async Task<IList<SitaRFQPreferentialGoals>> GetPreferentialGoalsByRfqIdAsync(int rfqId)
        {
            if (rfqId <= 0)
                return new List<SitaRFQPreferentialGoals>();

            var cacheKey = _staticCacheManager.PrepareKey(PREFERENTIAL_GOALS_BY_RFQ_KEY, rfqId);

            return await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                try
                {
                    var query = from pg in _preferentialGoalRepository.Table
                                where pg.RfqId == rfqId && !pg.IsDraft
                                orderby pg.Id
                                select pg;

                    return await Task.FromResult(query.ToList());
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync($"Error getting preferential goals for RFQ {rfqId}: {ex.Message}", ex);
                    return new List<SitaRFQPreferentialGoals>();
                }
            });
        }

        /// <summary>
        /// Gets preferential goals for an Order (OrderId) with caching
        /// </summary>
        public virtual async Task<IList<SitaRFQPreferentialGoals>> GetPreferentialGoalsByOrderIdAsync(int orderId)
        {
            if (orderId <= 0)
                return new List<SitaRFQPreferentialGoals>();

            var cacheKey = _staticCacheManager.PrepareKey(PREFERENTIAL_GOALS_BY_ORDER_KEY, orderId);

            return await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                try
                {
                    var query = from pg in _preferentialGoalRepository.Table
                                where pg.OrderId == orderId && !pg.IsDraft
                                orderby pg.Id
                                select pg;

                    return await Task.FromResult(query.ToList());
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync($"Error getting preferential goals for Order {orderId}: {ex.Message}", ex);
                    return new List<SitaRFQPreferentialGoals>();
                }
            });
        }

        /// <summary>
        /// Gets enriched preferential goal responses for a submission
        /// </summary>
        public virtual async Task<IList<PreferentialGoalResponseModel>> GetEnrichedPreferentialGoalResponsesAsync(int submissionId)
        {
            if (submissionId <= 0)
                return new List<PreferentialGoalResponseModel>();

            var cacheKey = _staticCacheManager.PrepareKey(PREFERENTIAL_GOAL_RESPONSES_BY_SUBMISSION_KEY, submissionId);

            return await _staticCacheManager.GetAsync(cacheKey, async () =>
            {
                try
                {
                    var query = from spr in _submissionPreferentialGoalRepository.Table
                                join pg in _preferentialGoalRepository.Table on spr.PreferentialGoalId equals pg.Id
                                where spr.RFQSubmissionId == submissionId
                                select new { spr, pg };

                    var results = query.ToList();
                    var enrichedResponses = new List<PreferentialGoalResponseModel>();

                    foreach (var result in results)
                    {
                        var response = result.spr;
                        var goal = result.pg;

                        string evidenceFileName = null;
                        if (response.DownloadId.HasValue)
                        {
                            try
                            {
                                var download = await _downloadService.GetDownloadByIdAsync(response.DownloadId.Value);
                                evidenceFileName = download?.Filename;
                            }
                            catch (Exception ex)
                            {
                                await _logger.WarningAsync($"Error getting evidence file for download {response.DownloadId}: {ex.Message}", ex);
                            }
                        }

                        var claimedPercentage = goal.Points > 0 ? Math.Round((decimal)response.ClaimedPoints / goal.Points * 100, 2) : 0;

                        enrichedResponses.Add(new PreferentialGoalResponseModel
                        {
                            Id = response.Id,
                            RfqSubmissionId = response.RFQSubmissionId,
                            PreferentialGoalId = response.PreferentialGoalId,
                            ClaimedPoints = response.ClaimedPoints,
                            DownloadId = response.DownloadId,
                            EvidenceFileName = evidenceFileName,

                            // Enhanced metadata from SITA.Core
                            PreferentialGoal = goal.PreferentialGoal,
                            Percentage = goal.Percentage,
                            MaxPoints = goal.Points,
                            ClaimedPercentage = claimedPercentage,
                            RequiresEvidence = !string.IsNullOrEmpty(goal.PreferentialGoal) && goal.Points > 0,
                            ValidationStatus = ValidateResponse(response, goal)
                        });
                    }

                    return enrichedResponses;
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync($"Error getting enriched preferential goal responses for submission {submissionId}: {ex.Message}", ex);
                    return new List<PreferentialGoalResponseModel>();
                }
            });
        }

        /// <summary>
        /// Gets all preferential goals metadata with caching
        /// </summary>
        public virtual async Task<IDictionary<int, SitaRFQPreferentialGoals>> GetAllPreferentialGoalsAsync()
        {
            return await _staticCacheManager.GetAsync(PREFERENTIAL_GOALS_ALL_KEY, async () =>
            {
                try
                {
                    var query = from pg in _preferentialGoalRepository.Table
                                where !pg.IsDraft
                                select pg;

                    var goals = query.ToList();
                    return goals.ToDictionary(g => g.Id, g => g);
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync($"Error getting all preferential goals: {ex.Message}", ex);
                    return new Dictionary<int, SitaRFQPreferentialGoals>();
                }
            });
        }

        /// <summary>
        /// Clears preferential goals cache for a specific RFQ
        /// </summary>
        public virtual async Task ClearRfqPreferentialGoalsCacheAsync(int rfqId)
        {
            await _staticCacheManager.RemoveByPrefixAsync(PREFERENTIAL_GOALS_RFQ_PATTERN_KEY + rfqId);
            await _logger.InformationAsync($"Cleared preferential goals cache for RFQ {rfqId}");
        }

        /// <summary>
        /// Clears preferential goals cache for a specific Order
        /// </summary>
        public virtual async Task ClearOrderPreferentialGoalsCacheAsync(int orderId)
        {
            await _staticCacheManager.RemoveByPrefixAsync(PREFERENTIAL_GOALS_ORDER_PATTERN_KEY + orderId);
            await _logger.InformationAsync($"Cleared preferential goals cache for Order {orderId}");
        }

        /// <summary>
        /// Clears all preferential goals cache
        /// </summary>
        public virtual async Task ClearAllPreferentialGoalsCacheAsync()
        {
            await _staticCacheManager.RemoveByPrefixAsync(PREFERENTIAL_GOALS_PATTERN_KEY);
            await _logger.InformationAsync("Cleared all preferential goals cache");
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Validates a preferential goal response against its goal metadata
        /// </summary>
        /// <param name="response">The preferential goal response</param>
        /// <param name="goal">The preferential goal metadata</param>
        /// <returns>Validation status message</returns>
        private static string ValidateResponse(RFQSubmissionPreferentialGoal response, SitaRFQPreferentialGoals goal)
        {
            if (response.ClaimedPoints < 0)
                return "Invalid: Negative points claimed";

            if (response.ClaimedPoints > goal.Points)
                return "Invalid: Claimed points exceed maximum";

            if (response.ClaimedPoints == 0)
                return "Not claimed";

            if (response.ClaimedPoints == goal.Points)
                return "Fully claimed";

            return "Partially claimed";
        }

        #endregion
    }
}
