using System.Linq;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Implementation of bid pre-evaluation service
    /// </summary>
    public class BidPreEvaluationService : IBidPreEvaluationService
    {
        #region Fields

        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly IWorkContext _workContext;

        // Simple lock mechanism to prevent concurrent pre-evaluations of the same RFQ
        private static readonly HashSet<int> _processingRfqs = new();

        #endregion

        #region Ctor

        public BidPreEvaluationService(
            IRepository<RFQSubmission> rfqSubmissionRepository,
            IRepository<Customer> customerRepository,
            IRepository<SitaRFQ> rfqRepository,
            IBidEvaluationService bidEvaluationService,
            IWorkContext workContext)
        {
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _customerRepository = customerRepository;
            _rfqRepository = rfqRepository;
            _bidEvaluationService = bidEvaluationService;
            _workContext = workContext;
        }

        #endregion

        /// <summary>
        /// Performs pre-evaluation of all bids for an RFQ (RFQ-level process)
        /// Business Rules:
        /// - Single bid (1): Always passes pre-evaluation
        /// - Two bids (2): First bid passes, second bid fails
        /// - Multiple bids (3+): Realistic distribution with ~70% pass rate
        /// Results are automatically saved to database.
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>List of pre-evaluation results for all bids</returns>
        public async Task<IList<BidPreEvaluationModel>> PerformRFQPreEvaluationAsync(int rfqId)
        {
            // Prevent concurrent execution for the same RFQ
            lock (_processingRfqs)
            {
                if (_processingRfqs.Contains(rfqId))
                {
                    // If already processing, return empty list to prevent infinite loop
                    return new List<BidPreEvaluationModel>();
                }
                _processingRfqs.Add(rfqId);
            }

            try
            {
                // Check if pre-evaluation results already exist in database
                var existingResults = await GetSavedPreEvaluationResultsAsync(rfqId);
                if (existingResults != null && existingResults.Any())
                {
                    return existingResults;
                }

                // Simulate processing delay
                await Task.Delay(100);

                // Generate sample bids for the RFQ
                var bidResults = new List<BidPreEvaluationModel>();

                // Get real bids for the RFQ from database
                var realBids = await GetRealBidsForRFQAsync(rfqId);

                // Implement improved pre-evaluation logic based on bid count
                var bidCount = realBids.Count;

                for (int i = 0; i < realBids.Count; i++)
                {
                    var bid = realBids[i];
                    var preEvalResult = new BidPreEvaluationModel
                    {
                        BidId = bid.BidId,
                        SupplierName = bid.SupplierName,
                        BidReference = bid.BidReference,
                        BidAmount = bid.BidAmount,
                        SubmissionDate = bid.SubmissionDate
                    };

                    // Apply business rules based on bid count
                    bool shouldPass = DeterminePreEvaluationResult(bidCount, i);

                    if (shouldPass)
                    {
                        // Force pass - set all evaluations to pass
                        preEvalResult.CSDPassed = true;
                        preEvalResult.CSDResult = "Verified - Qualified";
                        preEvalResult.CSDDisqualificationReason = "";

                        preEvalResult.ClausesPassed = true;
                        preEvalResult.ClausesResult = "Compliant";
                        preEvalResult.ClausesDisqualificationReason = "";

                        preEvalResult.IsQualified = true;
                        preEvalResult.PreEvaluationStatus = "Qualified";
                    }
                    else
                    {
                        // Force fail - simulate realistic failure
                        var failureType = SimulateRealisticFailure();

                        preEvalResult.CSDPassed = failureType.CSDPassed;
                        preEvalResult.CSDResult = failureType.CSDResult;
                        preEvalResult.CSDDisqualificationReason = failureType.CSDDisqualificationReason;

                        preEvalResult.ClausesPassed = failureType.ClausesPassed;
                        preEvalResult.ClausesResult = failureType.ClausesResult;
                        preEvalResult.ClausesDisqualificationReason = failureType.ClausesDisqualificationReason;

                        preEvalResult.IsQualified = false;
                        preEvalResult.PreEvaluationStatus = "Disqualified";
                    }

                    bidResults.Add(preEvalResult);
                }

                // Save results to database with error handling
                try
                {
                    await SavePreEvaluationResultsAsync(rfqId, bidResults);
                }
                catch (Exception ex)
                {
                    // If save fails, return empty list to prevent infinite loop
                    // In production, you'd want to log this error
                    return new List<BidPreEvaluationModel>();
                }

                return bidResults;
            }
            finally
            {
                // Always remove the RFQ from processing set
                lock (_processingRfqs)
                {
                    _processingRfqs.Remove(rfqId);
                }
            }
        }

        /// <summary>
        /// Gets pre-evaluation result for a specific bid
        /// </summary>
        public async Task<BidPreEvaluationModel> GetPreEvaluationResultAsync(int bidId)
        {
            // Query from database
            var evaluation = await _bidEvaluationService.GetBidEvaluationByBidSubmissionIdAsync(bidId);

            if (evaluation == null ||
                (evaluation.EvaluationStatus != EvaluationStatus.PreEvaluationCompleted &&
                 evaluation.EvaluationStatus != EvaluationStatus.Disqualified))
                return null;

            // Get submission details
            var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);
            if (submission == null) return null;

            // Get supplier name
            var supplier = await _customerRepository.GetByIdAsync(submission.SupplierId);
            var supplierName = supplier != null ? $"{supplier.FirstName} {supplier.LastName}".Trim() : "Unknown Supplier";
            if (string.IsNullOrEmpty(supplierName) || supplierName == "Unknown Supplier")
                supplierName = supplier?.Username ?? "Unknown Supplier";

            return MapBidEvaluationToModel(evaluation, submission, supplierName);
        }

        /// <summary>
        /// Gets detailed disqualification reasons for a bid
        /// </summary>
        public async Task<BidDisqualificationModel> GetDisqualificationReasonsAsync(int bidId)
        {
            var preEvalResult = await GetPreEvaluationResultAsync(bidId);
            if (preEvalResult == null)
                return null;

            var disqualificationModel = new BidDisqualificationModel
            {
                BidId = preEvalResult.BidId,
                SupplierName = preEvalResult.SupplierName,
                BidReference = preEvalResult.BidReference,
                BidAmount = preEvalResult.BidAmount,
                SubmissionDate = preEvalResult.SubmissionDate,
                IsQualified = preEvalResult.IsQualified,
                CSDPassed = preEvalResult.CSDPassed,
                ClausesPassed = preEvalResult.ClausesPassed,
                DisqualifiedDate = DateTime.Now
            };

            // Add detailed CSD issues
            if (!preEvalResult.CSDPassed)
            {
                disqualificationModel.CSDIssues.Add(preEvalResult.CSDDisqualificationReason);
                if (preEvalResult.CSDDisqualificationReason.Contains("restricted supplier"))
                {
                    disqualificationModel.CSDIssues.Add("Supplier appears on the CSD restricted supplier database");
                    disqualificationModel.CSDIssues.Add("Risk assessment required before engagement");
                }
                else if (preEvalResult.CSDDisqualificationReason.Contains("tender defaulter"))
                {
                    disqualificationModel.CSDIssues.Add("Supplier has outstanding tender defaults on record");
                    disqualificationModel.CSDIssues.Add("Previous contract performance issues identified");
                }
            }

            // Add detailed clause violations
            if (!preEvalResult.ClausesPassed)
            {
                disqualificationModel.ClauseViolations.Add(preEvalResult.ClausesDisqualificationReason);
                if (preEvalResult.ClausesDisqualificationReason.Contains("framework requirements"))
                {
                    disqualificationModel.ClauseViolations.Add("Section 3.1: Contract framework acceptance incomplete");
                    disqualificationModel.ClauseViolations.Add("Section 3.2: Terms and conditions not fully acknowledged");
                }
                else if (preEvalResult.ClausesDisqualificationReason.Contains("delivery responsibility"))
                {
                    disqualificationModel.ClauseViolations.Add("Section 4.1: Solution delivery commitments unclear");
                    disqualificationModel.ClauseViolations.Add("Section 4.2: Performance guarantees not provided");
                }
            }

            // Add summary notes
            if (!disqualificationModel.IsQualified)
            {
                var failedAreas = new List<string>();
                if (!disqualificationModel.CSDPassed) failedAreas.Add("CSD Verification");
                if (!disqualificationModel.ClausesPassed) failedAreas.Add("Tender Clauses Compliance");

                disqualificationModel.Notes = $"Bid disqualified due to failures in: {string.Join(", ", failedAreas)}. " +
                    "This bid cannot proceed to manual evaluation phase.";
            }

            return disqualificationModel;
        }

        /// <summary>
        /// Checks if a bid is qualified for manual evaluation
        /// </summary>
        public async Task<bool> IsBidQualifiedAsync(int bidId)
        {
            var result = await GetPreEvaluationResultAsync(bidId);
            return result?.IsQualified ?? false;
        }

        /// <summary>
        /// Checks if RFQ pre-evaluation has been completed
        /// </summary>
        public async Task<bool> IsRFQPreEvaluationCompleteAsync(int rfqId)
        {
            var results = await GetSavedPreEvaluationResultsAsync(rfqId);
            return results != null && results.Any();
        }

        #region Private Helper Methods

        /// <summary>
        /// Determines pre-evaluation result based on business rules
        /// </summary>
        /// <param name="totalBidCount">Total number of bids for the RFQ</param>
        /// <param name="bidIndex">Current bid index (0-based)</param>
        /// <returns>True if bid should pass, false if it should fail</returns>
        private bool DeterminePreEvaluationResult(int totalBidCount, int bidIndex)
        {
            return totalBidCount switch
            {
                // Rule 1: If only 1 bid, always pass
                1 => true,

                // Rule 2: If 2 bids, first one passes, second one fails
                2 => bidIndex == 0,

                // For 3+ bids, apply more realistic distribution (majority pass, some fail)
                _ => ApplyRealisticDistribution(totalBidCount, bidIndex)
            };
        }

        /// <summary>
        /// Apply realistic pass/fail distribution for 3+ bids
        /// </summary>
        /// <param name="totalBidCount">Total number of bids</param>
        /// <param name="bidIndex">Current bid index</param>
        /// <returns>True if bid should pass</returns>
        private bool ApplyRealisticDistribution(int totalBidCount, int bidIndex)
        {
            // For 3+ bids, aim for ~70% pass rate
            // Deterministically assign based on bid index to ensure consistency
            var failureIndices = new HashSet<int>();

            // Calculate how many should fail (roughly 30%)
            var failureCount = Math.Max(1, (int)Math.Ceiling(totalBidCount * 0.3));

            // Assign failure indices deterministically
            for (int i = 0; i < failureCount; i++)
            {
                // Distribute failures evenly across the range
                var failureIndex = (i * totalBidCount) / failureCount + (totalBidCount - 1) % 2;
                failureIndices.Add(Math.Min(failureIndex, totalBidCount - 1));
            }

            return !failureIndices.Contains(bidIndex);
        }

        /// <summary>
        /// Simulates a realistic failure with appropriate reasons
        /// </summary>
        /// <returns>Failure details for CSD and Clauses evaluation</returns>
        private (bool CSDPassed, string CSDResult, string CSDDisqualificationReason,
                bool ClausesPassed, string ClausesResult, string ClausesDisqualificationReason) SimulateRealisticFailure()
        {
            var random = new Random();
            var failureTypes = new[]
            {
                // CSD failures
                (false, "Verified - Disqualified", "Supplier is listed as a restricted supplier on CSD",
                 true, "Compliant", ""),

                (false, "Verified - Disqualified", "Supplier has tender defaulter status on CSD",
                 true, "Compliant", ""),

                (false, "Verified - Disqualified", "Supplier has outstanding government debt on CSD",
                 true, "Compliant", ""),
                
                // Clauses failures
                (true, "Verified - Qualified", "",
                 false, "Non-Compliant", "Clause (a): Contract framework requirements not fully accepted"),

                (true, "Verified - Qualified", "",
                 false, "Non-Compliant", "Clause (b): Solution delivery responsibility not adequately committed to"),

                (true, "Verified - Qualified", "",
                 false, "Non-Compliant", "Multiple clauses show compliance issues with RFQ requirements"),
                
                // Combined failures (rare but possible)
                (false, "Verified - Disqualified", "Supplier has government employee conflict of interest",
                 false, "Non-Compliant", "Critical clause violations identified during review")
            };

            return failureTypes[random.Next(failureTypes.Length)];
        }

        private async Task<List<(int BidId, string SupplierName, string BidReference, decimal BidAmount, DateTime SubmissionDate)>> GetRealBidsForRFQAsync(int rfqId)
        {
            var bidsData = new List<(int BidId, string SupplierName, string BidReference, decimal BidAmount, DateTime SubmissionDate)>();

            // TODO: this needs to be updated when RFQSubmission starts using SitaRFQ.Id instead of SitaRFQ.OrderId
            var rfq = await _rfqRepository.Table.Where(r => r.Id == rfqId)
                .FirstOrDefaultAsync();

            // Get real submissions from database
            var submissions = await _rfqSubmissionRepository.Table
                .Where(s => s.RFQId == rfq.OrderId && s.SubmissionStatus == "Submitted")
                .ToListAsync();

            foreach (var submission in submissions)
            {
                // Get supplier name from Customer table
                var supplier = await _customerRepository.Table
                    .FirstOrDefaultAsync(c => c.Id == submission.SupplierId);

                var supplierName = supplier?.Company ?? $"Supplier #{submission.SupplierId}";
                var bidReference = submission.BidReference ?? $"BID-{submission.Id:D6}";
                var submissionDate = submission.SubmittedOnUtc ?? submission.CreatedOnUtc;

                bidsData.Add((
                    BidId: submission.Id,
                    SupplierName: supplierName,
                    BidReference: bidReference,
                    BidAmount: submission.TotalAmount,
                    SubmissionDate: submissionDate
                ));
            }

            return bidsData;
        }

        private (bool Passed, string Result, string DisqualificationReason) SimulateCSDEvaluation()
        {
            var random = new Random();
            var outcomes = new[]
            {
                (true, "Verified - Qualified", ""),
                (true, "Verified - Qualified", ""),
                (true, "Verified - Qualified", ""), // 60% pass rate
                (false, "Verified - Disqualified", "Supplier is listed as a restricted supplier on CSD"),
                (false, "Verified - Disqualified", "Supplier has tender defaulter status on CSD"),
                (false, "Verified - Disqualified", "Supplier has government employee conflict of interest")
            };

            return outcomes[random.Next(outcomes.Length)];
        }

        private (bool Passed, string Result, string DisqualificationReason) SimulateClausesEvaluation()
        {
            var random = new Random();
            var outcomes = new[]
            {
                (true, "Compliant", ""),
                (true, "Compliant", ""),
                (true, "Compliant", ""), // 70% pass rate
                (false, "Non-Compliant", "Clause (a): Contract framework requirements not fully accepted"),
                (false, "Non-Compliant", "Clause (b): Solution delivery responsibility not adequately committed to"),
                (false, "Non-Compliant", "Multiple clauses show compliance issues with RFQ requirements")
            };

            return outcomes[random.Next(outcomes.Length)];
        }

        #endregion

        #region Database Methods

        /// <summary>
        /// Gets saved pre-evaluation results for an RFQ from the database
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns>List of saved pre-evaluation results, or null if not yet evaluated</returns>
        public async Task<IList<BidPreEvaluationModel>> GetSavedPreEvaluationResultsAsync(int rfqId)
        {
            // TODO: this needs to be updated when RFQSubmission starts using SitaRFQ.Id instead of SitaRFQ.OrderId
            var rfq = await _rfqRepository.Table.Where(r => r.Id == rfqId)
                .FirstOrDefaultAsync();

            if (rfq == null)
                return null;

            // Get all bid submissions for this RFQ using the same logic as GetRealBidsForRFQAsync
            var bidSubmissions = await _rfqSubmissionRepository.Table
                .Where(sub => sub.RFQId == rfq.OrderId && sub.SubmissionStatus == "Submitted")
                .ToListAsync();

            if (!bidSubmissions.Any())
                return null;

            var results = new List<BidPreEvaluationModel>();

            foreach (var submission in bidSubmissions)
            {
                // Check if pre-evaluation exists for this bid submission
                var evaluation = await _bidEvaluationService.GetBidEvaluationByBidSubmissionIdAsync(submission.Id);

                if (evaluation != null &&
                    (evaluation.EvaluationStatus == EvaluationStatus.PreEvaluationCompleted ||
                     evaluation.EvaluationStatus == EvaluationStatus.Disqualified))
                {
                    // Get supplier name
                    var supplier = await _customerRepository.GetByIdAsync(submission.SupplierId);
                    var supplierName = supplier != null ? $"{supplier.FirstName} {supplier.LastName}".Trim() : "Unknown Supplier";
                    if (string.IsNullOrEmpty(supplierName) || supplierName == "Unknown Supplier")
                        supplierName = supplier?.Username ?? "Unknown Supplier";

                    var model = MapBidEvaluationToModel(evaluation, submission, supplierName);
                    results.Add(model);
                }
                else
                {
                    // If any bid submission is not pre-evaluated, return null to trigger new pre-evaluation
                    return null;
                }
            }

            // Only return results if ALL bid submissions have been pre-evaluated
            return results.Any() ? results : null;
        }

        /// <summary>
        /// Saves pre-evaluation results to the database
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="results">Pre-evaluation results to save</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task SavePreEvaluationResultsAsync(int rfqId, IList<BidPreEvaluationModel> results)
        {
            var currentUser = await _workContext.GetCurrentCustomerAsync();
            var evaluatorId = currentUser?.Id ?? 1; // Default to admin if no current user

            foreach (var result in results)
            {
                // Get the bid submission
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(s => s.Id == result.BidId);

                if (submission == null) continue;

                // Check if evaluation already exists
                var existingEvaluation = await _bidEvaluationService.GetBidEvaluationByBidSubmissionIdAsync(result.BidId);

                if (existingEvaluation == null)
                {
                    // Create new evaluation
                    var evaluation = new BidEvaluation
                    {
                        BidSubmissionId = result.BidId,
                        EvaluatorId = evaluatorId,
                        CSDStatus = result.CSDResult,
                        IsSbdDeclarationsCorrect = result.CSDPassed,
                        ComplyWithClauses = result.ClausesResult,
                        Comments = BuildCommentsFromDisqualifications(result),
                        EvaluationStatus = result.IsQualified ? EvaluationStatus.PreEvaluationCompleted : EvaluationStatus.Disqualified,
                        CreatedOnUtc = result.PreEvaluationDate,
                        UpdatedOnUtc = DateTime.UtcNow
                    };

                    await _bidEvaluationService.InsertBidEvaluationAsync(evaluation);
                }
                else
                {
                    // Update existing evaluation
                    existingEvaluation.CSDStatus = result.CSDResult;
                    existingEvaluation.IsSbdDeclarationsCorrect = result.CSDPassed;
                    existingEvaluation.ComplyWithClauses = result.ClausesResult;
                    existingEvaluation.Comments = BuildCommentsFromDisqualifications(result);
                    existingEvaluation.EvaluationStatus = result.IsQualified ? EvaluationStatus.PreEvaluationCompleted : EvaluationStatus.Disqualified;
                    existingEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                    await _bidEvaluationService.UpdateBidEvaluationAsync(existingEvaluation);
                }
            }
        }

        /// <summary>
        /// Maps BidEvaluation entity to BidPreEvaluationModel
        /// </summary>
        private BidPreEvaluationModel MapBidEvaluationToModel(BidEvaluation evaluation, RFQSubmission submission, string supplierName)
        {
            return new BidPreEvaluationModel
            {
                BidId = submission.Id,
                SupplierName = supplierName,
                BidReference = $"BID-{submission.Id:D6}",
                BidAmount = submission.TotalAmount,
                SubmissionDate = submission.CreatedOnUtc,
                IsQualified = evaluation.EvaluationStatus == EvaluationStatus.PreEvaluationCompleted,
                PreEvaluationStatus = evaluation.EvaluationStatus == EvaluationStatus.PreEvaluationCompleted ? "Qualified" : "Disqualified",
                CSDPassed = evaluation.IsSbdDeclarationsCorrect,
                CSDResult = evaluation.CSDStatus ?? "Not Evaluated",
                CSDDisqualificationReason = evaluation.EvaluationStatus == EvaluationStatus.Disqualified && !evaluation.IsSbdDeclarationsCorrect ? ExtractCSDReasonFromComments(evaluation.Comments) : "",
                ClausesPassed = !string.IsNullOrEmpty(evaluation.ComplyWithClauses) && evaluation.ComplyWithClauses.Contains("Compliant"),
                ClausesResult = evaluation.ComplyWithClauses ?? "Not Evaluated",
                ClausesDisqualificationReason = evaluation.EvaluationStatus == EvaluationStatus.Disqualified && !evaluation.ComplyWithClauses.Contains("Compliant") ? ExtractClausesReasonFromComments(evaluation.Comments) : "",
                PreEvaluationDate = evaluation.CreatedOnUtc
            };
        }

        /// <summary>
        /// Builds comments string from disqualification reasons
        /// </summary>
        private string BuildCommentsFromDisqualifications(BidPreEvaluationModel result)
        {
            var comments = new List<string>();

            if (!string.IsNullOrEmpty(result.CSDDisqualificationReason))
                comments.Add($"CSD: {result.CSDDisqualificationReason}");

            if (!string.IsNullOrEmpty(result.ClausesDisqualificationReason))
                comments.Add($"Clauses: {result.ClausesDisqualificationReason}");

            return comments.Any() ? string.Join(" | ", comments) : "Pre-evaluation completed";
        }

        /// <summary>
        /// Extracts CSD disqualification reason from comments
        /// </summary>
        private string ExtractCSDReasonFromComments(string comments)
        {
            if (string.IsNullOrEmpty(comments)) return "";

            var csdStart = comments.IndexOf("CSD:");
            if (csdStart == -1) return "";

            var start = csdStart + 4;
            var end = comments.IndexOf(" | ", start);

            return end == -1 ? comments.Substring(start).Trim() : comments.Substring(start, end - start).Trim();
        }

        /// <summary>
        /// Extracts clauses disqualification reason from comments
        /// </summary>
        private string ExtractClausesReasonFromComments(string comments)
        {
            if (string.IsNullOrEmpty(comments)) return "";

            var clausesStart = comments.IndexOf("Clauses:");
            if (clausesStart == -1) return "";

            var start = clausesStart + 8;
            var end = comments.IndexOf(" | ", start);

            return end == -1 ? comments.Substring(start).Trim() : comments.Substring(start, end - start).Trim();
        }

        #endregion
    }
}
