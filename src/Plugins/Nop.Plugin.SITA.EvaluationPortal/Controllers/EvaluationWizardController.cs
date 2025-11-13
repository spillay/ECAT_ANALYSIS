using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Media;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Helpers;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Tasks;


namespace Nop.Plugin.SITA.EvaluationPortal.Controllers
{
    /// <summary>
    /// Evaluation Wizard Controller - New wizard-based evaluation interface
    /// </summary>
    [AutoValidateAntiforgeryToken]
    public class EvaluationWizardController : BasePublicController
    {
        #region Fields

        private readonly IEvaluationWizardService _evaluationWizardService;
        private readonly IEvaluationStepCompletionService _stepCompletionService;
        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly IEvaluationMessageService _evaluationMessageService;
        private readonly ISitaTableBuilderService _tableBuilderService;
        private readonly IPermissionService _permissionService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly INotificationService _notificationService;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<SitaRFQ> _sitaRfQRepository;
        private readonly IRepository<RFQSubmissionPreferentialGoal> _preferentialGoalRepository;
        private readonly IDownloadService _downloadService;
        private readonly IOrderService _orderService;
        private readonly ILogger _logger;
        private readonly IEvaluationReportPdfService _evaluationReportPdfService;
		// FOR MOCK EXERCISE
		private readonly IRepository<RFQSubmissionDocument> _rfqSubmissionDocumentRepository;
		private readonly IRepository<Download> _downloadRepository;



		#endregion

		#region Ctor

		public EvaluationWizardController(
            IEvaluationWizardService evaluationWizardService,
			IEvaluationStepCompletionService stepCompletionService,
			IBidEvaluationService bidEvaluationService,
			IEvaluationMessageService evaluationMessageService,
			ISitaTableBuilderService tableBuilderService,
			IPermissionService permissionService,
			ICustomerService customerService,
			IWorkContext workContext,
			INotificationService notificationService,
			IRepository<RFQSubmission> rfqSubmissionRepository,
			IRepository<SitaRFQ> sitaRfQRepository,
			IRepository<RFQSubmissionPreferentialGoal> preferentialGoalRepository,
			IRepository<BidEvaluation> bidEvaluationRepository,
			IRepository<SitaRFQPreferentialGoals> sitaPreferentialGoalsRepository,
			IDownloadService downloadService,
			IOrderService orderService,
			ILogger logger,
			  IEvaluationReportPdfService evaluationReportPdfService,
			  IRepository<RFQSubmissionDocument> rfqSubmissionDocumentRepository,
              IRepository<Download> downloadRepository
            )
		{
			_evaluationWizardService = evaluationWizardService;
			_stepCompletionService = stepCompletionService;
			_bidEvaluationService = bidEvaluationService;
			_evaluationMessageService = evaluationMessageService;
			_tableBuilderService = tableBuilderService;
			_permissionService = permissionService;
			_customerService = customerService;
			_workContext = workContext;
			_notificationService = notificationService;
			_rfqSubmissionRepository = rfqSubmissionRepository;
			_sitaRfQRepository = sitaRfQRepository;
			_preferentialGoalRepository = preferentialGoalRepository;
			_downloadService = downloadService;
			_orderService = orderService;
			_logger = logger;
			_evaluationReportPdfService = evaluationReportPdfService;
			_rfqSubmissionDocumentRepository = rfqSubmissionDocumentRepository;
            _downloadRepository = downloadRepository;
		}

		#endregion

		#region Methods

		/// <summary>
		/// Display the evaluation wizard
		/// </summary>
		/// <param name="rfqId">RFQ identifier</param>
		/// <param name="step">Current step (1-4)</param>
		/// <returns>A task that represents the asynchronous operation</returns>
		[HttpGet]
        public virtual async Task<IActionResult> Index(int rfqId, int step = 1)
        {
            try
            {
                if (rfqId <= 0)
                {
                    _notificationService.ErrorNotification("Invalid RFQ ID specified.");
                    return RedirectToAction("List", "EvaluationPortal");
                }

                // Validate step range
                if (step < 1 || step > 4)
                {
                    step = await _stepCompletionService.GetCurrentStepAsync(rfqId);
                }

                // Validate step access
                if (!await _evaluationWizardService.ValidateStepAccessAsync(rfqId, step))
                {
                    var currentStep = await _stepCompletionService.GetCurrentStepAsync(rfqId);
                    _notificationService.WarningNotification($"Step {step} is not accessible. Redirecting to current step {currentStep}.");
                    return RedirectToAction("Index", new { rfqId, step = currentStep });
                }

                // Prepare the wizard model
                var model = await _evaluationWizardService.PrepareEvaluationWizardModelAsync(rfqId, step);

                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationWizard/Index.cshtml", model);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error displaying evaluation wizard for RFQ {rfqId}, Step {step}: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while loading the evaluation wizard.");
                return RedirectToAction("List", "EvaluationPortal");
            }
        }

