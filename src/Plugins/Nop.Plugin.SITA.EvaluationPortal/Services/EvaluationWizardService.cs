using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.SITA.Core.Controllers;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Logging;


namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the evaluation wizard service implementation
    /// </summary>
    public partial class EvaluationWizardService : IEvaluationWizardService
    {
        #region Fields

        private readonly IRepository<PreferentialGoalType> _goalTypeRepo;
        private readonly IEvaluationStepCompletionService _stepCompletionService;
        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly ISitaTableBuilderService _tableBuilderService;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<SitaRFQPreferentialGoals> _sitaPreferentialGoalsRepository;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;

        private readonly IRepository<RFQSubmissionPreferentialGoal> _rfqSubmissionPreferentialGoalRepository;
        private readonly IRepository<BidEvaluation> _bidEvaluationRepository;
        private readonly IRepository<RFQQuestionnaire> _rfqQuestionnaireRepository;
        private readonly IRepository<RFQQuestion> _rfqQuestionRepository;
        private readonly IRepository<RFQQuestionResponse> _rfqQuestionResponseRepository;
        private readonly IRepository<RFQEvaluation> _rfqEvaluationRepository;
        private readonly ILogger _logger;
        private readonly ICsdIntegrationService _csdIntegrationService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly int minStep = 1;
        private readonly int maxStep = 4;

        #endregion

        #region Ctor

        public EvaluationWizardService(
            IEvaluationStepCompletionService stepCompletionService,
            IBidEvaluationService bidEvaluationService,
            ISitaTableBuilderService tableBuilderService,
            IRepository<SitaRFQ> sitaRfqRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository,
            ICsdIntegrationService csdIntegrationService,
            IRepository<BidEvaluation> bidEvaluationRepository,
            IRepository<RFQQuestionnaire> rfqQuestionnaireRepository,
            IRepository<RFQEvaluation> rfqEvaluationRepository,
            IRepository<RFQQuestion> rfqQuestionRepository,
            IRepository<RFQQuestionResponse> rfqQuestionResponseRepository,
            IRepository<SitaRFQPreferentialGoals> sitaPreferentialGoalsRepository,
            IRepository<RFQSubmissionPreferentialGoal> rfqSubmissionPreferentialGoalRepository,
            IGenericAttributeService genericAttributeService,
            IRepository<PreferentialGoalType> goalTypeRepo,
            IWorkContext workContext,
            ICustomerService customerService,
            ILogger logger)
        {
            _stepCompletionService = stepCompletionService;
            _bidEvaluationService = bidEvaluationService;
            _tableBuilderService = tableBuilderService;
            _sitaRfqRepository = sitaRfqRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _csdIntegrationService = csdIntegrationService;
            _bidEvaluationRepository = bidEvaluationRepository;
            _rfqQuestionnaireRepository = rfqQuestionnaireRepository;
            _rfqEvaluationRepository = rfqEvaluationRepository;
            _rfqQuestionRepository = rfqQuestionRepository;
            _rfqQuestionResponseRepository = rfqQuestionResponseRepository;
            _sitaPreferentialGoalsRepository = sitaPreferentialGoalsRepository;
            _rfqSubmissionPreferentialGoalRepository = rfqSubmissionPreferentialGoalRepository;
            _genericAttributeService = genericAttributeService;
            _goalTypeRepo = goalTypeRepo;
            _logger = logger;
            _workContext = workContext;
            _customerService = customerService;
        }

        #endregion

        #region Methods

        // TODO: This should be removed to avoid duplication
        private static Dictionary<string, string> GetDefaultGoalTypes()
        {
            return new Dictionary<string, string>
            {
                { "local-products-rsa", "Local products-RSA" },
                { "local-products-list-regions", "Local products-list of regions-(other option)" },
                { "enterprise-specific-provinces", "Enterprise in specific provinces" },
                { "enterprise-specific-regions", "Enterprise in specific regions (list of regions)-other option" },
                { "hdi-smme-youth", "HDI (Historically disadvantaged individuals), SMME and Youth" },
                { "new-jobs-labor-absorption", "New jobs/intensification of labor absorption" },
                { "eme-qse-black-owned", "EME (Exempted Micro Enterprise) or QSE (Qualifying Small Enterprise) which is at least 51% owned by black people" },
                { "eme-qse-black-youth", "EME or QSE which is at least 51% owned by black youth" },
                { "eme-qse-black-women", "EME or QSE which is at least 51% owned by black women" },
                { "eme-qse-black-disability", "EME or QSE which is at least 51% owned by black people with disability" },
                { "eme-qse-black-other", "EME or QSE which is at least 51% owned by black people (other categories)" },
                { "other-goal", "Other Goal" }
            };
        }
        private async Task<Dictionary<string, string>> GetGoalDisplayNamesAsync()
        {
            var goalTypes = new Dictionary<string, string>();

            try
            {
                // Try to get system-defined goal types from database
                var systemGoalTypes = _goalTypeRepo.Table
                    .Where(x => x.IsActive && x.IsSystemDefined)
                    .OrderBy(x => x.DisplayOrder)
                    .Select(x => new { x.GoalKey, x.DisplayName })
                    .ToList();

                // Add system-defined goals to the dictionary
                foreach (var goalType in systemGoalTypes)
                {
                    goalTypes[goalType.GoalKey] = goalType.DisplayName;
                }

                Console.WriteLine($"Loaded {goalTypes.Count} system goals from database");

                // If no goals were loaded from database, use fallback
                if (goalTypes.Count == 0)
                {
                    Console.WriteLine("No goals found in database, using fallback goals");
                    goalTypes = GetDefaultGoalTypes();
                }
            }
            catch (Exception ex)
            {
                // Log the exception and fall back to hardcoded goal types
                Console.WriteLine($"Database error in GetGoalDisplayNamesAsync: {ex.Message}");
                Console.WriteLine($"Exception type: {ex.GetType().Name}");
                goalTypes = GetDefaultGoalTypes();
                Console.WriteLine($"Using fallback goals: {goalTypes.Count} items");
            }

            // Get custom goal types from database if customer is registered
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (customer != null && !await _customerService.IsGuestAsync(customer))
                {
                    // Get custom goal types for this customer from database
                    var customGoalTypes = _goalTypeRepo.Table
                        .Where(x => x.IsActive && !x.IsSystemDefined && x.CreatedByCustomerId == customer.Id)
                        .OrderBy(x => x.DisplayOrder)
                        .Select(x => new { x.GoalKey, x.DisplayName })
                        .ToList();

                    foreach (var goalType in customGoalTypes)
                    {
                        goalTypes[goalType.GoalKey] = goalType.DisplayName;
                    }

                    Console.WriteLine($"Loaded {customGoalTypes.Count} custom goals from database for customer {customer.Id}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading custom goals or customer context: {ex.Message}");
            }

            return goalTypes;
        }

        /// <summary>
        /// Prepares the main evaluation wizard model
        /// </summary>
        public virtual async Task<EvaluationWizardModel> PrepareEvaluationWizardModelAsync(int rfqId, int step = 1)
        {
            try
            {
                if (rfqId <= 0)
                    throw new ArgumentException("Invalid RFQ ID", nameof(rfqId));

                // Get RFQ details
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);

                // Validate step range
                if (step < minStep || step > maxStep)
                    step = await _stepCompletionService.GetCurrentStepAsync(rfqId);
                Console.WriteLine($"RFQ {rfqId}, Step {step}");
                if (rfq == null)
                    throw new ArgumentException($"RFQ with ID {rfqId} not found");

                // Get step completion statuses
                var completionStatus = await _stepCompletionService.GetAllStepCompletionStatusAsync(rfqId);

                // Get all bids for this RFQ
                var allBids = await PrepareAllBidsForRFQAsync(rfqId);
                var stepBids = await PrepareStepSpecificBidsAsync(rfqId, step);
                Console.WriteLine($"stepBids {stepBids.Count}, allBids {allBids.Count}");
                var model = new EvaluationWizardModel
                {
                    RFQId = rfqId,
                    OrderId = rfq.OrderId,
                    CurrentStep = step,
                    RFQTitle = rfq.Title,
                    RFQReference = rfq.RfqNumber,
                    ClosingDate = rfq.ClosingDateUtc ?? DateTime.MinValue,
                    Department = rfq.Department,
                    ProjectedBudget = 0m, // No budget field available

                    // Step completion status
                    IsAdministrativeStepComplete = completionStatus.administrative,
                    IsTechnicalStepComplete = completionStatus.technical,
                    IsSpecialConditionsStepComplete = completionStatus.specialConditions,
                    IsPricingCalculationStepComplete = completionStatus.pricing,

                    // Bid data
                    AllBids = allBids,
                    StepBids = stepBids,

                    // Summary counts
                    TotalBids = allBids.Count,
                    QualifiedBids = allBids.Count(b => b.IsQualified),
                    DisqualifiedBids = allBids.Count(b => !b.IsQualified),

                    // Navigation
                    CanGoNext = await CanGoToNextStepAsync(rfqId, step),
                    ShowWizardButton = false // Set to true only for existing interface
                };

                // Set step-specific properties
                await SetStepSpecificPropertiesAsync(model, step);

                return model;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error preparing evaluation wizard model for RFQ {rfqId}, Step {step}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Prepares the administrative step model
        /// </summary>
        public virtual async Task<AdministrativeStepModel> PrepareAdministrativeStepModelAsync(int rfqId)
        {
            try
            {
                var rfqEvaluation = await _rfqEvaluationRepository.Table
                    .Where(re => re.RFQId == rfqId)
                    .FirstOrDefaultAsync();

                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var bids = new List<BidEvaluationItemModel>();

                // Load all bids for administrative evaluation
                foreach (var bidSubmission in bidSubmissions)
                {
                    var bidModel = await PrepareBidEvaluationItemModelAsync(bidSubmission, 1);
                    bids.Add(bidModel);
                }

                var qualifiedCount = bids.Count(b => b.IsQualified);
                var disqualifiedCount = bids.Count(b => !b.IsQualified && !string.IsNullOrEmpty(b.EvaluationStatus));
                var allEvaluated = bids.All(b => !string.IsNullOrEmpty(b.EvaluationStatus));

                // Build the data table for bid display
                var bidsTable = _tableBuilderService.BuildAdministrativeStepTable(bids, rfqId);

                return new AdministrativeStepModel
                {
                    RFQId = rfqId,
                    Bids = bids,
                    BidsTable = bidsTable,
                    QualifiedCount = qualifiedCount,
                    DisqualifiedCount = disqualifiedCount,
                    AllBidsEvaluated = allEvaluated,
                    IsStepComplete = await _stepCompletionService.IsAdministrativeStepCompleteAsync(rfqId),
                    Instructions = "Evaluate each bid for administrative responsiveness. Check that all required documents are submitted and meet basic requirements.",
                    AdministrativeEvaluationStartDate = rfqEvaluation?.AdminEvaluationStarted
                };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error preparing administrative step model for RFQ {rfqId}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Prepares the technical step model
        /// </summary>
        public virtual async Task<TechnicalStepModel> PrepareTechnicalStepModelAsync(int rfqId)
        {
            try
            {
                // Get RFQ evaluation to check technical start date
                var rfqEvaluation = await _rfqEvaluationRepository.Table
                    .FirstOrDefaultAsync(re => re.RFQId == rfqId);

                // Get all submissions for this RFQ
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                    
                var bids = new List<BidEvaluationItemModel>();

                // Load bid models for qualified bids
                foreach (var submission in bidSubmissions)
                {
                    var bidModel = await PrepareBidEvaluationItemModelAsync(submission, 2);
                    if (bidModel.IsQualified) // Only include qualified bids
                    {
                        bids.Add(bidModel);
                    }
                }

                var verifiedCount = bids.Count(b => b.SBDEvaluationStatus == "Verified");
                var rejectedCount = bids.Count(b => b.SBDEvaluationStatus == "Rejected");
                var pendingCount = bids.Count(b => b.SBDEvaluationStatus == "Pending");

                // Always build table (same as administrative step)
                var bidsTable = _tableBuilderService.BuildTechnicalStepTable(bids, rfqId);

                return new TechnicalStepModel
                {
                    RFQId = rfqId,
                    Bids = bids,
                    BidsTable = bidsTable,
                    VerifiedCount = verifiedCount,
                    RejectedCount = rejectedCount,
                    PendingCount = pendingCount,
                    AllSBDFormsEvaluated = pendingCount == 0,
                    IsStepComplete = await _stepCompletionService.IsTechnicalStepCompleteAsync(rfqId),
                    Instructions = "Review technical requirements and SBD forms for each qualified bid.",
                    TechnicalEvaluationStartDate = rfqEvaluation?.TechnicalEvaluationStarted,
                    ShowSBDColumns = true
                };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error preparing technical step model for RFQ {rfqId}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Prepares the special conditions step model
        /// </summary>
        public virtual async Task<SpecialConditionsStepModel> PrepareSpecialConditionsStepModelAsync(int rfqId)
        {
            try
            {
                // Only include bids that passed technical evaluation
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var bids = new List<BidEvaluationItemModel>();

                foreach (var bidSubmission in bidSubmissions)
                {
                    var bidModel = await PrepareBidEvaluationItemModelAsync(bidSubmission, 3);
                    // Only include administratively qualified bids
                    if (bidModel.IsSbdDeclarationsCorrect == true)
                    {
                        bids.Add(bidModel);
                    }
                }

                var acceptedCount = bids.Count(b => b.SpecialConditionsStatus == "Accepted");
                var rejectedCount = bids.Count(b => b.SpecialConditionsStatus == "Rejected");
                var pendingCount = bids.Count(b => b.SpecialConditionsStatus == "Pending");

                // Build the data table for the step
                var bidsTable = _tableBuilderService.BuildSpecialConditionsStepTable(bids, rfqId);

                return new SpecialConditionsStepModel
                {
                    RFQId = rfqId,
                    Bids = bids,
                    AcceptedCount = acceptedCount,
                    RejectedCount = rejectedCount,
                    PendingCount = pendingCount,
                    AllSpecialConditionsEvaluated = pendingCount == 0,
                    IsStepComplete = await _stepCompletionService.IsSpecialConditionsStepCompleteAsync(rfqId),
                    Instructions = "Review special conditions responses from suppliers. Evaluate whether alternative solutions are acceptable.",
                    BidsTable = bidsTable
                };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error preparing special conditions step model for RFQ {rfqId}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Prepares the pricing calculation step model
        /// </summary>
        public virtual async Task<PricingCalculationStepModel> PreparePricingCalculationStepModelAsync(int rfqId)
        {
            try
            {
                // Only include bids that passed all previous evaluations
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();
                var bids = new List<BidEvaluationItemModel>();

                foreach (var bidSubmission in bidSubmissions)
                {
                    var bidModel = await PrepareBidEvaluationItemModelAsync(bidSubmission, 4);
                    // Only include bids that passed all previous evaluations
                    if (bidModel.SpecialConditionsAccepted == true)
                    {
                        bids.Add(bidModel);
                    }
                }

                var bidAmounts = bids.Select(b => b.BidAmount).ToList();
                var lowestAmount = bidAmounts.Any() ? bidAmounts.Min() : 0;
                var highestAmount = bidAmounts.Any() ? bidAmounts.Max() : 0;
                var averageAmount = bidAmounts.Any() ? bidAmounts.Average() : 0;

                var isPricingComplete = bids.All(b => b.PricingScore > 0 && b.Rank > 0);
                var isPreferentialGoalsEvaluated = bids.All(b => b.PreferentialGoalsEvaluationDate != null);
                var bidsTable = _tableBuilderService.BuildPricingCalculationStepTable(bids, rfqId);

                return new PricingCalculationStepModel
                {
                    RFQId = rfqId,
                    Bids = bids,
                    LowestBidAmount = lowestAmount,
                    HighestBidAmount = highestAmount,
                    AverageBidAmount = averageAmount,
                    PricingCalculationCompleted = isPricingComplete,
                    IsPreferentialGoalsEvaluated = isPreferentialGoalsEvaluated,
                    IsStepComplete = await _stepCompletionService.IsPricingCalculationStepCompleteAsync(rfqId),
                    Instructions = "Calculate pricing scores for all qualifying bids using the specified formula. Review final rankings.",
                    BidsTable = bidsTable
                };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error preparing pricing calculation step model for RFQ {rfqId}: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Validates if a user can access a specific step
        /// </summary>
        public virtual async Task<bool> ValidateStepAccessAsync(int rfqId, int step)
        {
            return await _stepCompletionService.CanAccessStepAsync(rfqId, step);
        }

        /// <summary>
        /// Gets the next available step for navigation
        /// </summary>
        public virtual async Task<int?> GetNextStepAsync(int rfqId, int currentStep)
        {
            if (currentStep >= 4)
                return null;

            var nextStep = currentStep + 1;
            return nextStep;
            //todo: review this later
            // var canAccess = await _stepCompletionService.CanAccessStepAsync(rfqId, nextStep);

            // return canAccess ? nextStep : null;
        }

        /// <summary>
        /// Gets the previous available step for navigation
        /// </summary>
        public virtual int? GetPreviousStep(int currentStep)
        {
            return currentStep > 1 ? currentStep - 1 : null;
        }

        public virtual async Task<CsdValidationModel> ValidateCsdRequirementsAsync(RFQSubmission submission)
        {
            CsdValidationModel model = new CsdValidationModel
            {
                SubmissionId = submission.Id,
                IsValid = true,
                CheckResults = new List<string>()
            };

            if (submission == null)
            {
                model.IsValid = false;
                model.CheckResults.Add("Submission is required.");
            }

            var supplierMaaaNumberAtt = (await _genericAttributeService.GetAttributesForEntityAsync(submission.SupplierId, "Supplier"))
            .FirstOrDefault(x => x.Key == "MaaaNumber");

            var maaaNumber = supplierMaaaNumberAtt.Value;
            _logger.Information($"Validating CSD requirements for submission {submission.Id}, Supplier MAAA: {maaaNumber}");

            try
            {
                var csdEvaluation = await _csdIntegrationService.GetSupplierEvaluationDetailsAsync(maaaNumber);
                if (csdEvaluation != null)
                {
                    model.ValidationResult = csdEvaluation;
                    // 1. CSD Registration and Active Status
                    if (!csdEvaluation.IsRegistered || !csdEvaluation.IsActive)
                    {
                        model.CheckResults.Add("❌ Not registered or inactive in CSD");
                        model.IsValid = false;
                    }
                    else
                    {
                        model.CheckResults.Add("✅ CSD registration verified and active");
                    }

                    // 2. Tax Compliance
                    if (!csdEvaluation.IsTaxCompliant)
                    {
                        model.CheckResults.Add($"❌ Tax clearance invalid: {csdEvaluation.TaxComplianceStatus}");
                        model.IsValid = false;
                    }
                    else
                    {
                        var expiryInfo = csdEvaluation.TaxClearanceExpiryDate?.ToString("yyyy-MM-dd") ?? "No expiry date";
                        model.CheckResults.Add($"✅ Tax compliant: {csdEvaluation.TaxComplianceStatus} (Expires: {expiryInfo})");
                    }

                    // 3. Business Status
                    if (csdEvaluation.BusinessStatus?.ToLowerInvariant() != "in business")
                    {
                        model.CheckResults.Add($"❌ Business status concern: {csdEvaluation.BusinessStatus}");
                        model.IsValid = false;
                    }
                    else
                    {
                        model.CheckResults.Add($"✅ Business status: {csdEvaluation.BusinessStatus}");
                    }

                    // 4. Restricted Status
                    if (csdEvaluation.IsRestricted)
                    {
                        model.CheckResults.Add("❌ Supplier is restricted/blacklisted");
                        model.IsValid = false;
                    }
                    else
                    {
                        model.CheckResults.Add("✅ No restrictions or blacklisting");
                    }

                    // 5. Banking Details
                    if (!csdEvaluation.HasValidBankAccount)
                    {
                        model.CheckResults.Add("⚠️ No valid bank account on file");
                        // Note: This might be a warning rather than a failure depending on requirements
                    }
                    else
                    {
                        model.CheckResults.Add("✅ Valid bank account verified");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Error validating CSD requirements for submission {submission.Id}: {ex.Message}");
                model.IsValid = false;
                model.CheckResults.Add($"Error validating CSD requirements: {ex.Message}");
            }

            return model;
        }

        public async Task<bool> EvaluateClausesForSubmissionAsync(int submissionId)
        {
            if (submissionId == 0) return false;

            var bidEvaluation = await _bidEvaluationRepository.Table
                .FirstOrDefaultAsync(be => be.BidSubmissionId == submissionId);
            try
            {
                // Get RFQ Clauses questionnaire for this submission's RFQ
                var clausesQuestionnaire = await _rfqQuestionnaireRepository.Table
                    .FirstOrDefaultAsync(q => q.QuestionnaireType == "RFQClauses");

                if (clausesQuestionnaire == null) return false;
                // Get all questions for this questionnaire
                var questions = await _rfqQuestionRepository.Table
                    .Where(q => q.RFQQuestionnaireId == clausesQuestionnaire.Id)
                    .ToListAsync();
                if (!questions.Any()) return false;

                // Check if all questions have compliant responses
                bool isCompliant = true;
                foreach (var question in questions)
                {
                    var response = await _rfqQuestionResponseRepository.Table
                        .FirstOrDefaultAsync(r => r.RFQQuestionId == question.Id && r.ContextType == "RFQSubmission" && r.ContextId == submissionId);
                    if (!IsResponseCompliant(question, response))
                    {
                        isCompliant = false;
                        break;
                    }
                }

                // Update the bid evaluation with clauses compliance result
                bidEvaluation.ComplyWithClauses = isCompliant ? "Compliant" : "Non-Compliant";
                bidEvaluation.AdminFailureReasons = isCompliant ? bidEvaluation.AdminFailureReasons : (bidEvaluation.AdminFailureReasons != null ? bidEvaluation.AdminFailureReasons + ", " : "") + "Non-compliance with RFQ clauses";

                // If non-compliant, disqualify the supplier
                if (!isCompliant && bidEvaluation.EvaluationStatus != EvaluationStatus.Disqualified)
                {
                    bidEvaluation.EvaluationStatus = EvaluationStatus.Disqualified;
                }
                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                return isCompliant;
            }
            catch (Exception ex)
            {
                _logger.Error($"Error auto-evaluating clauses for submission {submissionId}: {ex.Message}");
                return false;
            }
        }

        public async Task SaveAdministrativeEvaluationResults(int rfqId, List<object> evaluationResults, int evaluatorId)
        {
            try
            {
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);
                var currentDateTime = DateTime.UtcNow;

                // Create or update RFQEvaluation record
                var rfqEvaluation = await _rfqEvaluationRepository.Table
                    .FirstOrDefaultAsync(re => re.RFQId == rfqId);

                if (rfqEvaluation == null)
                {
                    rfqEvaluation = new RFQEvaluation
                    {
                        RFQId = rfqId,
                        EvaluationPhase = RFQEvaluationPhase.Administrative,
                        EvaluationStatus = RFQEvaluationStatus.InProgress,
                        TotalSubmissions = evaluationResults.Count,
                        AdminQualifiedCount = 0,
                        TechnicalQualifiedCount = 0,
                        ContractQualifiedCount = 0,
                        PricingCompletedCount = 0,
                        EvaluatorId = evaluatorId,
                        AdminEvaluationStarted = currentDateTime,
                        CreatedOnUtc = currentDateTime
                    };
                    await _rfqEvaluationRepository.InsertAsync(rfqEvaluation);
                }
                else
                {
                    rfqEvaluation.EvaluationPhase = RFQEvaluationPhase.Administrative;
                    rfqEvaluation.EvaluationStatus = RFQEvaluationStatus.InProgress;
                    rfqEvaluation.TotalSubmissions = evaluationResults.Count;
                    rfqEvaluation.AdminEvaluationStarted = rfqEvaluation.AdminEvaluationStarted ?? currentDateTime;
                    rfqEvaluation.UpdatedOnUtc = currentDateTime;
                    await _rfqEvaluationRepository.UpdateAsync(rfqEvaluation);
                }

                // Process each evaluation result
                foreach (dynamic result in evaluationResults)
                {
                    int submissionId = result.submissionId;
                    bool adminPassed = result.adminPassed;
                    string csdResultsJson = JsonSerializer.Serialize(result);

                    // Find or create BidEvaluation record
                    var bidEvaluation = await _bidEvaluationRepository.Table
                        .FirstOrDefaultAsync(be => be.BidSubmissionId == submissionId);

                    if (bidEvaluation == null)
                    {
                        bidEvaluation = new BidEvaluation
                        {
                            BidSubmissionId = submissionId,
                            EvaluatorId = evaluatorId,
                            EvaluationStatus = adminPassed ? EvaluationStatus.Qualified : EvaluationStatus.Disqualified,
                            CreatedOnUtc = currentDateTime,
                            // Administrative evaluation fields
                            CsdEvaluationResults = csdResultsJson,
                            IsCsdRegistered = result.csdRegistered,
                            IsTaxCompliant = result.taxCompliant,
                            CSDStatus = result.csdRegistered ? "Passed" : "Failed",
                            TaxComplianceStatus = result.taxStatus,
                            HasValidBeeCertificate = false, // Will be populated from CSD data later
                            IsRestricted = result.isRestricted,
                            HasValidBankAccount = result.hasValidBankAccount,
                            AdministrativeEvaluationDate = currentDateTime,
                            AdminFailureReasons = adminPassed ? null : result.reason?.ToString()
                        };
                        await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                        //await EvaluateClausesForSubmissionAsync(submissionId);
                    }
                    else
                    {
                        // Update existing evaluation
                        bidEvaluation.EvaluationStatus = adminPassed ? EvaluationStatus.Qualified : EvaluationStatus.Disqualified;
                        bidEvaluation.UpdatedOnUtc = currentDateTime;
                        bidEvaluation.CsdEvaluationResults = csdResultsJson;
                        bidEvaluation.IsCsdRegistered = result.csdRegistered;
                        bidEvaluation.CSDStatus = result.csdRegistered ? "Passed" : "Failed";
                        bidEvaluation.IsTaxCompliant = result.taxCompliant;
                        bidEvaluation.TaxComplianceStatus = result.taxStatus;
                        bidEvaluation.IsRestricted = result.isRestricted;
                        bidEvaluation.HasValidBankAccount = result.hasValidBankAccount;
                        bidEvaluation.AdministrativeEvaluationDate = currentDateTime;
                        bidEvaluation.AdminFailureReasons = adminPassed ? null : result.reason?.ToString();
                        await _bidEvaluationRepository.UpdateAsync(bidEvaluation);
                       // await EvaluateClausesForSubmissionAsync(submissionId);
                    }
                }

                // Update RFQEvaluation with qualified count
                var qualifiedCount = evaluationResults.Count(r => ((dynamic)r).adminPassed == true);
                rfqEvaluation.AdminQualifiedCount = qualifiedCount;
                rfqEvaluation.AdminEvaluationCompleted = currentDateTime;

                // If all evaluations are complete, update phase
                if (qualifiedCount == 0)
                {
                    rfqEvaluation.EvaluationStatus = RFQEvaluationStatus.Completed;
                    rfqEvaluation.EvaluationCompleted = currentDateTime;
                    rfqEvaluation.EvaluationNotes = "No suppliers qualified during administrative evaluation.";
                }

                await _rfqEvaluationRepository.UpdateAsync(rfqEvaluation);
            }
            catch (Exception ex)
            {
                // Log error but don't fail the evaluation process
                _logger.Error($"Error saving evaluation results: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Calculates pricing scores for qualified bids using the standard formula
        /// </summary>
        public virtual async Task<(bool Success, string Message, int CalculatedBidsCount)> CalculatePricingScoresAsync(int rfqId)
        {
            try
            {
                // Get all qualified bid submissions for this RFQ
                var bidSubmissions = await _rfqSubmissionRepository.Table
                    .Where(rs => rs.RFQId == rfqId)
                    .ToListAsync();

                if (!bidSubmissions.Any())
                    return (false, "No bid submissions found for this RFQ", 0);

                // Get qualified bid evaluations
                var qualifiedEvaluations = new List<Domain.BidEvaluation>();

                foreach (var submission in bidSubmissions)
                {
                    var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(submission.Id);
                    var latestEvaluation = evaluations?.OrderByDescending(e => e.CreatedOnUtc).FirstOrDefault();

                    // Check if bid is qualified for pricing calculation
                    if (latestEvaluation != null && IsQualifiedForPricingCalculation(latestEvaluation))
                    {
                        qualifiedEvaluations.Add(latestEvaluation);
                    }
                }

                if (!qualifiedEvaluations.Any())
                    return (false, "No qualified bids found for pricing calculation", 0);

                // Get bid amounts from submissions
                var qualifiedBidsWithAmounts = qualifiedEvaluations
                    .Select(eval => new
                    {
                        Evaluation = eval,
                        Submission = bidSubmissions.First(s => s.Id == eval.BidSubmissionId),
                        BidAmount = bidSubmissions.First(s => s.Id == eval.BidSubmissionId).TotalAmount
                    })
                    .ToList();

                // Find the lowest bid amount (Pmin)
                var lowestBidAmount = qualifiedBidsWithAmounts.Min(b => b.BidAmount);

                // Calculate pricing scores using the formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
                var bidCalculations = new List<(Domain.BidEvaluation Evaluation, decimal BidAmount, int PricingScore)>();

                foreach (var bidInfo in qualifiedBidsWithAmounts)
                {
                    // Formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
                    // Where: Ps = Points scored, Pt = Price of tender under consideration, Pmin = Price of lowest acceptable tender
                    decimal priceDifference = bidInfo.BidAmount - lowestBidAmount;
                    decimal priceRatio = lowestBidAmount > 0 ? priceDifference / lowestBidAmount : 0;
                    decimal pricingScore = 80 * (1 - priceRatio);

                    // Ensure score is not negative and round to integer
                    int finalPricingScore = Math.Max(0, (int)Math.Round(pricingScore));

                    bidCalculations.Add((bidInfo.Evaluation, bidInfo.BidAmount, finalPricingScore));
                }

                // Sort by pricing score descending to assign ranks
                var rankedBids = bidCalculations
                    .OrderByDescending(b => b.PricingScore)
                    .ThenBy(b => b.BidAmount) // Tie-breaker: lower price gets better rank
                    .ToList();

                // Update bid evaluations with pricing scores and ranks
                for (int i = 0; i < rankedBids.Count; i++)
                {
                    var bidCalc = rankedBids[i];
                    var evaluation = bidCalc.Evaluation;

                    evaluation.PricingScore = bidCalc.PricingScore;
                    evaluation.Rank = i + 1; // Rank starts from 1
                    evaluation.PricingEvaluationDate = DateTime.UtcNow;
                    evaluation.UpdatedOnUtc = DateTime.UtcNow;

                    await _bidEvaluationRepository.UpdateAsync(evaluation);
                }

                await _logger.InformationAsync(
                    $"Pricing calculation completed for RFQ {rfqId}: {rankedBids.Count} bids processed, lowest bid: {lowestBidAmount:C2}");

                return (true,
                    $"Pricing calculation completed for {rankedBids.Count} bids. Lowest bid: R{lowestBidAmount}",
                    rankedBids.Count);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error calculating pricing scores for RFQ {rfqId}: {ex.Message}", ex);
                return (false, $"Pricing calculation failed: {ex.Message}", 0);
            }
        }

        public virtual async Task<(bool Success, string Message, List<PreferentialGoalModel> Goals)> GetPreferentialGoalsDataAsync(int bidId, int rfqId)
        {
            // Get the bid submission
            var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);
            if (submission == null)
                return (false, "Bid submission not found.", new List<PreferentialGoalModel>());

            // Get preferential goals for this RFQ from SITA.Core
            var rfqGoals = await _sitaPreferentialGoalsRepository.Table
                .Where(pg => pg.RfqId == submission.RFQId)
                .ToListAsync();

            if (!rfqGoals.Any())
                return (false, "No preferential goals defined for this RFQ.", new List<PreferentialGoalModel>());

            // Get submission's preferential goal responses
            var submissionGoals = await _rfqSubmissionPreferentialGoalRepository.Table
                .Where(spg => spg.RFQSubmissionId == submission.Id)
                .ToListAsync();

            if (!submissionGoals.Any())
                return (false, "No preferential goals responses found for this submission.", new List<PreferentialGoalModel>());

            var goalDict = await GetGoalDisplayNamesAsync();


            // Build the response data
            var goalsData = rfqGoals.Select(goal =>
            {
                var submissionGoal = submissionGoals.FirstOrDefault(sg => sg.PreferentialGoalId == goal.Id);
                return new PreferentialGoalModel
                {
                    PreferentialGoalId = goal.Id,
                    Name = goalDict[goal.PreferentialGoal], 
                    Percentage = goal.Percentage,
                    MaxPoints = goal.Points,
                    ClaimedPoints = submissionGoal?.ClaimedPoints ?? 0,
                    AwardedPoints = submissionGoal?.AwardedPoints ?? 0,
                    DownloadId = submissionGoal?.DownloadId ?? 0,
                    SubmittedOn = submissionGoal?.SubmittedOnUtc ?? null,
                    EvaluatedOn = submissionGoal?.EvaluatedOnUtc ?? null,
                };
            }).ToList();

            return (true, "Preferential goals retrieved successfully.", goalsData);
        }

        public virtual async Task<(bool Success, string Message)> SavePreferentialGoalsEvaluationAsync(int bidId, List<PreferentialGoalModel> evaluatedGoals, int evaluatorId)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);
                if (submission == null)
                    return (false, "Bid submission not found.");

                var currentDateTime = DateTime.UtcNow;
                int totalAwardedPoints = 0;

                foreach (var goal in evaluatedGoals)
                {
                    var submissionGoal = await _rfqSubmissionPreferentialGoalRepository.Table
                        .FirstOrDefaultAsync(spg => spg.RFQSubmissionId == bidId && spg.PreferentialGoalId == goal.PreferentialGoalId);

                    if (submissionGoal != null)
                    {
                        submissionGoal.AwardedPoints = goal.AwardedPoints;
                        submissionGoal.EvaluatedOnUtc = currentDateTime;

                        await _rfqSubmissionPreferentialGoalRepository.UpdateAsync(submissionGoal);

                        totalAwardedPoints += goal.AwardedPoints ?? 0;
                    }
                }

                // Update the bid evaluation with total preferential goals score
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidId);

                if (bidEvaluation != null)
                {
                    bidEvaluation.PreferentialGoalsScore = totalAwardedPoints;
                    bidEvaluation.PreferentialGoalsEvaluationDate = currentDateTime;
                    bidEvaluation.UpdatedOnUtc = currentDateTime;

                    await _bidEvaluationRepository.UpdateAsync(bidEvaluation);
                }

                return (true, "Preferential goals evaluation saved successfully.");
            }
            catch (Exception ex)
            {
                _logger.Error($"Error saving preferential goals evaluation for bid {bidId}: {ex.Message}", ex);
                return (false, $"Error saving evaluation: {ex.Message}");
            }
        }

        public virtual async Task<(bool Success, string Message)> MarkEvaluationAsCompleteAsync(int rfqId, int evaluatorId)
        {
            try
            {
                var rfqEvaluation = await _rfqEvaluationRepository.Table
                    .FirstOrDefaultAsync(re => re.RFQId == rfqId);

                if (rfqEvaluation == null)
                    return (false, "RFQ evaluation record not found.");

                rfqEvaluation.EvaluationStatus = RFQEvaluationStatus.Completed;
                rfqEvaluation.EvaluationCompleted = DateTime.UtcNow;

                await _rfqEvaluationRepository.UpdateAsync(rfqEvaluation);

                var rfq = _sitaRfqRepository.Table.FirstOrDefault(r => r.Id == rfqId);
                rfq.Status = RfqStatus.Evaluated;
                rfq.EvaluationCompletedOnUtc = DateTime.UtcNow;
                rfq.EvaluatedBy = evaluatorId;

                await _sitaRfqRepository.UpdateAsync(rfq);

                // todo: Mark all bid evaluations as finalized (compute final scores/ranks if needed)

                return (true, "RFQ evaluation marked as complete.");
            }
            catch (Exception ex)
            {
                _logger.Error($"Error marking RFQ {rfqId} evaluation as complete: {ex.Message}", ex);
                return (false, $"Error marking evaluation as complete: {ex.Message}");
            }
        }

        #endregion

        #region Utilities



        /// <summary>
        /// Check if a response is compliant based on question type and expected answer
        /// </summary>
        private bool IsResponseCompliant(RFQQuestion question, RFQQuestionResponse response)
        {
            if (response == null) return false;

            // For boolean questions, compliance means answering "Yes" (true)
            if (question.QuestionType?.ToLower() == "yesno")
            {
                return response.ResponseValue?.ToLower() == "yes" || response.ResponseValue?.ToLower() == "true";
            }

            // For text questions, check if response is not empty (basic compliance)
            if (question.QuestionType?.ToLower() == "text" || question.QuestionType?.ToLower() == "textarea")
            {
                return !string.IsNullOrWhiteSpace(response.ResponseValue) || !string.IsNullOrWhiteSpace(response.ResponseText);
            }

            // For multiple choice, check if an option is selected
            if (question.QuestionType?.ToLower() == "multichoice")
            {
                return !string.IsNullOrWhiteSpace(response.ResponseValue);
            }

            // For numeric questions, check if numeric value exists
            if (question.QuestionType?.ToLower() == "numeric")
            {
                return response.NumericValue.HasValue;
            }

            // For date questions, check if date value exists
            if (question.QuestionType?.ToLower() == "date")
            {
                return response.DateValue.HasValue;
            }

            // Default to compliant if we can't determine
            return true;
        }

        /// <summary>
        /// Prepares all bids for the RFQ
        /// </summary>
        protected virtual async Task<List<BidEvaluationItemModel>> PrepareAllBidsForRFQAsync(int rfqId)
        {
            var bidSubmissions = await _rfqSubmissionRepository.Table
                .Where(rs => rs.RFQId == rfqId)
                .ToListAsync();
            var bids = new List<BidEvaluationItemModel>();

            foreach (var bidSubmission in bidSubmissions)
            {
                var bidModel = await PrepareBidEvaluationItemModelAsync(bidSubmission, 0);
                bids.Add(bidModel);
            }

            return bids;
        }

        /// <summary>
        /// Prepares step-specific bids
        /// </summary>
        protected virtual async Task<List<BidEvaluationItemModel>> PrepareStepSpecificBidsAsync(int rfqId, int step)
        {
            return step switch
            {
                1 => (await PrepareAdministrativeStepModelAsync(rfqId)).Bids,
                2 => (await PrepareTechnicalStepModelAsync(rfqId)).Bids,
                3 => (await PrepareSpecialConditionsStepModelAsync(rfqId)).Bids,
                4 => (await PreparePricingCalculationStepModelAsync(rfqId)).Bids,
                _ => await PrepareAllBidsForRFQAsync(rfqId)
            };
        }

        /// <summary>
        /// Prepares a bid evaluation item model
        /// </summary>
        protected virtual async Task<BidEvaluationItemModel> PrepareBidEvaluationItemModelAsync(RFQSubmission bidSubmission, int step)
        {
            // Get latest evaluation for this bid
            var evaluations = await _bidEvaluationService.GetBidEvaluationsByBidSubmissionIdAsync(bidSubmission.Id);
            Domain.BidEvaluation latestEvaluation = null;

            // Explicitly check for non-empty collection to avoid runtime binding issues
            if (evaluations != null && evaluations.Count > 0)
            {
                // Manually find the latest evaluation to avoid lambda expression with dynamic type
                foreach (var evaluation in evaluations)
                {
                    if (latestEvaluation == null || evaluation.CreatedOnUtc > latestEvaluation.CreatedOnUtc)
                    {
                        latestEvaluation = evaluation;
                    }
                }
            }

            var model = new BidEvaluationItemModel
            {
                BidId = bidSubmission.Id,
                SupplierName = $"Supplier {bidSubmission.SupplierId}", // TODO: Load actual supplier name from customer table
                BidReference = bidSubmission.BidReference ?? $"BID-{bidSubmission.Id}",
                BidAmount = bidSubmission.TotalAmount,
                SubmissionDate = bidSubmission.SubmittedOnUtc ?? bidSubmission.CreatedOnUtc,

                // Evaluation status
                IsQualified = DetermineIsQualified(latestEvaluation, step),
                EvaluationStatus = DetermineEvaluationStatus(latestEvaluation, step),

                // Technical evaluation
                SBDEvaluationCompleted = latestEvaluation?.IsSbdDeclarationsCorrect ?? false,
                SBDEvaluationStatus = DetermineSBDStatus(latestEvaluation),
                IsSbdDeclarationsCorrect = latestEvaluation?.IsSbdDeclarationsCorrect,

                // Special conditions
                AcceptAllSpecialConditions = latestEvaluation?.SpecialConditionsAccepted ?? false,
                NonAcceptedConditions = latestEvaluation?.ContractFailureReasons,
                AlternativeSolution = latestEvaluation?.Comments,
                SpecialConditionsAccepted = latestEvaluation?.SpecialConditionsAccepted,
                SpecialConditionsStatus = DetermineSpecialConditionsStatus(latestEvaluation),

                // Pricing and scoring
                PricingScore = latestEvaluation?.PricingScore ?? 0,
                PreferentialGoalsEvaluationDate = latestEvaluation?.PreferentialGoalsEvaluationDate,
                PreferentialGoalsScore = latestEvaluation?.PreferentialGoalsScore ?? 0,
                FinalScore = latestEvaluation?.FinalScore ?? 0,
                TotalScore = (latestEvaluation?.PricingScore ?? 0) + (latestEvaluation?.PreferentialGoalsScore ?? 0), // Calculate from available scores
                TechnicalScore = latestEvaluation?.PreferentialGoalsScore ?? 0, // Use preferential goals as technical score
                Rank = latestEvaluation?.Rank ?? 0,

                // Other properties
                CSDPassed = latestEvaluation?.IsCsdRegistered ?? false,
                ClausesPassed = latestEvaluation?.ComplyWithClauses == "Compliant",
                ComplyWithClauses = latestEvaluation?.ComplyWithClauses,
                ProgressPercentage = CalculateProgressPercentage(latestEvaluation, step),
                CanStartEvaluation = DetermineCanStartEvaluation(latestEvaluation, step),
                ShowViewReasons = !string.IsNullOrEmpty(latestEvaluation?.AdminFailureReasons) ||
                                  !string.IsNullOrEmpty(latestEvaluation?.TechnicalFailureReasons) ||
                                  !string.IsNullOrEmpty(latestEvaluation?.ContractFailureReasons)
            };

            return model;
        }

        /// <summary>
        /// Sets step-specific properties on the wizard model
        /// </summary>
        protected virtual async Task SetStepSpecificPropertiesAsync(EvaluationWizardModel model, int step)
        {
            var stepInfo = model.Steps.FirstOrDefault(s => s.StepNumber == step);
            if (stepInfo != null)
            {
                model.StepTitle = stepInfo.Title;
                model.StepDescription = stepInfo.Description;
                model.StepIcon = stepInfo.Icon;
            }

            // Set the step-specific model
            switch (step)
            {
                case 1:
                    model.CurrentStepModel = await PrepareAdministrativeStepModelAsync(model.RFQId);
                    break;
                case 2:
                    model.CurrentStepModel = await PrepareTechnicalStepModelAsync(model.RFQId);
                    break;
                case 3:
                    model.CurrentStepModel = await PrepareSpecialConditionsStepModelAsync(model.RFQId);
                    break;
                case 4:
                    model.CurrentStepModel = await PreparePricingCalculationStepModelAsync(model.RFQId);
                    break;
                default:
                    model.CurrentStepModel = null;
                    break;
            }
        }

        /// <summary>
        /// Determines if user can go to next step
        /// </summary>
        protected virtual async Task<bool> CanGoToNextStepAsync(int rfqId, int currentStep)
        {
            if (currentStep >= 4)
                return false;

            return await _stepCompletionService.CanAccessStepAsync(rfqId, currentStep + 1);
        }

        /// <summary>
        /// Determines evaluation status text based on step context and evaluation data
        /// </summary>
        protected virtual string DetermineEvaluationStatus(Domain.BidEvaluation evaluation, int step = 0)
        {
            if (evaluation == null)
                return "Pending";

            // Check for any failure reasons that would disqualify the bid
            var hasAdminFailures = !string.IsNullOrEmpty(evaluation.AdminFailureReasons);
            var hasTechnicalFailures = !string.IsNullOrEmpty(evaluation.TechnicalFailureReasons);
            var hasContractFailures = !string.IsNullOrEmpty(evaluation.ContractFailureReasons);

            // If step is 0 (overview), use the overall EvaluationStatus enum with reason
            if (step == 0)
            {
                if (hasAdminFailures)
                    return $"Disqualified - Administrative: {evaluation.AdminFailureReasons}";
                if (hasTechnicalFailures)
                    return $"Disqualified - Technical: {evaluation.TechnicalFailureReasons}";
                if (hasContractFailures)
                    return $"Disqualified - Contract: {evaluation.ContractFailureReasons}";

                return evaluation.EvaluationStatus.ToString();
            }

            // Check step-by-step qualification with detailed reasons
            switch (step)
            {
                case 1: // Administrative
                    if (hasAdminFailures)
                        return "Disqualified";
                    if (IsAdministrativeStepComplete(evaluation))
                        return "Qualified";
                    return GetAdministrativePendingStatus(evaluation);

                case 2: // Technical
                    if (hasAdminFailures)
                        return $"Disqualified - Failed Administrative: {evaluation.AdminFailureReasons}";
                    if (!IsAdministrativeStepComplete(evaluation))
                        return "Pending - Administrative evaluation required";
                    if (hasTechnicalFailures)
                        return $"Disqualified - {evaluation.TechnicalFailureReasons}";
                    if (IsTechnicalStepComplete(evaluation))
                        return "Qualified";
                    return "Pending - SBD verification required";

                case 3: // Special Conditions
                    if (hasAdminFailures)
                        return $"Disqualified - Failed Administrative: {evaluation.AdminFailureReasons}";
                    if (hasTechnicalFailures)
                        return $"Disqualified - Failed Technical: {evaluation.TechnicalFailureReasons}";
                    if (!IsAdministrativeStepComplete(evaluation) || !IsTechnicalStepComplete(evaluation))
                        return "Pending - Previous steps required";
                    if (hasContractFailures)
                        return $"Disqualified - {evaluation.ContractFailureReasons}";
                    if (IsSpecialConditionsStepComplete(evaluation))
                        return "Qualified";
                    return "Pending - Special conditions review required";

                case 4: // Pricing
                    if (hasAdminFailures || hasTechnicalFailures || hasContractFailures)
                        return GetEarlierStepDisqualificationReason(evaluation);
                    if (!IsAdministrativeStepComplete(evaluation) || !IsTechnicalStepComplete(evaluation) || !IsSpecialConditionsStepComplete(evaluation))
                        return "Pending - Previous steps required";
                    if (evaluation.PricingScore > 0)
                        return $"Qualified - Score: {evaluation.PricingScore}, Rank: {evaluation.Rank}";
                    return "Pending - Pricing evaluation required";

                default:
                    return evaluation.EvaluationStatus.ToString();
            }
        }

        /// <summary>
        /// Gets detailed pending status for administrative step
        /// </summary>
        private string GetAdministrativePendingStatus(Domain.BidEvaluation evaluation)
        {
            var missing = new List<string>();

            if (evaluation.IsCsdRegistered != true) missing.Add("CSD registration");
            if (evaluation.IsTaxCompliant != true) missing.Add("Tax compliance");
            // todo: removing for now, to check in which step we need to check this
            // if (evaluation.HasValidBeeCertificate != true) missing.Add("BEE certificate");
            // if (evaluation.HasValidBankAccount != true) missing.Add("Banking details");
            if (evaluation.IsRestricted != false) missing.Add("Restriction check");
          //  if (string.IsNullOrEmpty(evaluation.ComplyWithClauses)) missing.Add("Clauses compliance");

            return missing.Any()
                ? $"Pending - Required: {string.Join(", ", missing)}"
                : "Pending - Administrative review";
        }

        /// <summary>
        /// Gets disqualification reason from earlier steps for final step
        /// </summary>
        private string GetEarlierStepDisqualificationReason(Domain.BidEvaluation evaluation)
        {
            if (!string.IsNullOrEmpty(evaluation.AdminFailureReasons))
                return $"Disqualified - Failed Administrative: {evaluation.AdminFailureReasons}";
            if (!string.IsNullOrEmpty(evaluation.TechnicalFailureReasons))
                return $"Disqualified - Failed Technical: {evaluation.TechnicalFailureReasons}";
            if (!string.IsNullOrEmpty(evaluation.ContractFailureReasons))
                return $"Disqualified - Failed Contract: {evaluation.ContractFailureReasons}";

            return "Disqualified - Previous step failure";
        }

        /// <summary>
        /// Determines if a bid is qualified based on step context and evaluation data
        /// </summary>
        protected virtual bool DetermineIsQualified(Domain.BidEvaluation evaluation, int step = 0)
        {
            if (evaluation == null)
                return false;

            // Check for any failure reasons that would disqualify the bid
            var hasAdminFailures = !string.IsNullOrEmpty(evaluation.AdminFailureReasons);
            var hasTechnicalFailures = !string.IsNullOrEmpty(evaluation.TechnicalFailureReasons);
            var hasContractFailures = !string.IsNullOrEmpty(evaluation.ContractFailureReasons);

            // If step is 0 (overview), check overall qualification
            if (step == 0)
            {
                if (hasAdminFailures || hasTechnicalFailures || hasContractFailures)
                    return false;

                return evaluation.EvaluationStatus == Nop.Plugin.SITA.Core.Domain.EvaluationStatus.Qualified;
            }

            // Check step-by-step qualification
            switch (step)
            {
                case 1: // Administrative
                    return !hasAdminFailures && IsAdministrativeStepComplete(evaluation) && evaluation.ComplyWithClauses == "Compliant" && evaluation.IsCsdRegistered == true;

                case 2: // Technical && IsTechnicalStepComplete(evaluation)
                    return !hasAdminFailures && !hasTechnicalFailures &&
                           IsAdministrativeStepComplete(evaluation);

                case 3: // Special Conditions
                    return !hasAdminFailures && !hasTechnicalFailures && !hasContractFailures &&
                           IsAdministrativeStepComplete(evaluation) && IsTechnicalStepComplete(evaluation) && IsSpecialConditionsStepComplete(evaluation);

                case 4: // Pricing
                    return !hasAdminFailures && !hasTechnicalFailures && !hasContractFailures &&
                           IsAdministrativeStepComplete(evaluation) && IsTechnicalStepComplete(evaluation) &&
                           IsSpecialConditionsStepComplete(evaluation) && evaluation.PricingScore > 0;

                default:
                    return evaluation.EvaluationStatus == Nop.Plugin.SITA.Core.Domain.EvaluationStatus.Qualified;
            }
        }

        /// <summary>
        /// Determines SBD evaluation status
        /// </summary>
        protected virtual string DetermineSBDStatus(Domain.BidEvaluation evaluation)
        {
            if (evaluation == null)
                return "Pending";

            // Check if technical evaluation has been completed
            if (evaluation.TechnicalEvaluationDate.HasValue)
                return evaluation.IsSbdDeclarationsCorrect ? "Verified" : "Rejected";

            return "Pending";
        }

        /// <summary>
        /// Determines special conditions status
        /// </summary>
        protected virtual string DetermineSpecialConditionsStatus(Domain.BidEvaluation evaluation)
        {
            if (evaluation?.SpecialConditionsAccepted == null)
                return "Pending";

            return evaluation.SpecialConditionsAccepted.Value ? "Accepted" : "Rejected";
        }

        /// <summary>
        /// Checks if administrative step is complete for a bid evaluation
        /// </summary>
        private bool IsAdministrativeStepComplete(Domain.BidEvaluation evaluation)
        {
            if (evaluation == null) return false;

            // todo: review this later
            //evaluation.HasValidBeeCertificate == true &&
            //evaluation.HasValidBankAccount == true &&
            bool pass = evaluation.IsCsdRegistered == true &&
                   evaluation.IsTaxCompliant == true &&
                   evaluation.IsRestricted == false &&
                   //!string.IsNullOrEmpty(evaluation.ComplyWithClauses) &&
                   evaluation.AdministrativeEvaluationDate.HasValue;
            return pass;
        }

        /// <summary>
        /// Checks if technical step is complete for a bid evaluation
        /// </summary>
        private bool IsTechnicalStepComplete(Domain.BidEvaluation evaluation)
        {
            if (evaluation == null) return false;

            bool pass = evaluation.TechnicalEvaluationDate != null;
            return pass;
        }

        /// <summary>
        /// Checks if special conditions step is complete for a bid evaluation
        /// </summary>
        private bool IsSpecialConditionsStepComplete(Domain.BidEvaluation evaluation)
        {
            if (evaluation == null) return false;

            bool pass = evaluation.SpecialConditionsAccepted == true &&
                   evaluation.SpecialConditionsEvaluationDate != null;
            return pass;
        }

        /// <summary>
        /// Calculates progress percentage for a bid based on completed evaluation steps
        /// </summary>
        protected virtual int CalculateProgressPercentage(Domain.BidEvaluation evaluation, int currentStep)
        {
            if (evaluation == null)
                return 0;

            var completedSteps = 0;
            var totalSteps = 4;

            // Count completed evaluation steps
            if (IsAdministrativeStepComplete(evaluation)) completedSteps++;
            if (IsTechnicalStepComplete(evaluation)) completedSteps++;
            if (IsSpecialConditionsStepComplete(evaluation)) completedSteps++;
            if (evaluation.PricingScore > 0) completedSteps++;

            return (int)Math.Round((double)completedSteps / totalSteps * 100);
        }

        /// <summary>
        /// Determines if evaluation can be started for this bid in current step
        /// </summary>
        protected virtual bool DetermineCanStartEvaluation(Domain.BidEvaluation evaluation, int step)
        {
            if (evaluation == null)
                return step == 1;

            return step switch
            {
                1 => !IsAdministrativeStepComplete(evaluation) && string.IsNullOrEmpty(evaluation.AdminFailureReasons),
                2 => IsAdministrativeStepComplete(evaluation) && !IsTechnicalStepComplete(evaluation) && string.IsNullOrEmpty(evaluation.TechnicalFailureReasons),
                3 => IsAdministrativeStepComplete(evaluation) && IsTechnicalStepComplete(evaluation) && !IsSpecialConditionsStepComplete(evaluation) && string.IsNullOrEmpty(evaluation.ContractFailureReasons),
                4 => IsAdministrativeStepComplete(evaluation) && IsTechnicalStepComplete(evaluation) && IsSpecialConditionsStepComplete(evaluation) && evaluation.PricingScore <= 0,
                _ => false
            };
        }

        /// <summary>
        /// Determines if a bid evaluation is qualified for pricing calculation
        /// </summary>
        protected virtual bool IsQualifiedForPricingCalculation(Domain.BidEvaluation evaluation)
        {
            if (evaluation == null)
                return false;

            // Check if bid has passed all previous evaluation steps
            var hasAdminFailures = !string.IsNullOrEmpty(evaluation.AdminFailureReasons);
            var hasTechnicalFailures = !string.IsNullOrEmpty(evaluation.TechnicalFailureReasons);
            var hasContractFailures = !string.IsNullOrEmpty(evaluation.ContractFailureReasons);

            // Must not have any failure reasons
            if (hasAdminFailures || hasTechnicalFailures || hasContractFailures)
                return false;

            // Must have completed all previous steps
            return IsAdministrativeStepComplete(evaluation) &&
                   IsTechnicalStepComplete(evaluation) &&
                   IsSpecialConditionsStepComplete(evaluation);
        }

        #endregion
    }
}
