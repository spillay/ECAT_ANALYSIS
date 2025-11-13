using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Service for managing RFQ evaluation data
    /// </summary>
    public class RFQEvaluationService : IRFQEvaluationService
    {
        #region Fields

        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly IRepository<RFQQuestionnaire> _rfqQuestionnaireRepository;
        private readonly IRepository<RFQQuestion> _rfqQuestionRepository;
        private readonly IRepository<RFQQuestionResponse> _rfqQuestionResponseRepository;

        #endregion

        #region Ctor

        public RFQEvaluationService(
            IRepository<SitaRFQ> rfqRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository,
            IRepository<Customer> customerRepository,
            IBidEvaluationService bidEvaluationService,
            IRepository<RFQQuestionnaire> rfqQuestionnaireRepository,
            IRepository<RFQQuestion> rfqQuestionRepository,
            IRepository<RFQQuestionResponse> rfqQuestionResponseRepository)
        {
            _rfqRepository = rfqRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _customerRepository = customerRepository;
            _bidEvaluationService = bidEvaluationService;
            _rfqQuestionnaireRepository = rfqQuestionnaireRepository;
            _rfqQuestionRepository = rfqQuestionRepository;
            _rfqQuestionResponseRepository = rfqQuestionResponseRepository;
        }

        #endregion

        #region Methods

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
        public virtual async Task<PendingEvaluationModel> GetPendingEvaluationDataAsync(
            PendingEvaluationFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50)
        {
            filterCriteria ??= new PendingEvaluationFilterModel();

            // Query RFQs with PendingEvaluation status (40)
            var query = _rfqRepository.Table.Where(rfq => rfq.StatusId == 40); // RfqStatus.PendingEvaluation

            // Apply filters
            if (!string.IsNullOrEmpty(filterCriteria.Department))
            {
                query = query.Where(rfq => rfq.Department.Contains(filterCriteria.Department));
            }

            if (!string.IsNullOrEmpty(filterCriteria.SearchTerm))
            {
                query = query.Where(rfq =>
                    rfq.Title.Contains(filterCriteria.SearchTerm) ||
                    rfq.RfqNumber.Contains(filterCriteria.SearchTerm));
            }

            // Order by created date descending (newest first)
            query = query.OrderByDescending(rfq => rfq.CreatedOnUtc);

            // Get paged data
            var pagedRFQs = query.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            // Create RFQ evaluation models
            var rfqModels = new List<RFQEvaluationCardModel>();
            foreach (var rfq in pagedRFQs)
            {
                var submissionCount = await GetRFQSubmissionCountAsync(rfq.Id);

                // Determine actual evaluation status considering pre-evaluation progress
                var actualStatus = await GetActualRFQEvaluationStatusAsync(rfq);

                var rfqModel = new RFQEvaluationCardModel
                {
                    RFQId = rfq.Id,
                    RfqNumber = rfq.RfqNumber ?? $"RFQ #{rfq.Id}",
                    Title = rfq.Title,
                    Department = rfq.Department ?? string.Empty,
                    SubmissionDeadline = rfq.ClosingDateUtc,
                    SubmissionCount = submissionCount,
                    CreatedOnUtc = rfq.CreatedOnUtc,
                    Priority = DeterminePriority(rfq.ClosingDateUtc),
                    Status = actualStatus.StatusText,
                    StatusClass = actualStatus.StatusClass
                };
                Console.WriteLine($"RFQ Model Created: {rfqModel.RfqNumber}");
                rfqModels.Add(rfqModel);
            }

            // Get summary statistics
            var summaryStats = await GetEvaluationSummaryAsync();

            return new PendingEvaluationModel
            {
                RFQs = rfqModels,
                SummaryStatistics = summaryStats,
                FilterCriteria = filterCriteria
            };
        }

        /// <summary>
        /// Gets the count of submissions for an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the submission count
        /// </returns>
        public virtual Task<int> GetRFQSubmissionCountAsync(int rfqId)
        {
            var count = _rfqSubmissionRepository.Table
                .Where(submission => submission.RFQId == rfqId && !submission.IsDraft)
                .Count();
            return Task.FromResult(count);
        }

        /// <summary>
        /// Gets summary statistics for the evaluation dashboard
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the summary statistics
        /// </returns>
        public virtual Task<EvaluationSummaryModel> GetEvaluationSummaryAsync()
        {
            // Get all pending RFQs
            var pendingRFQs = _rfqRepository.Table
                .Where(rfq => rfq.StatusId == 40) // RfqStatus.PendingEvaluation
                .ToList();

            // Count total submissions for pending RFQs
            var totalSubmissions = 0;
            var urgentCount = 0;

            foreach (var rfq in pendingRFQs)
            {
                var submissionCount = GetRFQSubmissionCountAsync(rfq.Id).Result;
                totalSubmissions += submissionCount;

                // Check if urgent (deadline within 3 days)
                if (rfq.ClosingDateUtc.HasValue)
                {
                    var daysUntilDeadline = (rfq.ClosingDateUtc.Value - DateTime.UtcNow).Days;
                    if (daysUntilDeadline <= 3)
                        urgentCount++;
                }
            }

            // Get unique department count
            var departmentCount = pendingRFQs
                .Where(rfq => !string.IsNullOrEmpty(rfq.Department))
                .Select(rfq => rfq.Department)
                .Distinct()
                .Count();

            var result = new EvaluationSummaryModel
            {
                TotalRFQs = pendingRFQs.Count,
                DepartmentCount = departmentCount,
                TotalSubmissions = totalSubmissions,
                UrgentRFQs = urgentCount
            };

            return Task.FromResult(result);
        }

        /// <summary>
        /// Gets available departments from pending RFQs
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of departments
        /// </returns>
        public virtual Task<IList<string>> GetAvailableDepartmentsAsync()
        {
            var departments = _rfqRepository.Table
                .Where(rfq => rfq.StatusId == 40 && !string.IsNullOrEmpty(rfq.Department)) // RfqStatus.PendingEvaluation
                .Select(rfq => rfq.Department)
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            IList<string> result = departments;
            return Task.FromResult(result);
        }

        public virtual Task<SitaRFQ> GetRFQByIdAsync(int rfqId)
        {
            return _rfqRepository.Table
                .FirstOrDefaultAsync(r => r.Id == rfqId);
        }

        public virtual async Task StartEvaluationAsync(SitaRFQ rfq, int customerId)
        {
            if (rfq == null)
                return;

            rfq.StatusId = (int)RfqStatus.EvaluationInProgress;
            rfq.EvaluationStartedOnUtc = DateTime.UtcNow;
            rfq.EvaluatedBy = customerId;
            await _rfqRepository.UpdateAsync(rfq);
        }

        /// <summary>
        /// Gets RFQ evaluation data for a specific RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the RFQ evaluation details
        /// </returns>
        public virtual async Task<RFQEvaluationDetailsModel> GetRFQEvaluationDetailsAsync(SitaRFQ rfq)
        {
            if (rfq == null)
                return null;

            var model = new RFQEvaluationDetailsModel
            {
                RFQId = rfq.Id,
                RFQNumber = rfq.RfqNumber ?? $"RFQ #{rfq.Id}",
                Title = rfq.Title ?? $"RFQ #{rfq.Id}",
                Description = rfq.Description ?? $"Request for quotation based on order #{rfq.Id}",
                Department = rfq.Department ?? "N/A",
                PublicationDate = rfq.CreatedOnUtc,
                ClosingDate = rfq.ClosingDateUtc ?? rfq.CreatedOnUtc.AddDays(30),
                ProjectedBudget = 0 // Not available in current domain model
            };

            // Get submissions for this RFQ
            var submissions = await _rfqSubmissionRepository.Table
                .Where(s => s.RFQId == rfq.Id && s.SubmissionStatus == "Submitted")
                .ToListAsync();

            foreach (var submission in submissions)
            {
                // Get supplier name from Customer table
                var supplier = await _customerRepository.Table
                    .FirstOrDefaultAsync(c => c.Id == submission.SupplierId);

                // Get evaluation status from database
                var evaluation = await _bidEvaluationService.GetBidEvaluationByBidSubmissionIdAsync(submission.Id);
                var evaluationStatus = GetEvaluationStatusDisplay(evaluation);
                var canStartEvaluation = CanStartEvaluationForSubmission(evaluation);

                // Get questionnaire data for all relevant questionnaire types
                var questionnaireData = await GetQuestionnaireDataForSubmissionAsync(submission.Id, new[] { "RFQDisclosure", "RFQClauses" });

                var submissionModel = new RFQSubmissionEvaluationModel
                {
                    SubmissionId = submission.Id,
                    SupplierId = submission.SupplierId,
                    SupplierName = supplier?.Company ?? $"Supplier #{submission.SupplierId}",
                    BidReference = submission.BidReference,
                    TotalAmount = submission.TotalAmount,
                    SubmissionDate = submission.SubmittedOnUtc ?? submission.CreatedOnUtc,
                    IsQualified = evaluation?.EvaluationStatus == EvaluationStatus.PreEvaluationCompleted,
                    CSDPassed = evaluation?.IsSbdDeclarationsCorrect ?? false,
                    ClausesPassed = !string.IsNullOrEmpty(evaluation?.ComplyWithClauses) && evaluation.ComplyWithClauses.Contains("Compliant"),
                    EvaluationStatus = evaluationStatus,
                    CanStartEvaluation = canStartEvaluation,
                    ShowViewReasons = evaluation?.EvaluationStatus == EvaluationStatus.Disqualified,
                    AcceptAllSpecialConditions = submission.AcceptAllSpecialConditions,
                    NonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty,
                    AlternativeSolution = submission.AlternativeSolution ?? string.Empty,
                    QuestionnaireData = questionnaireData
                };

                model.Submissions.Add(submissionModel);
            }

            return model;
        }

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
        public virtual async Task<EvaluationInProgressModel> GetInProgressEvaluationDataAsync(
            InProgressFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50)
        {
            filterCriteria ??= new InProgressFilterModel();

            // Query RFQs with InProgress status (50) - assuming this represents evaluation in progress
            var query = _rfqRepository.Table.Where(rfq => rfq.StatusId == 50); // RfqStatus.EvaluationInProgress

            // Apply filters
            if (!string.IsNullOrEmpty(filterCriteria.Department))
            {
                query = query.Where(rfq => rfq.Department.Contains(filterCriteria.Department));
            }

            if (!string.IsNullOrEmpty(filterCriteria.SearchTerm))
            {
                query = query.Where(rfq =>
                    rfq.Title.Contains(filterCriteria.SearchTerm) ||
                    rfq.RfqNumber.Contains(filterCriteria.SearchTerm));
            }

            // Order by created date descending (newest first)
            query = query.OrderByDescending(rfq => rfq.CreatedOnUtc);

            // Get paged data
            var pagedRFQs = query.Skip(pageIndex * pageSize).Take(pageSize).ToList();

            // Create RFQ evaluation progress models
            var inProgressRFQs = new List<RFQEvaluationProgressModel>();
            int totalSubmissionsInProgress = 0;
            int totalEvaluatedSubmissions = 0;

            foreach (var rfq in pagedRFQs)
            {
                var submissionCount = await GetRFQSubmissionCountAsync(rfq.Id);
                var evaluatedCount = await GetEvaluatedSubmissionCountAsync(rfq.Id);

                totalSubmissionsInProgress += submissionCount;
                totalEvaluatedSubmissions += evaluatedCount;

                var rfqModel = new RFQEvaluationProgressModel
                {
                    RFQId = rfq.Id,
                    Title = rfq.Title ?? $"RFQ #{rfq.Id}",
                    RFQNumber = rfq.RfqNumber ?? $"RFQ #{rfq.Id}",
                    Department = rfq.Department ?? "N/A",
                    PublicationDate = rfq.PublicationDateUtc ?? rfq.CreatedOnUtc,
                    ClosingDate = rfq.ClosingDateUtc ?? rfq.CreatedOnUtc.AddDays(30),
                    ProjectedBudget = 0, //todo: add when the field is added to the model
                    TotalSubmissions = submissionCount,
                    EvaluatedSubmissions = evaluatedCount,
                    CreatedOnUtc = rfq.CreatedOnUtc
                };

                // Apply progress filter if specified
                if (!string.IsNullOrEmpty(filterCriteria.Progress) &&
                    rfqModel.ProgressCategory != filterCriteria.Progress)
                    continue;

                inProgressRFQs.Add(rfqModel);
            }

            // Create the model
            var model = new EvaluationInProgressModel
            {
                InProgressRFQs = inProgressRFQs,
                FilterCriteria = filterCriteria,
                SummaryStatistics = new InProgressSummaryModel
                {
                    TotalInProgressRFQs = inProgressRFQs.Count,
                    TotalSubmissionsInProgress = totalSubmissionsInProgress,
                    TotalEvaluatedSubmissions = totalEvaluatedSubmissions
                }
            };

            return model;
        }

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
        public async Task<CompletedEvaluationModel> GetCompletedEvaluationDataAsync(
            CompletedEvaluationFilterModel filterCriteria = null,
            int pageIndex = 0,
            int pageSize = 50)
        {
            filterCriteria ??= new CompletedEvaluationFilterModel();

            // Query for RFQs with completed evaluations
            var query = _rfqRepository.Table
                .Where(rfq => rfq.StatusId == (int)RfqStatus.Evaluated);

            // Apply department filter
            if (!string.IsNullOrEmpty(filterCriteria.Department) && filterCriteria.Department != "all")
            {
                query = query.Where(rfq => rfq.Department.ToLower().Contains(filterCriteria.Department.ToLower()));
            }

            // Apply search term filter
            if (!string.IsNullOrEmpty(filterCriteria.SearchTerm))
            {
                var searchTerm = filterCriteria.SearchTerm.ToLower();
                query = query.Where(rfq =>
                    rfq.Title.ToLower().Contains(searchTerm) ||
                    rfq.RfqNumber.ToLower().Contains(searchTerm) ||
                    rfq.Description.ToLower().Contains(searchTerm));
            }

            // Apply date range filters (using CreatedOnUtc since UpdatedOnUtc doesn't exist)
            if (filterCriteria.CompletionDateFrom.HasValue)
            {
                query = query.Where(rfq => rfq.CreatedOnUtc >= filterCriteria.CompletionDateFrom.Value);
            }
            if (filterCriteria.CompletionDateTo.HasValue)
            {
                query = query.Where(rfq => rfq.CreatedOnUtc <= filterCriteria.CompletionDateTo.Value.AddDays(1));
            }

            // Apply time period filter
            if (!string.IsNullOrEmpty(filterCriteria.TimePeriod))
            {
                var now = DateTime.UtcNow;
                DateTime fromDate = filterCriteria.TimePeriod switch
                {
                    "this-month" => new DateTime(now.Year, now.Month, 1),
                    "last-month" => new DateTime(now.Year, now.Month, 1).AddMonths(-1),
                    "this-quarter" => new DateTime(now.Year, ((now.Month - 1) / 3) * 3 + 1, 1),
                    _ => DateTime.MinValue
                };

                if (fromDate != DateTime.MinValue)
                {
                    var toDate = filterCriteria.TimePeriod switch
                    {
                        "this-month" => new DateTime(now.Year, now.Month, 1).AddMonths(1).AddDays(-1),
                        "last-month" => new DateTime(now.Year, now.Month, 1).AddDays(-1),
                        "this-quarter" => new DateTime(now.Year, ((now.Month - 1) / 3) * 3 + 1, 1).AddMonths(3).AddDays(-1),
                        _ => DateTime.MaxValue
                    };

                    query = query.Where(rfq => rfq.CreatedOnUtc >= fromDate && rfq.CreatedOnUtc <= toDate);
                }
            }

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Apply pagination
            var completedRfqs = await query
                .OrderByDescending(rfq => rfq.CreatedOnUtc) // Use CreatedOnUtc instead of UpdatedOnUtc
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var completedRfqModels = new List<CompletedRFQModel>();

            foreach (var rfq in completedRfqs)
            {
                // Get submissions for this RFQ
                var submissions = await _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfq.Id && s.SubmissionStatus == "Submitted")
                    .ToListAsync();

                // Calculate qualified submissions (assuming pre-evaluation data exists)
                var qualifiedSubmissions = submissions.Count; // This would need actual evaluation data

                // Get winning bid information (placeholder logic)
                var winningSubmission = submissions.OrderBy(s => s.TotalAmount).FirstOrDefault();
                string winningSupplier = null;
                decimal? winningBidAmount = null;

                if (winningSubmission != null)
                {
                    var supplier = await _customerRepository.Table
                        .FirstOrDefaultAsync(c => c.Id == winningSubmission.SupplierId);
                    winningSupplier = supplier?.Company ?? $"Supplier #{winningSubmission.SupplierId}";
                    winningBidAmount = winningSubmission.TotalAmount;
                }

                var completedRfqModel = new CompletedRFQModel
                {
                    RFQId = rfq.Id,
                    Title = $"{rfq.RfqNumber} - {rfq.Title}",
                    ReferenceNumber = rfq.RfqNumber,
                    PublicationDate = rfq.PublishedOnUtc ?? rfq.CreatedOnUtc,
                    Department = rfq.Department ?? "General",
                    CompletionDate = rfq.CreatedOnUtc, // Use available date field
                    TotalSubmissions = submissions.Count,
                    TotalBudget = 0, // SitaRFQ doesn't have TotalBudget property, use 0 for now
                    QualifiedSubmissions = qualifiedSubmissions,
                    WinningSupplier = winningSupplier,
                    WinningBidAmount = winningBidAmount,
                    HasReports = true // Assume reports are always available for completed evaluations
                };

                completedRfqModels.Add(completedRfqModel);
            }

            // Calculate summary statistics
            var allCompletedRfqs = await _rfqRepository.Table
                .Where(rfq => rfq.StatusId == (int)RfqStatus.Evaluated)
                .ToListAsync();

            var thisMonth = DateTime.UtcNow;
            var thisMonthStart = new DateTime(thisMonth.Year, thisMonth.Month, 1);
            var completedThisMonth = allCompletedRfqs.Count(rfq => rfq.CreatedOnUtc >= thisMonthStart);

            var totalValue = 0m; // Since SitaRFQ doesn't have TotalBudget, use 0 for now
            var averageSubmissions = allCompletedRfqs.Count > 0
                ? (decimal)await _rfqSubmissionRepository.Table
                    .Where(s => allCompletedRfqs.Select(rfq => rfq.Id).Contains(s.RFQId))
                    .CountAsync() / allCompletedRfqs.Count
                : 0m;

            var summaryStatistics = new CompletedEvaluationSummaryModel
            {
                TotalCompletedRFQs = allCompletedRfqs.Count,
                TotalValue = totalValue,
                AverageSubmissionsPerRFQ = Math.Round(averageSubmissions, 1),
                CompletionRate = 100m, // Assuming 100% for completed evaluations
                CompletedThisMonth = completedThisMonth
            };

            var model = new CompletedEvaluationModel
            {
                CompletedRFQs = completedRfqModels,
                FilterCriteria = filterCriteria,
                SummaryStatistics = summaryStatistics,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            return model;
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Gets the number of evaluated submissions for an RFQ
        /// </summary>
        protected virtual async Task<int> GetEvaluatedSubmissionCountAsync(int rfqId)
        {
            // For now, we'll simulate this - in a real implementation this would check
            // evaluation completion status in a separate evaluation results table
            var totalSubmissions = await GetRFQSubmissionCountAsync(rfqId);

            // Simulate some evaluations being completed (for demo purposes)
            // In reality, this would query an evaluation results or bid evaluation table
            return totalSubmissions > 0 ? (int)Math.Floor(totalSubmissions * 0.3) : 0; // 30% evaluated on average
        }

        /// <summary>
        /// Determines the priority level based on submission deadline
        /// </summary>
        /// <param name="closingDateUtc">Closing date UTC</param>
        /// <returns>Priority level (High, Medium, Low)</returns>
        private static string DeterminePriority(DateTime? closingDateUtc)
        {
            if (!closingDateUtc.HasValue)
                return "Medium";

            var daysUntilDeadline = (closingDateUtc.Value - DateTime.UtcNow).Days;

            return daysUntilDeadline switch
            {
                <= 3 => "High",
                <= 7 => "Medium",
                _ => "Low"
            };
        }

        private static string getStatusText(int statusId)
        {
            return statusId switch
            {
                (int)RfqStatus.Draft => "DRAFT",
                (int)RfqStatus.Published => "PUBLISHED",
                (int)RfqStatus.PendingEvaluation => "PENDING EVALUATION",
                (int)RfqStatus.EvaluationInProgress => "EVALUATION IN PROGRESS",
                (int)RfqStatus.Evaluated => "EVALUATION COMPLETED",
                (int)RfqStatus.Closed => "CLOSED",
                _ => "UNKNOWN"
            };
        }

        /// <summary>
        /// Gets the actual evaluation status considering both RFQ status and evaluation progress
        /// </summary>
        private async Task<(string StatusText, string StatusClass)> GetActualRFQEvaluationStatusAsync(SitaRFQ rfq)
        {
            // If RFQ is not in pending evaluation status, use the standard status
            if (rfq.StatusId != 40) // Not PendingEvaluation
            {
                return (getStatusText(rfq.StatusId), getStatusClass(rfq.StatusId));
            }

            // For pending evaluation RFQs, check if pre-evaluation has started
            var submissions = await _rfqSubmissionRepository.Table
                .Where(s => s.RFQId == rfq.Id && s.SubmissionStatus == "Submitted")
                .ToListAsync();

            if (!submissions.Any())
            {
                return ("PENDING EVALUATION", "pending-evaluation");
            }

            // Check evaluation status for submissions
            var evaluationStatuses = new List<EvaluationStatus>();
            foreach (var submission in submissions)
            {
                var evaluation = await _bidEvaluationService.GetBidEvaluationByBidSubmissionIdAsync(submission.Id);
                if (evaluation != null)
                {
                    evaluationStatuses.Add(evaluation.EvaluationStatus);
                }
            }

            if (!evaluationStatuses.Any())
            {
                return ("PENDING EVALUATION", "pending-evaluation");
            }

            // Determine overall status based on evaluation progress
            if (evaluationStatuses.Any(s => s == EvaluationStatus.InProgress || s == EvaluationStatus.Qualified))
            {
                return ("EVALUATION IN PROGRESS", "evaluation-in-progress");
            }
            else if (evaluationStatuses.All(s => s == EvaluationStatus.PreEvaluationCompleted || s == EvaluationStatus.Disqualified))
            {
                return ("PRE-EVALUATION COMPLETED", "pre-evaluation-completed");
            }
            else if (evaluationStatuses.Any(s => s == EvaluationStatus.PreEvaluationInProgress))
            {
                return ("PRE-EVALUATION IN PROGRESS", "pre-evaluation-in-progress");
            }
            else
            {
                return ("PENDING EVALUATION", "pending-evaluation");
            }
        }

        /// <summary>
        /// Gets the display text for evaluation status based on BidEvaluation entity
        /// </summary>
        private static string GetEvaluationStatusDisplay(BidEvaluation evaluation)
        {
            if (evaluation == null)
                return "NOT STARTED";

            return evaluation.EvaluationStatus switch
            {
                EvaluationStatus.NotStarted => "NOT STARTED",
                EvaluationStatus.PreEvaluationPending => "PRE-EVALUATION PENDING",
                EvaluationStatus.PreEvaluationInProgress => "PRE-EVALUATION IN PROGRESS",
                EvaluationStatus.PreEvaluationCompleted => "PRE-EVALUATION COMPLETED",
                EvaluationStatus.InProgress => "IN PROGRESS",
                EvaluationStatus.Disqualified => "DISQUALIFIED",
                EvaluationStatus.Qualified => "QUALIFIED",
                EvaluationStatus.Awarded => "AWARDED",
                _ => "UNKNOWN"
            };
        }

        /// <summary>
        /// Gets screening report data for RFQs that have received bid submissions
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the screening report model
        /// </returns>
        public async Task<ScreeningReportModel> GetScreeningReportDataAsync()
        {
            var model = new ScreeningReportModel();

            // Get all published RFQs with their submission data (if any)
            var rfqsWithSubmissionData = from rfq in _rfqRepository.Table
                                         join submission in _rfqSubmissionRepository.Table
                                             on rfq.Id equals submission.RFQId into submissions
                                         from submission in submissions.Where(s => s.SubmissionStatus == "Submitted").DefaultIfEmpty()
                                         where rfq.StatusId == (int)RfqStatus.Published ||
                                                rfq.StatusId == (int)RfqStatus.PendingEvaluation ||
                                                rfq.StatusId == (int)RfqStatus.EvaluationInProgress ||
                                                rfq.StatusId == (int)RfqStatus.Evaluated
                                         group submission by new
                                         {
                                             rfq.Id,
                                             rfq.RfqNumber,
                                             rfq.Title,
                                             rfq.Department,
                                             rfq.PublicationDateUtc,
                                             rfq.ClosingDateUtc,
                                             rfq.StatusId
                                         } into g
                                         select new
                                         {
                                             RFQ = new SitaRFQ
                                             {
                                                 Id = g.Key.Id,
                                                 RfqNumber = g.Key.RfqNumber,
                                                 Title = g.Key.Title,
                                                 Department = g.Key.Department,
                                                 PublicationDateUtc = g.Key.PublicationDateUtc,
                                                 ClosingDateUtc = g.Key.ClosingDateUtc,
                                                 StatusId = g.Key.StatusId
                                             },
                                             SubmissionCount = g.Count(s => s != null),
                                             AverageBidAmount = g.Where(s => s != null).Any() ? g.Where(s => s != null).Average(s => s.TotalAmount) : 0m
                                         };

            var rfqList = rfqsWithSubmissionData.ToList();

            foreach (var item in rfqList)
            {
                var rfqModel = new ScreeningReportRFQModel
                {
                    Id = item.RFQ.Id,
                    RfqNumber = item.RFQ.RfqNumber ?? $"RFQ-{item.RFQ.Id:D6}",
                    Title = item.RFQ.Title,
                    Department = item.RFQ.Department,
                    PublicationDate = item.RFQ.PublicationDateUtc,
                    PublicationDateString = item.RFQ.PublicationDateUtc?.ToString("MMM dd, yyyy") ?? "N/A",
                    ClosingDate = item.RFQ.ClosingDateUtc,
                    ClosingDateString = item.RFQ.ClosingDateUtc?.ToString("MMM dd, yyyy") ?? "N/A",
                    SubmissionCount = item.SubmissionCount,
                    AverageBidAmount = item.AverageBidAmount,
                    AverageBidAmountString = item.AverageBidAmount > 0 ? $"R {item.AverageBidAmount:N2}" : "N/A",
                    IsPastClosingDate = item.RFQ.ClosingDateUtc.HasValue && item.RFQ.ClosingDateUtc.Value < DateTime.UtcNow
                };

                // Set status based on submissions and closing date
                if (rfqModel.SubmissionCount > 0)
                {
                    rfqModel.Status = "BIDS RECEIVED";
                    rfqModel.StatusClass = "bids-received";
                }
                else if (rfqModel.IsPastClosingDate)
                {
                    rfqModel.Status = "NO BIDS";
                    rfqModel.StatusClass = "no-bids-closed";
                }
                else
                {
                    rfqModel.Status = "NO BIDS";
                    rfqModel.StatusClass = "no-bids-open";
                }

                // For demonstration, set a sample projected budget
                // In a real implementation, this would come from the RFQ data
                rfqModel.ProjectedBudget = item.AverageBidAmount * 1.1m; // Assume 10% buffer
                rfqModel.ProjectedBudgetString = rfqModel.ProjectedBudget > 0 ? $"R {rfqModel.ProjectedBudget:N2}" : "N/A";

                model.RFQs.Add(rfqModel);
            }

            // Order by closing date descending (most recent first)
            model.RFQs = model.RFQs.OrderByDescending(r => r.ClosingDate).ToList();

            // Set summary statistics
            model.TotalRFQsWithSubmissions = model.RFQs.Count;
            model.TotalSubmissions = model.RFQs.Sum(r => r.SubmissionCount);

            return model;
        }

        /// <summary>
        /// Gets detailed screening report data for a specific RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the screening report detail model
        /// </returns>
        public async Task<ScreeningReportDetailModel> GetScreeningReportDetailAsync(int rfqId)
        {
            var model = new ScreeningReportDetailModel();

            // Get the RFQ
            var rfq = await _rfqRepository.GetByIdAsync(rfqId);
            if (rfq == null || !rfq.IsActive)
            {
                model.RfqFound = false;
                return model;
            }

            // Get all submissions for this RFQ
            var submissions = from submission in _rfqSubmissionRepository.Table
                              join customer in _customerRepository.Table on submission.SupplierId equals customer.Id
                              where submission.RFQId == rfq.Id && !submission.IsDraft
                              orderby submission.SubmittedOnUtc descending
                              select new
                              {
                                  Submission = submission,
                                  SupplierName = customer.Company // or customer.Email if username is not available
                              };

            var submissionList = submissions.ToList();

            // Populate the model
            model.RfqFound = true;
            model.RfqId = rfq.Id;
            model.RfqNumber = rfq.RfqNumber ?? $"RFQ-{rfq.Id:D6}";
            model.Title = rfq.Title;
            model.Department = rfq.Department;
            model.PublicationDate = rfq.PublicationDateUtc;
            model.PublicationDateString = rfq.PublicationDateUtc?.ToString("MMM dd, yyyy") ?? "N/A";
            model.ClosingDate = rfq.ClosingDateUtc;
            model.ClosingDateString = rfq.ClosingDateUtc?.ToString("MMM dd, yyyy") ?? "N/A";
            model.SubmissionCount = submissionList.Count;
            model.IsPastClosingDate = rfq.ClosingDateUtc.HasValue && rfq.ClosingDateUtc.Value < DateTime.UtcNow;

            // Set status based on submissions and closing date
            if (model.SubmissionCount > 0)
            {
                model.Status = "BIDS RECEIVED";
                model.StatusClass = "bids-received";
            }
            else if (model.IsPastClosingDate)
            {
                model.Status = "NO BIDS";
                model.StatusClass = "no-bids-closed";
            }
            else
            {
                model.Status = "NO BIDS";
                model.StatusClass = "no-bids-open";
            }

            // Calculate averages and projected budget
            if (submissionList.Any())
            {
                model.AverageBidAmount = submissionList.Average(s => s.Submission.TotalAmount);
                model.AverageBidAmountString = $"R {model.AverageBidAmount:N2}";
                model.ProjectedBudget = model.AverageBidAmount * 1.1m; // Assume 10% buffer
                model.ProjectedBudgetString = $"R {model.ProjectedBudget:N2}";
            }
            else
            {
                model.AverageBidAmount = 0;
                model.AverageBidAmountString = "N/A";
                model.ProjectedBudget = 0;
                model.ProjectedBudgetString = "N/A";
            }

            // Populate submissions
            foreach (var item in submissionList)
            {
                var submissionModel = new ScreeningReportSubmissionModel
                {
                    Id = item.Submission.Id,
                    SupplierId = item.Submission.SupplierId,
                    SupplierName = item.SupplierName ?? $"Supplier {item.Submission.SupplierId}",
                    BidReference = item.Submission.BidReference ?? $"BID-{item.Submission.Id:D6}",
                    SubmittedOn = item.Submission.SubmittedOnUtc,
                    SubmittedOnString = item.Submission.SubmittedOnUtc?.ToString("MMM dd, yyyy HH:mm") ?? "N/A",
                    TotalAmount = item.Submission.TotalAmount,
                    TotalAmountString = $"R {item.Submission.TotalAmount:N2}",
                    Status = item.Submission.SubmissionStatus ?? "Submitted"
                };

                model.Submissions.Add(submissionModel);
            }

            return model;
        }

        /// <summary>
        /// Determines if evaluation can be started for a submission based on current status
        /// </summary>
        private static bool CanStartEvaluationForSubmission(BidEvaluation evaluation)
        {
            if (evaluation == null)
                return true; // Can start if no evaluation exists

            return evaluation.EvaluationStatus switch
            {
                EvaluationStatus.NotStarted => true,
                EvaluationStatus.PreEvaluationPending => false, // Pre-evaluation in process
                EvaluationStatus.PreEvaluationInProgress => false, // Pre-evaluation in process
                EvaluationStatus.PreEvaluationCompleted => true, // Ready for manual evaluation
                EvaluationStatus.InProgress => false, // Already started
                EvaluationStatus.Disqualified => false, // Cannot evaluate disqualified bids
                EvaluationStatus.Qualified => false, // Already completed
                EvaluationStatus.Awarded => false, // Already completed
                _ => false
            };
        }

        private static string getStatusClass(int statusId)
        {
            return statusId switch
            {
                (int)RfqStatus.Draft => "draft",
                (int)RfqStatus.Published => "published",
                (int)RfqStatus.PendingEvaluation => "pending-evaluation",
                (int)RfqStatus.EvaluationInProgress => "evaluation-in-progress",
                (int)RfqStatus.Evaluated => "evaluation-completed",
                (int)RfqStatus.Closed => "closed",
                _ => "unknown"
            };
        }

        /// <summary>
        /// Gets questionnaire data for a submission for specified questionnaire types
        /// </summary>
        /// <param name="submissionId">The submission ID</param>
        /// <param name="questionnaireTypes">Array of questionnaire types to fetch</param>
        /// <returns>Dictionary of questionnaire data grouped by questionnaire type</returns>
        protected virtual async Task<IDictionary<string, QuestionnaireDataModel>> GetQuestionnaireDataForSubmissionAsync(int submissionId, string[] questionnaireTypes)
        {
            var result = new Dictionary<string, QuestionnaireDataModel>();

            foreach (var questionnaireType in questionnaireTypes)
            {
                var questionnaireData = await GetQuestionnaireDataByTypeAsync(submissionId, questionnaireType);
                if (questionnaireData != null)
                {
                    result[questionnaireType] = questionnaireData;
                }
            }

            return result;
        }

        /// <summary>
        /// Gets questionnaire data for a specific questionnaire type and submission
        /// </summary>
        /// <param name="submissionId">The submission ID</param>
        /// <param name="questionnaireType">The questionnaire type to fetch</param>
        /// <returns>Questionnaire data model or null if not found</returns>
        protected virtual async Task<QuestionnaireDataModel> GetQuestionnaireDataByTypeAsync(int submissionId, string questionnaireType)
        {
            // Find the questionnaire by type
            var questionnaire = await _rfqQuestionnaireRepository.Table
                .FirstOrDefaultAsync(q => q.QuestionnaireType == questionnaireType && q.IsActive);

            if (questionnaire == null)
                return null;

            // Get questions for this questionnaire
            var questions = await _rfqQuestionRepository.Table
                .Where(q => q.RFQQuestionnaireId == questionnaire.Id && q.IsActive)
                .OrderBy(q => q.DisplayOrder)
                .ToListAsync();

            var questionModels = new List<DisclosureQuestionModel>();
            var responseModels = new List<DisclosureResponseModel>();

            foreach (var question in questions)
            {
                questionModels.Add(new DisclosureQuestionModel
                {
                    Id = question.Id,
                    QuestionKey = question.QuestionKey,
                    QuestionText = question.QuestionText,
                    QuestionType = question.QuestionType,
                    Category = question.Category,
                    IsRequired = question.IsRequired,
                    DisplayOrder = question.DisplayOrder
                });

                // Get response for this question and submission
                var response = await _rfqQuestionResponseRepository.Table
                    .FirstOrDefaultAsync(r => r.RFQQuestionId == question.Id &&
                                            r.ContextType == "RFQSubmission" &&
                                            r.ContextId == submissionId);

                if (response != null)
                {
                    responseModels.Add(new DisclosureResponseModel
                    {
                        Id = response.Id,
                        QuestionId = question.Id,
                        ResponseValue = response.ResponseValue,
                        ResponseText = response.ResponseText,
                        NumericValue = response.NumericValue,
                        DateValue = response.DateValue
                    });
                }
            }

            return new QuestionnaireDataModel
            {
                QuestionnaireType = questionnaireType,
                QuestionnaireName = questionnaire.Name,
                Questions = questionModels,
                Responses = responseModels
            };
        }

        public virtual async Task<ScreeningReportModel> GetAllRFQsWithSubmissionsAsync()
        {
            var rfqs = _rfqRepository.Table.ToList();
            var submissions = _rfqSubmissionRepository.Table.ToList();


            var submissionsByRfq = submissions
          .GroupBy(s => s.RFQId)
          .ToDictionary(g => g.Key, g => g.ToList());


            var customers = _customerRepository.Table.ToList();
            var customersById = customers.ToDictionary(c => c.Id, c => c);



            var model = new ScreeningReportModel
            {
                RFQs = new List<ScreeningReportRFQModel>()
            };


            foreach (var rfq in rfqs)
            {
                // Get submissions for this RFQ
                var rfqSubmissions = submissionsByRfq.ContainsKey(rfq.Id)
          ? submissionsByRfq[rfq.Id]
          : new List<RFQSubmission>();



                // Prepare average bid amounts
                var amounts = rfqSubmissions
          .Where(s => s.TotalAmount != null)
          .Select(s => s.TotalAmount)
          .ToList();



                // Map RFQ to view model
                var rfqModel = new ScreeningReportRFQModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber,
                    Title = rfq.Title,
                    Department = rfq.Department,
                    PublicationDate = rfq.PublicationDateUtc,
                    PublicationDateString = rfq.PublicationDateUtc?.ToString("dd MMM yyyy"),
                    ClosingDate = rfq.ClosingDateUtc,
                    ClosingDateString = rfq.ClosingDateUtc?.ToString("dd MMM yyyy HH:mm"),
                    Status = rfq.StatusId.ToString(),
                    StatusClass = rfq.ClosingDateUtc < DateTime.UtcNow ? "text-danger" : "text-success",
                    IsPastClosingDate = rfq.ClosingDateUtc < DateTime.UtcNow,
                    SubmissionCount = rfqSubmissions.Count,
                    AverageBidAmount = amounts.Any() ? amounts.Average() : (decimal?)null,
                    AverageBidAmountString = amounts.Any() ? amounts.Average().ToString("C") : string.Empty,
                    Submissions = rfqSubmissions.Select(s =>
                    {
                        customersById.TryGetValue(s.SupplierId, out var supplier);
                        var supplierName = supplier != null ? supplier.Email : $"Supplier #{s.SupplierId}";



                        return new ScreeningReportSubmissionModel
                        {
                            Id = s.Id,
                            SupplierId = s.SupplierId,
                            SupplierName = supplierName,
                            BidReference = s.BidReference,
                            SubmittedOn = s.SubmittedOnUtc,
                            SubmittedOnString = s.SubmittedOnUtc?.ToString("dd MMM yyyy HH:mm"),
                            TotalAmount = s.TotalAmount,
                            TotalAmountString = s.TotalAmount.ToString("C"),
                            Status = s.SubmissionStatus
                        };
                    }).ToList()
                };



                model.RFQs.Add(rfqModel);
            }



            // Footer totals
            model.TotalRFQsWithSubmissions = model.RFQs.Count(r => r.SubmissionCount > 0);
            model.TotalSubmissions = model.RFQs.Sum(r => r.SubmissionCount);



            return model;
        }


        #endregion
    }
}