        /// <summary>
        /// Handle wizard navigation and actions
        /// </summary>
        /// <param name="model">Wizard model</param>
        /// <param name="submitButton">The button that was clicked</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> Index(EvaluationWizardModel model, string submitButton)
        {
            try
            {
                if (model.RFQId <= 0)
                {
                    _notificationService.ErrorNotification("Invalid RFQ ID.");
                    return RedirectToAction("List", "EvaluationPortal");
                }

                // Handle different navigation actions
                switch (submitButton?.ToLowerInvariant())
                {
                    case "previous":
                        Console.WriteLine("Handling Previous Step");
                        return await HandlePreviousStep(model);

                    case "next":
                        Console.WriteLine("Handling Next Step");
                        return await HandleNextStep(model);

                    case "complete":
                        Console.WriteLine("Handling Complete Evaluation");
                        return await HandleCompleteEvaluation(model);

                    case "cancel":
                        Console.WriteLine("Handling Cancel RFQ");
                        return await HandleCancelRFQ(model);

                    case "gotostep":
                        Console.WriteLine("Handling Go To Step");
                        return await HandleGoToStep(model);

                    default:
                        Console.WriteLine($"Unknown submitButton value: '{submitButton}' - Re-displaying current step");
                        // Re-display current step
                        var refreshedModel = await _evaluationWizardService.PrepareEvaluationWizardModelAsync(model.RFQId, model.CurrentStep);
                        return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationWizard/Index.cshtml", refreshedModel);
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error handling wizard navigation for RFQ {model.RFQId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while processing your request.");
                return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
            }
        }

        /// <summary>
        /// Start administrative evaluation (Step 1)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="bidId">Bid identifier</param>
        /// <param name="isQualified">Whether bid is qualified</param>
        /// <param name="disqualificationReason">Reason for disqualification (if applicable)</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> StartAdministrativeEvaluationWizard(int rfqId, int bidId, bool isQualified, string disqualificationReason = null)
        {
            try
            {
                // Placeholder for starting administrative evaluation
                // TODO: Implement actual evaluation start logic using available service methods
                var success = true; // Placeholder logic
                var message = "Administrative evaluation completed successfully.";

                if (success)
                {
                    _notificationService.SuccessNotification(message);
                    return Json(new { success = true, message = "Evaluation completed" });
                }
                else
                {
                    return Json(new { success = false, message = "Administrative evaluation failed" });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting administrative evaluation for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during evaluation" });
            }
        }
        [HttpPost]
        public virtual async Task<IActionResult> StartAdminEvaluation(int rfqId)
        {
            Console.WriteLine("StartAdministrativeEvaluation");
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            var evaluationResults = new List<object>();
            try
            {
                var submissions = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .ToList();

                if (!submissions.Any())
                {
                    return Json(new { success = false, message = $"No submissions found for RFQ #{rfqId}" });
                }

                foreach (var submission in submissions)
                {
                    CsdValidationModel result = await _evaluationWizardService.ValidateCsdRequirementsAsync(submission);

                    bool adminPassed = result.IsValid;
                    var supplier = await _customerService.GetCustomerByIdAsync(submission.SupplierId);
                    var supplierName = supplier?.Company ?? $"Supplier #{submission.SupplierId}";

                    evaluationResults.Add(new
                    {
                        submissionId = submission.Id,
                        supplierName,
                        maaaNumber = "maaaNumber",
                        legalName = result.ValidationResult.LegalName,
                        csdRegistered = result.ValidationResult.IsRegistered,
                        isActive = result.ValidationResult.IsActive,
                        taxCompliant = result.ValidationResult.IsTaxCompliant,
                        taxStatus = result.ValidationResult.TaxComplianceStatus,
                        businessStatus = result.ValidationResult.BusinessStatus,
                        isRestricted = result.ValidationResult.IsRestricted,
                        hasValidBankAccount = result.ValidationResult.HasValidBankAccount,
                        adminPassed,
                        status = adminPassed ? "Passed" : "Failed",
                        checks = result.CheckResults,
                        reason = adminPassed ?
                                    "All administrative requirements met" :
                                    "One or more administrative requirements not met",
                        lastVerified = result.ValidationResult.LastVerificationDate?.ToString("yyyy-MM-dd HH:mm") ?? "Unknown",
                        dataRetrieved = result.ValidationResult.DataRetrievedDate.ToString("yyyy-MM-dd HH:mm")
                    });
                }
                await _evaluationWizardService.SaveAdministrativeEvaluationResults(rfqId, evaluationResults, customer.Id);
                return Json(new { success = true, data = evaluationResults });

            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting administrative evaluation for RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during evaluation" });
            }

        }

        /// <summary>
        /// Start technical evaluation (Step 2)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="bidId">Bid identifier</param>
        /// <param name="isSbdCorrect">Whether SBD declarations are correct</param>
        /// <param name="evaluationNotes">Evaluation notes</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> StartTechnicalEvaluationWizard(int rfqId, int bidId, bool isSbdCorrect, string evaluationNotes = null)
        {
            try
            {
                // Placeholder for starting technical evaluation
                // TODO: Implement actual evaluation start logic using available service methods
                var success = true; // Placeholder logic
                var message = "Technical evaluation completed successfully.";

                if (success)
                {
                    _notificationService.SuccessNotification(message);
                    return Json(new { success = true, message = "SBD evaluation completed" });
                }
                else
                {
                    return Json(new { success = false, message = "Technical evaluation failed" });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting technical evaluation for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during SBD evaluation" });
            }
        }

        /// <summary>
        /// Start contract verification (Step 3)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="bidId">Bid identifier</param>
        /// <param name="isAccepted">Whether special conditions are accepted</param>
        /// <param name="evaluationNotes">Evaluation notes</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> StartContractVerificationWizard(int rfqId, int bidId, bool isAccepted, string evaluationNotes = null)
        {
            try
            {
                // Placeholder for starting contract verification
                // TODO: Implement actual evaluation start logic using available service methods
                var success = true; // Placeholder logic
                var message = "Special conditions evaluation completed successfully.";

                if (success)
                {
                    _notificationService.SuccessNotification(message);
                    return Json(new { success = true, message = "Special conditions evaluation completed" });
                }
                else
                {
                    return Json(new { success = false, message = "Contract verification failed" });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting contract verification for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during special conditions evaluation" });
            }
        }

        /// <summary>
        /// Start pricing calculation (Step 4)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> StartPricingCalculationWizard(int rfqId)
        {
            try
            {
                // Call the service method to calculate pricing scores
                var result = await _evaluationWizardService.CalculatePricingScoresAsync(rfqId);

                if (result.Success)
                {
                    _notificationService.SuccessNotification(result.Message);
                    return Json(new
                    {
                        success = true,
                        message = result.Message,
                        calculatedBids = result.CalculatedBidsCount
                    });
                }
                else
                {
                    _notificationService.ErrorNotification(result.Message);
                    return Json(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting pricing calculation for RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during pricing calculation" });
            }
        }

        /// <summary>
        /// Send evaluation message to supplier (leverages existing EvaluationMessageService)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="bidId">Bid identifier</param>
        /// <param name="supplierId">Supplier customer identifier</param>
        /// <param name="subject">Message subject</param>
        /// <param name="message">Message body</param>
        /// <param name="isUrgent">Whether message is urgent</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> SendEvaluationMessageWizard(int rfqId, int bidId, int supplierId, string subject, string message, bool isUrgent = false)
        {
            try
            {
                var currentUser = await _workContext.GetCurrentCustomerAsync();

                // Leverage existing EvaluationMessageService
                var success = await _evaluationMessageService.SendEvaluatorMessageAsync(
                    bidSubmissionId: bidId,
                    evaluatorId: currentUser.Id,
                    supplierId: supplierId,
                    subject: subject,
                    messageBody: message,
                    messageType: Domain.EvaluationMessageType.GeneralInquiry,
                    isUrgent: isUrgent
                );

                if (success)
                {
                    _notificationService.SuccessNotification("Message sent successfully.");
                    return Json(new { success = true, message = "Message sent to supplier" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to send message" });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending evaluation message for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while sending the message" });
            }
        }

        /// <summary>
        /// Get special conditions data for a specific bid
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetSpecialConditionsData(int bidId, int rfqId)
        {
            Console.WriteLine($"Fetching special conditions data for Bid {bidId} and RFQ {rfqId}");
            try
            {
                // Get the RFQ submission (bid)
                var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);

                var rfq = await _sitaRfQRepository.GetByIdAsync(submission.RFQId);
                // todo: remove order fetching when SpecialConditions field is added to SitaRfQ
                Console.WriteLine($"Fetching order for RFQ {rfq.Id}");
                var order = await _orderService.GetOrderByIdAsync(rfq.OrderId);
                var specialConditions = RFQUtils.GetFromCheckoutAttributes(order, "Special Conditions");

                if (submission == null)
                {
                    return Json(new { success = false, message = "Submission not found." });
                }

                // Get supplier information
                var supplier = await _customerService.GetCustomerByIdAsync(submission.SupplierId);
                var supplierName = supplier != null ?
                    (!string.IsNullOrEmpty(supplier.Company) ? supplier.Company : $"{supplier.FirstName} {supplier.LastName}".Trim()) :
                    "Unknown Supplier";

                // Prepare special conditions data
                var specialConditionsData = new
                {
                    bidId = submission.Id,
                    supplierName,
                    bidReference = submission.BidReference ?? $"BID-{submission.Id:D6}",
                    acceptAllSpecialConditions = submission.AcceptAllSpecialConditions,
                    nonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty,
                    alternativeSolution = submission.AlternativeSolution ?? string.Empty,
                    specialConditions = specialConditions ?? string.Empty,
                    submittedOn = submission.SubmittedOnUtc?.ToString("yyyy-MM-dd HH:mm") ?? "Not submitted",
                    status = "Pending" // Default status for evaluation
                };

                return Json(new
                {
                    success = true,
                    data = specialConditionsData
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting special conditions data for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while loading special conditions data." });
            }
        }

        /// <summary>
        /// Evaluate special conditions for a specific bid (Accept/Reject)
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> EvaluateSpecialConditions(int bidId, string action, string rejectionReason = null)
        {
            try
            {
                var currentUser = await _workContext.GetCurrentCustomerAsync();

                if (await _customerService.IsGuestAsync(currentUser))
                    return Json(new { success = false, message = "Authentication required" });

                if (!await _customerService.IsRegisteredAsync(currentUser))
                    return Json(new { success = false, message = "Access denied" });

                // Get the RFQ submission
                var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);
                if (submission == null)
                {
                    return Json(new { success = false, message = "Submission not found." });
                }

                // Process the evaluation based on action
                bool isAccepted = action?.ToLower() == "accept";
                string evaluationNotes = isAccepted ? "Special conditions accepted" : rejectionReason;

                // Get bid evaluation for this submission and evaluator
                var bidEvaluation = await _bidEvaluationService.GetBidEvaluationAsync(bidId, currentUser.Id);

                if (bidEvaluation == null)
                {
                    return Json(new { success = false, message = "Bid evaluation record not found. Please ensure the evaluation has been started." });
                }

                // Update special conditions evaluation fields
                bidEvaluation.SpecialConditionsAccepted = isAccepted;
                bidEvaluation.SpecialConditionsRejectionReason = isAccepted ? null : rejectionReason;
                bidEvaluation.SpecialConditionsEvaluationDate = DateTime.UtcNow;
                bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                // Update the bid evaluation
                await _bidEvaluationService.UpdateBidEvaluationAsync(bidEvaluation);

                var message = isAccepted ?
                    "Special conditions have been accepted successfully." :
                    "Special conditions have been rejected and feedback has been sent to the supplier.";

                return Json(new { success = true, message = message });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error evaluating special conditions for Bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while processing the evaluation." });
            }
        }

        //Get technical bids for Technical Evaluation
        [HttpGet]
        public async Task<IActionResult> GetTechnicalBids(int rfqId)
        {
            // Get the technical step model for the RFQ
            var technicalStep = await _evaluationWizardService.PrepareTechnicalStepModelAsync(rfqId);

            if (technicalStep?.Bids == null)
                return Json(new { success = false, message = "No bids found." });

            return Json(new { success = true, bids = technicalStep.Bids });
        }

        //ADDED by Elias
        [HttpPost]
        public virtual async Task<IActionResult> StartTechnicalEvaluation(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (await _customerService.IsGuestAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                // Prepare technical model which will initialize the evaluation
                var technicalModel = await _evaluationWizardService.PrepareTechnicalStepModelAsync(rfqId);

                if (technicalModel?.Bids == null || !technicalModel.Bids.Any())
                    return Json(new { success = false, message = "No technical bids found for evaluation." });

                await _logger.InformationAsync($"Technical evaluation started for RFQ {rfqId} by user {customer.Id}");

                return Json(new
                {
                    success = true,
                    message = "Technical evaluation started successfully. Please wait while the page refreshes.",
                    totalBids = technicalModel.Bids.Count
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error starting technical evaluation for RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred during evaluation" });
            }
        }

        #region Report Generation Actions

        /// <summary>
        /// Download Administrative Evaluation Report
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>PDF file</returns>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadAdministrativeReport(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action("Index", new { rfqId }) });
                }

                // Generate the administrative report
                var pdfBytes = await _evaluationReportPdfService.GenerateAdministrativeReportAsync(rfqId);

                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    throw new Exception("PDF generation returned empty result");
                }

                return File(
                    pdfBytes,
                    "application/pdf",
                    $"Administrative_Report_RFQ_{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error generating administrative report for RFQ {rfqId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("Failed to generate administrative report");
                return RedirectToAction("Index", new { rfqId });
            }
        }

        /// <summary>
        /// Download Technical Evaluation Report
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>PDF file</returns>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadTechnicalReport(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action("Index", new { rfqId }) });
                }

                // Generate the technical report
                var pdfBytes = await _evaluationReportPdfService.GenerateTechnicalReportAsync(rfqId);

                return File(
                    pdfBytes,
                    MimeTypes.ApplicationPdf,
                    $"Technical_Report_RFQ_{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error generating technical report for RFQ {rfqId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("Failed to generate technical report");
                return RedirectToAction("Index", new { rfqId });
            }
        }

        /// <summary>
        /// Download Special Conditions Evaluation Report
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>PDF file</returns>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadSpecialConditionsReport(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action("Index", new { rfqId }) });
                }

                // Generate the special conditions report
                var pdfBytes = await _evaluationReportPdfService.GenerateSpecialConditionsReportAsync(rfqId);

                return File(
                    pdfBytes,
                    MimeTypes.ApplicationPdf,
                    $"Special_Conditions_Report_RFQ_{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error generating special conditions report for RFQ {rfqId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("Failed to generate special conditions report");
                return RedirectToAction("Index", new { rfqId });
            }
        }

