using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Services.Logging;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the evaluation step completion service implementation
    /// </summary>
    public partial class EvaluationStepCompletionService : IEvaluationStepCompletionService
    {
        #region Fields

        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public EvaluationStepCompletionService(
            IBidEvaluationService bidEvaluationService,
            IRepository<SitaRFQ> sitaRfqRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository,
            ILogger logger)
        {
            _bidEvaluationService = bidEvaluationService;
            _sitaRfqRepository = sitaRfqRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines if the Administrative Responsiveness step is complete for the RFQ
        /// Step 1 is complete when all bids have been evaluated for administrative responsiveness
        /// </summary>
        public virtual async Task<bool> IsAdministrativeStepCompleteAsync(int rfqId)
        {

            try
            {
                if (rfqId <= 0)
                    return false;

                // Get all bid submissions for this RFQ
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                if (!bidSubmissions?.Any() == true)
                    return false;

                // Administrative step is complete when all bids have evaluation status
                // (either qualified or disqualified based on administrative criteria)
                foreach (var bid in bidSubmissions)
                {
                    var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(bid.Id);

                    // Check if bid has been administratively evaluated
                    // This means it has an evaluation record with evaluation status set
                    var hasAdministrativeEvaluation = evaluations?.Any(e =>
                        e.AdministrativeEvaluationDate != null) == true;

                    if (!hasAdministrativeEvaluation)
                        return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking administrative step completion for RFQ {rfqId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Determines if the Technical Mandatory Responsiveness step is complete for the RFQ
        /// Step 2 is complete when all qualified bids have had their SBD forms evaluated
        /// </summary>
        public virtual async Task<bool> IsTechnicalStepCompleteAsync(int rfqId)
        {
            try
            {
                if (rfqId <= 0)
                    return false;

                // First check if administrative step is complete
                if (!await IsAdministrativeStepCompleteAsync(rfqId))
                    return false;

                // Get all qualified bid submissions for this RFQ
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var qualifiedBids = new List<dynamic>();

                foreach (var bid in bidSubmissions)
                {
                    var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(bid.Id);
                    var latestEvaluation = evaluations?.OrderByDescending(e => e.CreatedOnUtc).FirstOrDefault();

                    // Only check qualified bids
                    if (latestEvaluation?.EvaluationStatus == Nop.Plugin.SITA.Core.Domain.EvaluationStatus.Qualified)
                    {
                        qualifiedBids.Add(new { Bid = bid, Evaluation = latestEvaluation });
                    }
                }
                if (!qualifiedBids.Any())
                    return true; // No qualified bids, so technical step is "complete"

                // Technical step is complete when all qualified bids have SBD evaluation
                foreach (var qualifiedBid in qualifiedBids)
                {
                    var evaluation = qualifiedBid.Evaluation;

                    // Check if SBD declarations have been evaluated
                    if (!evaluation.IsSbdDeclarationsCorrect && evaluation.TechnicalEvaluationDate != null)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking technical step completion for RFQ {rfqId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Determines if the Special Conditions Verification step is complete for the RFQ
        /// Step 3 is complete when all bids that passed technical evaluation have had special conditions evaluated
        /// </summary>
        public virtual async Task<bool> IsSpecialConditionsStepCompleteAsync(int rfqId)
        {
            try
            {
                if (rfqId <= 0)
                    return false;

                // First check if technical step is complete
                if (!await IsTechnicalStepCompleteAsync(rfqId))
                    return false;

                // Get all bid submissions that passed technical evaluation
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var technicallyQualifiedBids = new List<dynamic>();

                foreach (var bid in bidSubmissions)
                {
                    var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(bid.Id);
                    var latestEvaluation = evaluations?.OrderByDescending(e => e.CreatedOnUtc).FirstOrDefault();

                    // Only check bids that are qualified and passed SBD evaluation
                    if (latestEvaluation?.EvaluationStatus == Nop.Plugin.SITA.Core.Domain.EvaluationStatus.Qualified &&
                        latestEvaluation.IsSbdDeclarationsCorrect == true)
                    {
                        technicallyQualifiedBids.Add(new { Bid = bid, Evaluation = latestEvaluation });
                    }
                }

                if (!technicallyQualifiedBids.Any())
                    return true; // No technically qualified bids, so special conditions step is "complete"

                // Special conditions step is complete when all technically qualified bids have been evaluated
                foreach (var qualifiedBid in technicallyQualifiedBids)
                {
                    var evaluation = qualifiedBid.Evaluation;
                    // Check if special conditions have been evaluated by evaluator
                    if (!evaluation.SpecialConditionsAccepted)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking special conditions step completion for RFQ {rfqId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Determines if the Pricing Calculation step is complete for the RFQ
        /// Step 4 is complete when pricing calculation has been run for all qualifying bids
        /// </summary>
        public virtual async Task<bool> IsPricingCalculationStepCompleteAsync(int rfqId)
        {
            try
            {
                if (rfqId <= 0)
                    return false;

                // First check if special conditions step is complete
                if (!await IsSpecialConditionsStepCompleteAsync(rfqId))
                    return false;

                // Get all bid submissions that passed all previous evaluations
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var finalQualifiedBids = new List<dynamic>();

                foreach (var bid in bidSubmissions)
                {
                    var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(bid.Id);
                    var latestEvaluation = evaluations?.OrderByDescending(e => e.CreatedOnUtc).FirstOrDefault();

                    // Only check bids that passed all previous evaluations
                    if (latestEvaluation?.EvaluationStatus == Nop.Plugin.SITA.Core.Domain.EvaluationStatus.Qualified &&
                        latestEvaluation.IsSbdDeclarationsCorrect == true &&
                        latestEvaluation.SpecialConditionsAccepted == true)
                    {
                        finalQualifiedBids.Add(new { Bid = bid, Evaluation = latestEvaluation });
                    }
                }

                if (!finalQualifiedBids.Any())
                    return true; // No final qualified bids, so pricing step is "complete"

                // Pricing step is complete when all final qualified bids have pricing scores and ranks
                foreach (var qualifiedBid in finalQualifiedBids)
                {
                    var evaluation = qualifiedBid.Evaluation;

                    // Check if pricing calculation has been completed (PricingScore and Rank are set)
                    if (evaluation.PricingScore <= 0 || evaluation.Rank <= 0)
                        return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking pricing calculation step completion for RFQ {rfqId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Gets the current step that should be displayed based on completion status
        /// Ensures sequential progression and proper disqualification handling
        /// </summary>
        public virtual async Task<int> GetCurrentStepAsync(int rfqId)
        {
            try
            {
                if (rfqId <= 0)
                    return 1;

                // Check steps in order - return first incomplete step
                if (!await IsAdministrativeStepCompleteAsync(rfqId))
                    return 1;

                if (!await IsTechnicalStepCompleteAsync(rfqId))
                    return 2;

                if (!await IsSpecialConditionsStepCompleteAsync(rfqId))
                    return 3;

                if (!await IsPricingCalculationStepCompleteAsync(rfqId))
                    return 4;

                // All steps complete - stay on step 4 for final review
                return 4;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error determining current step for RFQ {rfqId}: {ex.Message}", ex);
                return 1; // Default to first step on error
            }
        }

        /// <summary>
        /// Gets all step completion statuses for the RFQ
        /// </summary>
        public virtual async Task<(bool administrative, bool technical, bool specialConditions, bool pricing)> GetAllStepCompletionStatusAsync(int rfqId)
        {
            try
            {
                var administrative = await IsAdministrativeStepCompleteAsync(rfqId);
                var technical = await IsTechnicalStepCompleteAsync(rfqId);
                var specialConditions = await IsSpecialConditionsStepCompleteAsync(rfqId);
                var pricing = await IsPricingCalculationStepCompleteAsync(rfqId);

                return (administrative, technical, specialConditions, pricing);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting step completion status for RFQ {rfqId}: {ex.Message}", ex);
                return (false, false, false, false);
            }
        }

        /// <summary>
        /// Determines if a specific step can be accessed based on sequential completion rules
        /// </summary>
        public virtual async Task<bool> CanAccessStepAsync(int rfqId, int stepNumber)
        {
            try
            {
                if (rfqId <= 0 || stepNumber < 1 || stepNumber > 4)
                    return false;

                // Step 1 is always accessible
                if (stepNumber == 1)
                    return true;

                // For subsequent steps, check if previous steps are complete
                switch (stepNumber)
                {
                    case 2:
                        return await IsAdministrativeStepCompleteAsync(rfqId);
                    case 3:
                        return await IsTechnicalStepCompleteAsync(rfqId);
                    case 4:
                        return await IsSpecialConditionsStepCompleteAsync(rfqId);
                    default:
                        return false;
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking step access for RFQ {rfqId}, Step {stepNumber}: {ex.Message}", ex);
                return false;
            }
        }

        #endregion
    }
}