        /// <summary>
        /// Download Pricing & Preferential Goals Evaluation Report
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>PDF file</returns>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadPricingReport(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action("Index", new { rfqId }) });
                }

                // Generate the pricing report
                var pdfBytes = await _evaluationReportPdfService.GeneratePricingReportAsync(rfqId);

                return File(
                    pdfBytes,
                    MimeTypes.ApplicationPdf,
                    $"Pricing_Report_RFQ_{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error generating pricing report for RFQ {rfqId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("Failed to generate pricing report");
                return RedirectToAction("Index", new { rfqId });
            }
        }

        /// <summary>
        /// Download Full Consolidated Evaluation Report
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>PDF file</returns>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadConsolidatedReport(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Login", "Customer", new { returnUrl = Url.Action("Index", new { rfqId }) });
                }

                // Generate the full consolidated report
                var pdfBytes = await _evaluationReportPdfService.GenerateConsolidatedEvaluationReportAsync(rfqId);

                return File(
                    pdfBytes,
                    MimeTypes.ApplicationPdf,
                    $"Consolidated_Evaluation_Report_RFQ_{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                );
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error generating consolidated report for RFQ {rfqId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("Failed to generate consolidated report");
                return RedirectToAction("Index", new { rfqId });
            }
        }

        #endregion

        #region Pricing Calculation Actions

        /// <summary>
        /// Calculate final scores for all bids using 80% pricing + 20% preferential goals
        /// Formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> CalculateFinalScores(int rfqId, string scoringMethod = "80-20")
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                // Get all submissions for this RFQ
                var submissions = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .ToList();

                if (!submissions.Any())
                    return Json(new { success = false, message = "No bids found for calculation" });

                var results = new List<object>();
                var lowestBidAmount = submissions.Min(s => s.TotalAmount);

                foreach (var submission in submissions)
                {
                    // Calculate pricing score using correct formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
                    var priceDifference = submission.TotalAmount - lowestBidAmount;
                    var pricingScore = lowestBidAmount > 0 ?
                        80 * (1 - (priceDifference / lowestBidAmount)) : 0;

                    // Calculate preferential goals score (20% weight)
                    var preferentialGoalsTotal = await CalculatePreferentialGoalsScoreAsync(submission.Id);

                    // Final score = pricing score + preferential goals score
                    var finalScore = Math.Round(pricingScore + preferentialGoalsTotal, 2);

                    // Get or create bid evaluation record
                    var bidEvaluation = await _bidEvaluationService.GetBidEvaluationAsync(submission.Id, customer.Id);

                    if (bidEvaluation == null)
                    {
                        bidEvaluation = new BidEvaluation
                        {
                            BidSubmissionId = submission.Id,
                            EvaluatorId = customer.Id,
                            CreatedOnUtc = DateTime.UtcNow,
                            EvaluationStatus = EvaluationStatus.InProgress
                        };
                        await _bidEvaluationService.InsertBidEvaluationAsync(bidEvaluation);
                    }

                    // Update scores
                    bidEvaluation.PricingScore = (int)Math.Round(pricingScore);
                    bidEvaluation.PreferentialGoalsScore = (int)Math.Round(preferentialGoalsTotal);
                    bidEvaluation.FinalScore = (int)Math.Round(finalScore);
                    bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                    await _bidEvaluationService.UpdateBidEvaluationAsync(bidEvaluation);

                    results.Add(new
                    {
                        bidId = submission.Id,
                        bidReference = submission.BidReference,
                        bidAmount = submission.TotalAmount,
                        pricingScore = Math.Round(pricingScore, 2),
                        preferentialScore = Math.Round(preferentialGoalsTotal, 2),
                        finalScore = Math.Round(finalScore, 2)
                    });
                }

                // Calculate rankings with tie-breaking
                await CalculateRankingsAsync(rfqId, customer.Id);

                return Json(new { success = true, message = "Final scores calculated successfully", data = results });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error calculating final scores for RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while calculating scores" });
            }
        }

        /// <summary>
        /// Get detailed score breakdown for a specific bid
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetBidScoreBreakdown(int bidId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                var submission = await _rfqSubmissionRepository.GetByIdAsync(bidId);
                if (submission == null)
                    return Json(new { success = false, message = "Bid not found" });

                var bidEvaluation = await _bidEvaluationService.GetBidEvaluationAsync(bidId, customer.Id);
                if (bidEvaluation == null)
                    return Json(new { success = false, message = "Bid evaluation not found" });

                // Get supplier information
                var supplier = await _customerService.GetCustomerByIdAsync(submission.SupplierId);
                var supplierName = supplier != null ?
                    (!string.IsNullOrEmpty(supplier.Company) ? supplier.Company : $"{supplier.FirstName} {supplier.LastName}".Trim()) :
                    "Unknown Supplier";

                // Get preferential goals breakdown
                var preferentialGoals = await GetPreferentialGoalsBreakdownAsync(bidId);

                var breakdown = new
                {
                    bidReference = submission.BidReference,
                    supplierName,
                    bidAmount = submission.TotalAmount,
                    scoring = new
                    {
                        pricing = new
                        {
                            score = bidEvaluation.PricingScore,
                            weight = "80%",
                            calculation = "80 * (1 - (Pt - Pmin) / Pmin)"
                        },
                        preferentialGoals = new
                        {
                            score = bidEvaluation.PreferentialGoalsScore,
                            weight = "20%",
                            breakdown = preferentialGoals
                        },
                        finalScore = bidEvaluation.FinalScore,
                        rank = bidEvaluation.Rank
                    }
                };

                return Json(new { success = true, data = breakdown });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting bid score breakdown for bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving score breakdown" });
            }
        }

        /// <summary>
        /// Get preferential goals data for evaluation popup
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetPreferentialGoalsData(int bidId, int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                var (success, message, goals) = await _evaluationWizardService.GetPreferentialGoalsDataAsync(bidId, rfqId);

                var responseData = new
                {
                    bidId,
                    rfqId,
                    status = "Pending",
                    supplierName = $"Supplier for Bid {bidId}",
                    goals,
                    totalMaxPoints = goals.Sum(g => g.MaxPoints),
                    totalClaimedPoints = goals.Sum(g => g.ClaimedPoints),
                    totalAwardedPoints = goals.Where(g => g.AwardedPoints.HasValue).Sum(g => g.AwardedPoints.Value)
                };

                return Json(new { success = true, data = responseData });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting preferential goals data for bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving preferential goals data" });
            }
        }

        /// <summary>
        /// Save preferential goals evaluation
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> SavePreferentialGoalsEvaluation(int bidId, string evaluationData)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                if (string.IsNullOrEmpty(evaluationData))
                    return Json(new { success = false, message = "No evaluation data provided" });

                // Parse the evaluation data
                Console.WriteLine($"Received evaluation data: {evaluationData}");
                var evaluationJson = JsonSerializer.Deserialize<Dictionary<string, object>>(evaluationData);

                if (!evaluationJson.ContainsKey("goals"))
                    return Json(new { success = false, message = "Invalid evaluation data format" });

                var goalsArray = JsonSerializer.Deserialize<JsonElement[]>(evaluationJson["goals"].ToString());

                List<PreferentialGoalModel> goalsList = new List<PreferentialGoalModel>();
                foreach (var goal in goalsArray)
                {
                    goalsList.Add(new PreferentialGoalModel
                    {
                        PreferentialGoalId = goal.GetInt32(),
                        AwardedPoints = goal.GetInt32()
                    });
                }

                var (success, message) = await _evaluationWizardService.SavePreferentialGoalsEvaluationAsync(bidId, goalsList, customer.Id);

                if (!success)
                {
                    await _logger.ErrorAsync($"Error saving preferential goals evaluation for bid {bidId}: {message}");
                    return Json(new { success = false, message });
                }

                await _logger.InformationAsync(
                    $"Preferential goals evaluation completed for bid {bidId} by evaluator {customer.Id}");

                return Json(new
                {
                    success = true,
                    message = $"Preferential goals evaluation saved successfully. {message}",
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving preferential goals evaluation for bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while saving preferential goals evaluation" });
            }
        }

        /// <summary>
        /// Download evidence file for a preferential goal
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> DownloadPreferentialGoalEvidence(int downloadId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Challenge();

                var download = await _downloadService.GetDownloadByIdAsync(downloadId);

                if (download == null)
                    return NotFound();

                if (download.UseDownloadUrl)
                {
                    return Redirect(download.DownloadUrl);
                }
                else
                {
                    var fileName = !string.IsNullOrWhiteSpace(download.Filename) ? download.Filename : downloadId.ToString();
                    var contentType = !string.IsNullOrWhiteSpace(download.ContentType) ? download.ContentType : MimeTypes.ApplicationOctetStream;

                    return new FileContentResult(download.DownloadBinary, contentType)
                    {
                        FileDownloadName = fileName
                    };
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error downloading evidence file {downloadId}: {ex.Message}", ex);
                return NotFound();
            }
        }

        /// <summary>
        /// Mark a bid as the recommended winner
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> RecommendWinningBid(int bidId, int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                // Get all evaluations for this RFQ
                var allSubmissions = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .Select(s => s.Id)
                    .ToList();

                // Clear existing recommendations for this RFQ
                foreach (var submissionId in allSubmissions)
                {
                    var evaluation = await _bidEvaluationService.GetBidEvaluationAsync(submissionId, customer.Id);
                    if (evaluation != null)
                    {
                        evaluation.Comments = evaluation.Comments?.Replace("[RECOMMENDED WINNER]", "").Trim();
                        await _bidEvaluationService.UpdateBidEvaluationAsync(evaluation);
                    }
                }

                // Set new recommendation
                var winningEvaluation = await _bidEvaluationService.GetBidEvaluationAsync(bidId, customer.Id);
                if (winningEvaluation == null)
                    return Json(new { success = false, message = "Bid evaluation not found" });

                winningEvaluation.Comments = $"[RECOMMENDED WINNER] {winningEvaluation.Comments ?? ""}".Trim();
                winningEvaluation.UpdatedOnUtc = DateTime.UtcNow;
                await _bidEvaluationService.UpdateBidEvaluationAsync(winningEvaluation);

                return Json(new { success = true, message = "Winning bid recommendation updated successfully" });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error recommending winning bid {bidId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while updating recommendation" });
            }
        }

        /// <summary>
        /// Finalize the evaluation process for an RFQ
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> FinalizeEvaluation(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                    return Json(new { success = false, message = "Authentication required" });

                // Get all submissions for this RFQ
                var submissionIds = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .Select(s => s.Id)
                    .ToList();

                // Update all evaluations to completed status
                foreach (var submissionId in submissionIds)
                {
                    var evaluation = await _bidEvaluationService.GetBidEvaluationAsync(submissionId, customer.Id);
                    if (evaluation != null)
                    {
                        evaluation.EvaluationStatus = EvaluationStatus.Qualified; // Use Qualified instead of Completed
                        evaluation.UpdatedOnUtc = DateTime.UtcNow;
                        await _bidEvaluationService.UpdateBidEvaluationAsync(evaluation);
                    }
                }

                // Step completion will be determined by the service based on evaluation status
                // await _stepCompletionService.CompleteStepAsync(rfqId, customer.Id, 4);

                return Json(new { success = true, message = "Evaluation finalized successfully" });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error finalizing evaluation for RFQ {rfqId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while finalizing evaluation" });
            }
        }

        #endregion

        #region Pricing Calculation Utilities

        /// <summary>
        /// Calculate preferential goals score for a submission (20% of total score)
        /// </summary>
        private async Task<decimal> CalculatePreferentialGoalsScoreAsync(int submissionId)
        {
            try
            {
                var preferentialGoals = _preferentialGoalRepository.Table
                    .Where(pg => pg.RFQSubmissionId == submissionId)
                    .ToList();

                if (!preferentialGoals.Any())
                    return 0;

                // Sum up all awarded points, fallback to claimed points if not evaluated yet
                var totalScore = preferentialGoals.Sum(pg => pg.AwardedPoints ?? pg.ClaimedPoints);

                // Apply 20% weight to preferential goals score
                return Math.Round((decimal)totalScore * 0.2m, 2);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error calculating preferential goals score for submission {submissionId}: {ex.Message}", ex);
                return 0;
            }
        }

        /// <summary>
        /// Calculate rankings with tie-breaking randomization
        /// </summary>
        private async Task<bool> CalculateRankingsAsync(int rfqId, int evaluatorId)
        {
            try
            {
                // Get all submissions for this RFQ
                var submissionIds = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .Select(s => s.Id)
                    .ToList();

                var evaluations = new List<BidEvaluation>();
                foreach (var submissionId in submissionIds)
                {
                    var evaluation = await _bidEvaluationService.GetBidEvaluationAsync(submissionId, evaluatorId);
                    if (evaluation != null)
                        evaluations.Add(evaluation);
                }

                if (!evaluations.Any())
                    return false;

                // Group by final score to handle ties
                var scoreGroups = evaluations
                    .GroupBy(e => e.FinalScore)
                    .OrderByDescending(g => g.Key)
                    .ToList();

                var currentRank = 1;
                var random = new Random();

                foreach (var scoreGroup in scoreGroups)
                {
                    var tiedBids = scoreGroup.ToList();

                    if (tiedBids.Count > 1)
                    {
                        // Randomize order for tied bids
                        tiedBids = tiedBids.OrderBy(x => random.Next()).ToList();
                    }

                    // Assign ranks
                    foreach (var evaluation in tiedBids)
                    {
                        evaluation.Rank = currentRank++;
                        evaluation.UpdatedOnUtc = DateTime.UtcNow;
                        await _bidEvaluationService.UpdateBidEvaluationAsync(evaluation);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error calculating rankings for RFQ {rfqId}: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Get preferential goals breakdown for a bid
        /// </summary>
        private async Task<object> GetPreferentialGoalsBreakdownAsync(int bidId)
        {
            try
            {
                var preferentialGoals = _preferentialGoalRepository.Table
                    .Where(pg => pg.RFQSubmissionId == bidId)
                    .ToList();

                var totalClaimed = preferentialGoals.Sum(pg => pg.ClaimedPoints);
                var totalAwarded = preferentialGoals.Sum(pg => pg.AwardedPoints ?? pg.ClaimedPoints);

                var goals = preferentialGoals.Select(pg => new
                {
                    goalId = pg.PreferentialGoalId,
                    claimedPoints = pg.ClaimedPoints,
                    awardedPoints = pg.AwardedPoints ?? pg.ClaimedPoints,
                    isEvaluated = pg.AwardedPoints.HasValue,
                    evaluatedOn = pg.EvaluatedOnUtc?.ToString("yyyy-MM-dd HH:mm")
                }).ToList();

                return new
                {
                    totalClaimed,
                    totalAwarded,
                    goals
                };
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting preferential goals breakdown for bid {bidId}: {ex.Message}", ex);
                return new { totalClaimed = 0, totalAwarded = 0, goals = new List<object>() };
            }
        }

        #endregion

        #endregion

        #region Utilities

        /// <summary>
        /// Handle navigation to previous step
        /// </summary>
        protected virtual async Task<IActionResult> HandlePreviousStep(EvaluationWizardModel model)
        {
            var previousStep = _evaluationWizardService.GetPreviousStep(model.CurrentStep);
            if (previousStep.HasValue)
            {
                return RedirectToAction("Index", new { rfqId = model.RFQId, step = previousStep.Value });
            }

            // Stay on current step if no previous step
            _notificationService.WarningNotification("You are already on the first step.");
            return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
        }

        /// <summary>
        /// Handle navigation to next step
        /// </summary>
        protected virtual async Task<IActionResult> HandleNextStep(EvaluationWizardModel model)
        {
            Console.WriteLine($"Inside HandleNextStep, using OrderId: {model.OrderId}");
            var nextStep = await _evaluationWizardService.GetNextStepAsync(model.OrderId, model.CurrentStep);
            if (nextStep.HasValue)
            {
                return RedirectToAction("Index", new { rfqId = model.RFQId, step = nextStep.Value });
            }

            // Check if current step is complete
            // var canAccess = await _stepCompletionService.CanAccessStepAsync(model.OrderId, model.CurrentStep + 1);
            // if (!canAccess)
            // {
            //     _notificationService.WarningNotification("Complete the current step before proceeding to the next step.");
            // }
            // else
            // {
            //     _notificationService.SuccessNotification("You have reached the final step.");
            // }

            return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
        }

        /// <summary>
        /// Handle direct navigation to a specific step
        /// </summary>
        protected virtual async Task<IActionResult> HandleGoToStep(EvaluationWizardModel model)
        {
            // This would be used if we implement step navigation buttons
            // For now, redirect to current step
            return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
        }

        /// <summary>
        /// Handle completion of the evaluation wizard
        /// </summary>
        protected virtual async Task<IActionResult> HandleCompleteEvaluation(EvaluationWizardModel model)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                // Check if pricing calculation step is complete before allowing completion
                var isPricingComplete = await _stepCompletionService.IsPricingCalculationStepCompleteAsync(model.RFQId);
                if (!isPricingComplete)
                {
                    _notificationService.WarningNotification("Please complete the pricing calculation step before finalizing the evaluation.");
                    return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
                }
                Console.WriteLine("All steps completed. Finalizing evaluation... for RFQ " + model.RFQId);
                var (success, message) = await _evaluationWizardService.MarkEvaluationAsCompleteAsync(model.RFQId, customer.Id);
                if (!success)
                {
                    _notificationService.ErrorNotification(message);
                    return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
                }

                _notificationService.SuccessNotification("Evaluation completed successfully. All steps have been finalized.");
                return RedirectToAction("Index", "EvaluationPortal");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error completing evaluation for RFQ {model.RFQId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while completing the evaluation.");
                return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
            }
        }

        /// <summary>
        /// Handle RFQ cancellation from the evaluation wizard
        /// </summary>
        protected virtual async Task<IActionResult> HandleCancelRFQ(EvaluationWizardModel model)
        {
            try
            {
                Console.WriteLine($"HandleCancelRFQ called for RFQ ID: {model.RFQId}");

                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in
                if (await _customerService.IsGuestAsync(customer))
                {
                    _notificationService.ErrorNotification("Authentication required");
                    return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
                }

                // Validate RFQ ID
                if (model.RFQId <= 0)
                {
                    _notificationService.ErrorNotification("Invalid RFQ ID");
                    return RedirectToAction("Index", "EvaluationPortal");
                }

                // Get the RFQ 
                var rfq = await _sitaRfQRepository.GetByIdAsync(model.RFQId);
                if (rfq == null)
                {
                    _notificationService.ErrorNotification("RFQ not found");
                    return RedirectToAction("Index", "EvaluationPortal");
                }

              
                if (rfq.Status == RfqStatus.Awarded)
                {
                    _notificationService.ErrorNotification("Cannot cancel an RFQ that has already been awarded");
                    return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
                }

                if (rfq.Status == RfqStatus.Canceled)
                {
                    _notificationService.WarningNotification("RFQ is already cancelled");
                    return RedirectToAction("Index", "EvaluationPortal");
                }

                // Update RFQ status to Canceled
                rfq.Status = RfqStatus.Canceled;
                rfq.CancelledDateUtc = DateTime.UtcNow;
                rfq.CancelledByUser = customer.Id;
                await _sitaRfQRepository.UpdateAsync(rfq);

                // Log the cancellation
                await _logger.InformationAsync($"RFQ {rfq.RfqNumber} (ID: {model.RFQId}) was cancelled by user {customer.Username} (ID: {customer.Id})");

                _notificationService.SuccessNotification($"RFQ {rfq.RfqNumber} has been successfully cancelled.");

                return RedirectToAction("Index", "EvaluationPortal");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error handling RFQ cancellation for RFQ {model.RFQId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while cancelling the RFQ.");
                return RedirectToAction("Index", new { rfqId = model.RFQId, step = model.CurrentStep });
            }
        }

		#endregion
		#region MOCK EXERCISE
		[HttpGet]
		public async Task<IActionResult> GetRfqDocuments(int rfqId)
		{
			try
			{
				var documents = await (from doc in _rfqSubmissionDocumentRepository.Table
									   join dl in _downloadRepository.Table on doc.DownloadId equals dl.Id
                                       join sub in _rfqSubmissionRepository.Table on doc.RFQSubmissionId equals sub.Id
									   where sub.RFQId == rfqId
									   orderby doc.DisplayOrder
									   select new
									   {
										   doc.Id,
										   doc.DocumentType,
										   doc.DocumentCategory,
										   doc.Description,
										   doc.IsRequired,
										   doc.DisplayOrder,
										   doc.UploadedOnUtc,
										   DownloadId = dl.Id,
										   FileName = dl.Filename,
										   dl.Extension,
										   dl.UseDownloadUrl,
										   dl.DownloadUrl,
										   dl.ContentType
									   })
					  .ToListAsync();


				var docList = new List<object>();

				foreach (var doc in documents)
				{
					var download = await _downloadService.GetDownloadByIdAsync(doc.DownloadId);
					if (download == null)
						continue;

					var fileName = !string.IsNullOrEmpty(download.Filename)
						? download.Filename
						: $"{download.DownloadGuid}{download.Extension}";

					var url = download.UseDownloadUrl
						? download.DownloadUrl
						: Url.Action("DownloadFile", "EvaluationWizard", new { id = download.Id });

					docList.Add(new
					{
						id = doc.Id,
						type = doc.DocumentType,
						name = fileName,
						url = url
					});
				}

				return Json(new { success = true, documents = docList });
			}
			catch (Exception ex)
			{
				return Json(new { success = false, message = ex.Message });
			}
		}

		[HttpGet("EvaluationWizard/DownloadFile/{id}")]
		public async Task<IActionResult> DownloadFile(int id)
		{
			var download = await _downloadService.GetDownloadByIdAsync(id);
			if (download == null)
				return NotFound();

			if (download.UseDownloadUrl)
				return Redirect(download.DownloadUrl);

			var fileName = !string.IsNullOrEmpty(download.Filename)
				? download.Filename + download.Extension
				: $"{download.DownloadGuid}{download.Extension}";

			return File(download.DownloadBinary, download.ContentType ?? "application/octet-stream", fileName);
		}


		#endregion

	}
}
