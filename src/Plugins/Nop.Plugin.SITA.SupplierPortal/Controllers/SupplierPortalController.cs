using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;
using System.IO;
using System.IO;
using System.Linq;
using System.Linq;
using System.Threading.Tasks;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Core.Infrastructure;
using Nop.Data;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.SITA.SupplierPortal.Controllers
{
    [HttpsRequirement]
    [AutoValidateAntiforgeryToken]
    public class SupplierPortalController : BasePublicController
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IOrderService _orderService;
        private readonly IPermissionService _permissionService;
        private readonly ISupplierRFQService _supplierRFQService;
        private readonly IRFQQuestionnaireService _rfqQuestionnaireService;
        private readonly ISupplierService _supplierService;
        private readonly IWorkContext _workContext;
        private readonly ILogger _logger;
        private readonly IPreferentialGoalCacheService _preferentialGoalCacheService;
        private readonly IDownloadService _downloadService;
        private readonly IRepository<RFQSubmissionDocument> _rfqSubmissionDocumentRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;

        #endregion

        #region Ctor

        public SupplierPortalController(
            ICustomerService customerService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IOrderService orderService,
            IPermissionService permissionService,
            ISupplierRFQService rfqService,
            IRFQQuestionnaireService rfqQuestionnaireService,
            ISupplierService supplierService,
            IWorkContext workContext,
            ILogger logger,
            IPreferentialGoalCacheService preferentialGoalCacheService,
            IDownloadService downloadService,
            IRepository<RFQSubmissionDocument> rfqSubmissionDocumentRepository, IRepository<RFQSubmission> rfqSubmissionRepository)
        {
            _customerService = customerService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _orderService = orderService;
            _permissionService = permissionService;
            _supplierRFQService = rfqService;
            _rfqQuestionnaireService = rfqQuestionnaireService;
            _supplierService = supplierService;
            _workContext = workContext;
            _logger = logger;
            _preferentialGoalCacheService = preferentialGoalCacheService;
            _downloadService = downloadService;
            _rfqSubmissionDocumentRepository = rfqSubmissionDocumentRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
        }

        #endregion

        #region Methods

        [HttpGet]
        public virtual async Task<IActionResult> Index()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/Index.cshtml");
        }

        [HttpGet]
        public virtual async Task<IActionResult> NewlyPublishedRFQs()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Get newly published RFQs using the RFQ service
            var rfqs = await _supplierRFQService.GetNewlyPublishedRFQsAsync(pageSize: 20, supplierId: customer.Id);

            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/NewlyPublishedRFQs.cshtml", rfqs);
        }

        [HttpGet]
        public virtual async Task<IActionResult> RFQDetails(int id)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Get RFQ details
            var rfq = await _supplierRFQService.GetRFQByIdAsync(id, customer.Id);
            if (rfq == null)
                return NotFound();

            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/RFQDetails.cshtml", rfq);
        }

        [HttpPost]
        public virtual async Task<IActionResult> AcknowledgeRFQ(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access for JSON response
            var validationResult = await ValidateSupplierAccessJsonAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Acknowledge the RFQ
            var result = await _supplierRFQService.AcknowledgeRFQAsync(rfqId, customer.Id);

            return Json(new { success = result });
        }

        [HttpGet]
        public virtual async Task<IActionResult> SubmitBid(int rfqId, int step = 1)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Get RFQ details
            var rfq = await _supplierRFQService.GetRFQByIdAsync(rfqId, customer.Id);
            if (rfq == null)
                return NotFound();

            // Create or get existing draft submission (without overwriting existing data)
            var model = new BidSubmissionWizardModel
            {
                RFQId = rfqId,
                SupplierId = customer.Id,
                RFQ = rfq,
                CurrentStep = step
            };

            var submissionId = await _supplierRFQService.GetOrCreateDraftSubmissionIdAsync(rfqId, customer.Id);

            var existingSubmission = (RFQSubmissionModel)null;
            try
            {
                // Get existing draft submission to check status and completion
                existingSubmission = await _supplierRFQService.GetDraftSubmissionAsync(rfqId, customer.Id);
                if (existingSubmission != null)
                {
                    // Update model with existing data
                    model.TotalQuotedPrice = existingSubmission.QuotedPrice;
                    model.DeliveryTimeframe = existingSubmission.DeliveryTimeframe;
                    model.ProposalNotes = existingSubmission.ProposalNotes;
                    model.AcceptTermsAndConditions = !string.IsNullOrEmpty(existingSubmission.Terms);

                    // Update model with special conditions data
                    model.AcceptAllSpecialConditions = existingSubmission.AcceptAllSpecialConditions;
                    model.NonAcceptedConditions = existingSubmission.NonAcceptedConditions ?? string.Empty;
                    model.AlternativeSolution = existingSubmission.AlternativeSolution ?? string.Empty;
                    // Check if we need to redirect to appropriate step based on progress
                    if (existingSubmission.Status == SubmissionStatus.Draft)
                    {
                        // For draft submissions, allow access to any step
                        // Step validation could be added here in the future
                    }
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading submission data: {ex.Message}", ex);
                // Continue with empty model if we can't load existing data
            }

            // Ensure step is valid (1-7)
            if (step < 1 || step > 7)
                step = 1;

            model.CurrentStep = step;
            // Load questionnaire data for Step 1 (Disclosure)
            if (step == 1)
            {
                await _supplierRFQService.LoadQuestionnaireDataAsync(model, submissionId);
                ViewBag.SubmissionId = submissionId;
                // Debug logging
                await _logger.InformationAsync($"SubmitBid Step 1 - RFQ ID: {rfqId}, Submission ID: {submissionId}, Questionnaire ID: {model.QuestionnaireId}");
            }

            // Load clauses questionnaire data for Step 2 (Clauses)
            if (step == 2)
            {
                await _supplierRFQService.LoadClausesQuestionnaireDataAsync(model, submissionId);
                ViewBag.SubmissionId = submissionId;

                // Debug logging
                await _logger.InformationAsync($"SubmitBid Step 2 - RFQ ID: {rfqId}, Submission ID: {submissionId}, Clauses Questionnaire ID: {model.ClausesQuestionnaireId}");
            }

            // Populate order items for all steps (they're needed for step 2+ to maintain pricing data)
            if (rfq.OrderItems != null)
            {
                foreach (var orderItem in rfq.OrderItems)
                {
                    model.OrderItems.Add(new BidOrderItemModel
                    {
                        OrderItemId = orderItem.Id,
                        ProductId = orderItem.ProductId,
                        ProductName = orderItem.ProductName,
                        ProductSku = orderItem.ProductSku,
                        Quantity = orderItem.Quantity,
                        Specifications = orderItem.ProductSpecifications
                    });
                }

                // Load saved pricing from draft submission if exists
                if (existingSubmission != null)
                {
                    await _supplierRFQService.LoadSavedPricingAsync(model, submissionId);
                }
            }

            // Load saved documents for Step 5 (Documents) - also set ViewBag.SubmissionId for all steps
            ViewBag.SubmissionId = submissionId;
            if (step == 5)
            {
                try
                {
                    var documents = await _supplierRFQService.GetSubmissionDocumentsAsync(submissionId);
                    ViewBag.ExistingDocuments = documents;
                }
                catch (Exception ex)
                {
                    await _logger.ErrorAsync($"Error loading documents: {ex.Message}", ex);
                    ViewBag.ExistingDocuments = new List<RFQSubmissionDocumentModel>();
                }
            }
            else
            {
                ViewBag.ExistingDocuments = new List<RFQSubmissionDocumentModel>();
            }
            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/SubmitBidWizard.cshtml", model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> PendingSubmissions()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Get acknowledged RFQs (pending submissions)
            var acknowledgedRFQs = await _supplierRFQService.GetAcknowledgedRFQsBySupplierAsync(customer.Id);

            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/PendingSubmissions.cshtml", acknowledgedRFQs);
        }

        [HttpGet]
        public virtual async Task<IActionResult> SubmittedBids()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            // Get submitted bids by supplier
            var submittedBids = await _supplierRFQService.GetSubmittedBidsWithRFQDataAsync(customer.Id);

            return View("~/Plugins/SITA.SupplierPortal/Views/SupplierPortal/SubmittedBids.cshtml", submittedBids);
        }

        [HttpPost]
        public virtual async Task<IActionResult> SubmitBidWizard(BidSubmissionWizardModel model, string submitButton)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access
            var validationResult = await ValidateSupplierAccessAsync(customer);
            if (validationResult != null)
                return validationResult;

            try
            {
                int submissionId;
                // Get or create draft submission
                var buttonType = submitButton?.ToLower();

                if (buttonType == "next")
                {
                    submissionId = await _supplierRFQService.CreateOrUpdateDraftAsync(model);
                }
                else
                {
                    submissionId = await _supplierRFQService.GetOrCreateDraftSubmissionIdAsync(model.RFQId, customer.Id);
                }

                // Handle navigation
                switch (buttonType)
                {
                    case "previous":
                        if (model.CurrentStep > 1)
                        {
                            model.CurrentStep--;
                            // Update submission status based on the step we're going back to
                            await _supplierRFQService.CompleteWizardStepAsync(submissionId, model.CurrentStep);
                        }
                        break;
                    case "next":
                        if (model.CurrentStep < 7)
                        {
                            Console.WriteLine($"DEBUG: Moving to next step from {model.CurrentStep}");
                            // Complete current step and move to next
                            await _supplierRFQService.CompleteWizardStepAsync(submissionId, model.CurrentStep);
                            model.CurrentStep++;
                        }
                        break;
                    case "submit":
                        // Final submission logic
                        if (model.CurrentStep == 7 && model.AcceptTermsAndConditions)
                        {
                            // Complete all steps and mark as submitted
                            await _supplierRFQService.CompleteWizardStepAsync(submissionId, 7);

                            // Convert to RFQSubmissionModel and submit
                            var submission = new RFQSubmissionModel
                            {
                                RFQId = model.RFQId,
                                SupplierId = model.SupplierId,
                                QuotedPrice = model.TotalQuotedPrice,
                                DeliveryTimeframe = model.DeliveryTimeframe,
                                ProposalNotes = model.ProposalNotes,
                                Terms = model.AcceptTermsAndConditions.ToString(),
                                SubmissionDate = DateTime.UtcNow,
                                Status = SubmissionStatus.Submitted,
                                IsDraft = false,
                                SupportingDocuments = string.Join(";", model.SupportingDocuments),
                                // Include special conditions fields
                                AcceptAllSpecialConditions = model.AcceptAllSpecialConditions,
                                NonAcceptedConditions = model.NonAcceptedConditions ?? string.Empty,
                                AlternativeSolution = model.AlternativeSolution ?? string.Empty
                            };

                            var result = await _supplierRFQService.SubmitRFQBidAsync(submission);

                            // if (result)
                            // {
                            // Update status to submitted
                            await _supplierRFQService.UpdateSubmissionStatusAsync(submissionId, SubmissionStatusConstants.Submitted);
                            _notificationService.SuccessNotification("Your bid has been submitted successfully!");
                            return RedirectToAction("Index"); // Redirect to SupplierPortal instead of RFQDetails
                            // }
                            // else
                            // {
                            //     _notificationService.ErrorNotification("Failed to submit bid. Please try again.");
                            // }
                        }
                        else if (model.CurrentStep == 7 && !model.AcceptTermsAndConditions)
                        {
                            _notificationService.ErrorNotification("You must accept the terms and conditions to submit your bid.");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in SubmitBidWizard: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while processing your request. Please try again.");
            }

            // Redirect to the same wizard with updated step
            return RedirectToAction("SubmitBid", new { rfqId = model.RFQId, step = model.CurrentStep });
        }

        /// <summary>
        /// AJAX endpoint to save questionnaire response in real-time
        /// DEPRECATED: Use RFQQuestionnaireController.SaveResponse instead
        /// </summary>
        [HttpPost]
        [Obsolete("This method is deprecated. Use RFQQuestionnaireController.SaveResponse instead.")]
        public async Task<IActionResult> SaveQuestionnaireResponse([FromBody] SaveQuestionnaireResponseRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Get the question to obtain the questionnaire ID
                var question = await _rfqQuestionnaireService.GetRFQQuestionByIdAsync(request.QuestionId);
                if (question == null)
                {
                    return Json(new { success = false, message = "Question not found" });
                }

                // Convert request to RFQQuestionResponse
                var questionResponse = new RFQQuestionResponse
                {
                    RFQQuestionnaireId = question.RFQQuestionnaireId,
                    RFQQuestionId = request.QuestionId,
                    ContextType = request.ContextType,
                    ContextId = int.Parse(request.ContextId),
                    ResponseValue = request.ResponseValue,
                    RespondedOnUtc = DateTime.UtcNow,
                    RespondedByCustomerId = customer.Id
                };

                await _rfqQuestionnaireService.SaveResponseAsync(questionResponse);

                return Json(new { success = true, message = "Response saved successfully" });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving questionnaire response: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to save response" });
            }
        }

        /// <summary>
        /// AJAX endpoint to validate questionnaire responses
        /// DEPRECATED: Use RFQQuestionnaireController.ValidateQuestionnaire instead
        /// </summary>
        [HttpPost]
        [Obsolete("This method is deprecated. Use RFQQuestionnaireController.ValidateQuestionnaire instead.")]
        public virtual async Task<IActionResult> ValidateQuestionnaireResponses(int submissionId, int questionnaireId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access for JSON response
            var validationResult = await ValidateSupplierAccessJsonAsync(customer);
            if (validationResult != null)
                return validationResult;

            try
            {
                var questionnaire = await _rfqQuestionnaireService.GetRFQQuestionnaireByIdAsync(questionnaireId);
                var responses = await _rfqQuestionnaireService.GetResponsesAsync("RFQSubmission", submissionId);

                var errors = new List<string>();

                // Validate required questions have responses
                var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaireId);
                foreach (var question in questions.Where(q => q.IsRequired))
                {
                    var response = responses.FirstOrDefault(r => r.RFQQuestionId == question.Id);
                    if (response == null || string.IsNullOrWhiteSpace(response.ResponseValue))
                    {
                        errors.Add($"Question '{question.QuestionText}' is required");
                    }
                }

                return Json(new
                {
                    success = errors.Count == 0,
                    errors = errors
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating questionnaire responses: {ex.Message}", ex);
                return Json(new { success = false, message = "Validation failed" });
            }
        }

        #endregion

        #region Document Upload Methods

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadBidDocument(IFormFile File, string DocumentType, int RFQId)
        {
            if (File == null || File.Length == 0)
                return Json(new { success = false, message = "No file selected or file is empty." });

            // Only allow PDF files
            var allowedExtensions = new[] { ".pdf" };
            var extension = Path.GetExtension(File.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return Json(new { success = false, message = "Only PDF files are allowed." });

            // Validate file size (10MB)
            const long maxFileSize = 10 * 1024 * 1024;
            if (File.Length > maxFileSize)
                return Json(new { success = false, message = "File exceeds the 10MB limit." });

            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Find or create submission
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == RFQId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                {
                    submission = new RFQSubmission
                    {
                        RFQId = RFQId,
                        SupplierId = currentCustomer.Id,
                        SubmissionStatus = SubmissionStatusConstants.Draft,
                        CreatedOnUtc = DateTime.UtcNow,
                        LastModifiedOnUtc = DateTime.UtcNow,
                        IsDraft = true,
                        BidReference = $"DRAFT-{Guid.NewGuid():N}".Substring(0, 20),
                        CurrencyCode = "ZAR"
                    };
                    await _rfqSubmissionRepository.InsertAsync(submission);
                }

                // Prevent duplicate document upload
                var existingDoc = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == DocumentType);

                if (existingDoc != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"You have already uploaded a document of type '{DocumentType}' for this RFQ."
                    });
                }

                // Convert file to byte[]
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await File.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Save download
                var download = new Download
                {
                    DownloadGuid = Guid.NewGuid(),
                    UseDownloadUrl = false,
                    DownloadBinary = fileBytes,
                    ContentType = File.ContentType,
                    Filename = Path.GetFileNameWithoutExtension(File.FileName),
                    Extension = extension,
                    IsNew = true
                };
                await _downloadService.InsertDownloadAsync(download);

                // Save RFQSubmissionDocument
                var rfqDocument = new RFQSubmissionDocument
                {
                    RFQSubmissionId = submission.Id,
                    DownloadId = download.Id,
                    DocumentType = DocumentType,
                    DocumentCategory = "Supporting",
                    IsRequired = false,
                    DisplayOrder = 0,
                    Description = $"Uploaded by {currentCustomer.Email}",
                    UploadedOnUtc = DateTime.UtcNow
                };
                await _rfqSubmissionDocumentRepository.InsertAsync(rfqDocument);

                submission.LastModifiedOnUtc = DateTime.UtcNow;
                await _rfqSubmissionRepository.UpdateAsync(submission);

                return Json(new
                {
                    success = true,
                    message = "File uploaded successfully.",
                    documentId = rfqDocument.Id,
                    downloadId = download.Id,
                    rfqSubmissionId = submission.Id
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("UploadBidDocument failed", ex);
                return Json(new { success = false, message = $"Upload failed: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentBidDocuments(int rfqId)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                if (currentCustomer == null)
                    return Json(new { success = false, message = "You must be logged in to view your submissions." });

                // Find the supplier’s submission for this RFQ
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                    return Json(new { success = true, data = new List<object>() });

                // Retrieve all bid documents for this submission
                var docs = await _rfqSubmissionDocumentRepository.Table
                    .Where(d => d.RFQSubmissionId == submission.Id &&
                                !d.DocumentType.StartsWith("SBD")) // Exclude SBD forms
                    .ToListAsync();

                // Filter by supplier ownership
                var supplierEmail = currentCustomer.Email?.Trim().ToLowerInvariant();
                var supplierDocs = docs
                    .Where(d => d.Description != null &&
                                d.Description.Trim().ToLowerInvariant().Contains(supplierEmail))
                    .ToList();

                if (!supplierDocs.Any())
                    return Json(new { success = true, data = new List<object>() });

                // Build lightweight JSON response
                var result = supplierDocs.Select(d => new
                {
                    documentId = d.Id,
                    documentType = d.DocumentType,
                    fileName = d.Download?.Filename ?? d.Description ?? $"{d.DocumentType}.pdf"
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("GetCurrentBidDocuments failed", ex);
                return Json(new { success = false, message = "Error retrieving documents." });
            }
        }
        [HttpPost]
        public async Task<IActionResult> RemoveCurrentBidDocument(int rfqId, string documentType)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Get the draft submission for this RFQ and supplier
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id && x.IsDraft);

                if (submission == null)
                    return Json(new { success = false, message = "Draft submission not found." });

                // Get the uploaded document for this type
                var rfqDocument = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == documentType);

                if (rfqDocument == null)
                    return Json(new { success = false, message = "Document not found." });

                // Delete associated download
                var download = await _downloadService.GetDownloadByIdAsync(rfqDocument.DownloadId);
                if (download != null)
                    await _downloadService.DeleteDownloadAsync(download);

                // Delete the document
                await _rfqSubmissionDocumentRepository.DeleteAsync(rfqDocument);

                return Json(new { success = true, message = "Document removed successfully." });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("RemoveCurrentBidDocument failed", ex);
                return Json(new { success = false, message = $"Remove failed: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentForPreview(int rfqId, string documentType)
        {
            if (string.IsNullOrEmpty(documentType))
                return BadRequest("Document type is required.");

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (currentCustomer == null)
                return Unauthorized();

            var submission = await _rfqSubmissionRepository.Table
                .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id);
            if (submission == null)
                return NotFound("Submission not found.");

            var rfqDocument = await _rfqSubmissionDocumentRepository.Table
                .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == documentType);
            if (rfqDocument == null)
                return NotFound("Document not found.");

            var download = await _downloadService.GetDownloadByIdAsync(rfqDocument.DownloadId);
            if (download == null || download.DownloadBinary == null)
                return NotFound("File not found.");

            return Json(new
            {
                FileName = download.Filename,
                MimeType = GetMimeType(download.Filename),
                Base64Content = Convert.ToBase64String(download.DownloadBinary)
            });
        }

        private string GetMimeType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            return ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };
        }


        [HttpGet]
        public virtual async Task<IActionResult> GetBidDocuments(int submissionId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access for JSON response
            var validationResult = await ValidateSupplierAccessJsonAsync(customer);
            if (validationResult != null)
                return validationResult;

            try
            {
                var documents = await _supplierRFQService.GetSubmissionDocumentsAsync(submissionId);

                return Json(new
                {
                    success = true,
                    documents = documents.Select(d => new
                    {
                        id = d.Id,
                        fileName = d.FileName,
                        documentType = d.DocumentType,
                        fileSize = d.FileSize,
                        uploadedOn = d.UploadedOnUtc,
                        description = d.Description
                    })
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting bid documents: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to load documents" });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> DeleteBidDocument(int documentId, int submissionId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Validate supplier access for JSON response
            var validationResult = await ValidateSupplierAccessJsonAsync(customer);
            if (validationResult != null)
                return validationResult;

            try
            {
                var result = await _supplierRFQService.DeleteSubmissionDocumentAsync(documentId, submissionId);
                return Json(new
                {
                    success = result,
                    message = result ? "Document deleted successfully" : "Failed to delete document"
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error deleting bid document: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to delete document" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadSbdForm(IFormFile SbdFile, string SbdFormName, int RFQId)
        {
            if (SbdFile == null || SbdFile.Length == 0)
                return Json(new { success = false, message = "No file selected or file is empty." });

            // Validate file type
            var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
            var extension = Path.GetExtension(SbdFile.FileName).ToLowerInvariant();
            if (Array.IndexOf(allowedExtensions, extension) < 0)
                return Json(new { success = false, message = "Unsupported file format." });

            // Validate file size (10MB limit)
            const long maxFileSize = 10 * 1024 * 1024;
            if (SbdFile.Length > maxFileSize)
                return Json(new { success = false, message = "File exceeds the 10MB limit." });

            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Find or create submission
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == RFQId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                {
                    submission = new RFQSubmission
                    {
                        RFQId = RFQId,
                        SupplierId = currentCustomer.Id,
                        SubmissionStatus = SubmissionStatusConstants.Draft,
                        CreatedOnUtc = DateTime.UtcNow,
                        LastModifiedOnUtc = DateTime.UtcNow,
                        IsDraft = true,
                        BidReference = $"DRAFT-{Guid.NewGuid():N}".Substring(0, 20),
                        CurrencyCode = "ZAR"
                    };
                    await _rfqSubmissionRepository.InsertAsync(submission);
                }

                // Prevent duplicate SBD upload
                var existingDoc = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == SbdFormName);

                if (existingDoc != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"You have already uploaded the SBD form '{SbdFormName}' for this RFQ."
                    });
                }

                // Convert file to byte[]
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await SbdFile.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Save download
                var download = new Download
                {
                    DownloadGuid = Guid.NewGuid(),
                    UseDownloadUrl = false,
                    DownloadBinary = fileBytes,
                    ContentType = SbdFile.ContentType,
                    Filename = Path.GetFileNameWithoutExtension(SbdFile.FileName),
                    Extension = extension,
                    IsNew = true
                };
                await _downloadService.InsertDownloadAsync(download);

                // Save RFQSubmissionDocument
                var rfqDocument = new RFQSubmissionDocument
                {
                    RFQSubmissionId = submission.Id,
                    DownloadId = download.Id,
                    DocumentType = SbdFormName,
                    DocumentCategory = "Supporting",
                    IsRequired = false,
                    DisplayOrder = 0,
                    Description = $"Uploaded by {currentCustomer.Email}",
                    UploadedOnUtc = DateTime.UtcNow
                };
                await _rfqSubmissionDocumentRepository.InsertAsync(rfqDocument);

                submission.LastModifiedOnUtc = DateTime.UtcNow;
                await _rfqSubmissionRepository.UpdateAsync(submission);

                return Json(new
                {
                    success = true,
                    message = "File uploaded successfully.",
                    documentId = rfqDocument.Id,
                    downloadId = download.Id,
                    rfqSubmissionId = submission.Id
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("UploadSbdForm failed", ex);
                return Json(new { success = false, message = $"Upload failed: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentSbdDocuments(int rfqId)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                if (currentCustomer == null)
                    return Json(new { success = false, message = "You must be logged in to view your submissions." });

                // Find the supplier’s submission for this RFQ
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                    return Json(new { success = true, data = new List<object>() });

                // Retrieve all SBD documents for this submission
                var docs = await _rfqSubmissionDocumentRepository.Table
                    .Where(d => d.RFQSubmissionId == submission.Id && d.DocumentType.StartsWith("SBD"))
                    .ToListAsync();

                // Filter further by email match in description (if you want to double-check ownership)
                var supplierEmail = currentCustomer.Email?.Trim().ToLowerInvariant();
                var supplierDocs = docs
                    .Where(d => d.Description != null &&
                                d.Description.Trim().ToLowerInvariant().Contains(supplierEmail))
                    .ToList();

                if (!supplierDocs.Any())
                    return Json(new { success = true, data = new List<object>() });

                // Build lightweight JSON response
                var result = supplierDocs.Select(d => new
                {
                    documentId = d.Id,
                    name = d.DocumentType,
                    fileName = d.Download?.Filename ?? d.Description ?? $"{d.DocumentType}.pdf"
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("GetCurrentSbdDocuments failed", ex);
                return Json(new { success = false, message = "Error retrieving documents." });
            }
        }




        [HttpPost]
        public async Task<IActionResult> RemoveSbdForm(int rfqId, string sbdFormName)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Get the draft submission for this RFQ and supplier
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id && x.IsDraft);

                if (submission == null)
                    return Json(new { success = false, message = "Draft submission not found." });

                // Get the uploaded document for this form
                var rfqDocument = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == sbdFormName);

                if (rfqDocument == null)
                    return Json(new { success = false, message = "Document not found." });

                // Delete associated download
                var download = await _downloadService.GetDownloadByIdAsync(rfqDocument.DownloadId);
                if (download != null)
                    await _downloadService.DeleteDownloadAsync(download);

                // Delete the document
                await _rfqSubmissionDocumentRepository.DeleteAsync(rfqDocument);

                return Json(new { success = true, message = "Document removed successfully." });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("RemoveSbdForm failed", ex);
                return Json(new { success = false, message = $"Remove failed: {ex.Message}" });
            }
        }

        // Plugins\Nop.Plugin.SITA.SupplierPortal\Controllers\SupplierPortalController.cs
        [HttpGet]
        public async Task<IActionResult> DocumentPreview(int rfqId, string documentType)
        {
            if (string.IsNullOrEmpty(documentType))
                return BadRequest("Document type is required.");

            var currentCustomer = await _workContext.GetCurrentCustomerAsync();
            if (currentCustomer == null)
                return Unauthorized();

            // Find the supplier’s submission for this RFQ
            var submission = await _rfqSubmissionRepository.Table
                .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id);

            if (submission == null)
                return NotFound("Submission not found.");

            // Find the document for this submission and type
            var rfqDocument = await _rfqSubmissionDocumentRepository.Table
                .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == documentType);

            if (rfqDocument == null)
                return NotFound("Document not found.");

            // Get the file from the download service
            var download = await _downloadService.GetDownloadByIdAsync(rfqDocument.DownloadId);
            if (download == null || download.DownloadBinary == null)
                return NotFound("File not found.");

            var fileName = string.IsNullOrWhiteSpace(download.Filename)
                ? $"{documentType}{download.Extension}"
                : $"{download.Filename}{download.Extension}";

            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            var mimeType = ext switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                _ => "application/octet-stream"
            };

            // For PDF, show inline; for others, force download
            var disposition = ext == ".pdf" ? "inline" : "attachment";
            Response.Headers["Content-Disposition"] = $"{disposition}; filename=\"{fileName}\"";

            return File(download.DownloadBinary, mimeType);
        }


        #endregion

        #region Private Methods

        /// <summary>
        /// Validates that the current user is logged in and is a supplier
        /// </summary>
        /// <param name="customer">The current customer</param>
        /// <returns>IActionResult if validation fails, null if validation passes</returns>
        private async Task<IActionResult> ValidateSupplierAccessAsync(Customer customer)
        {
            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // Check if user is a supplier
            if (!await _supplierService.IsCustomerSupplierAsync(customer))
            {
                _notificationService.ErrorNotification(await _localizationService.GetResourceAsync("SupplierPortal.AccessDenied"));
                return RedirectToRoute("Homepage");
            }

            return null; // Validation passed
        }

        /// <summary>
        /// Validates that the current user is logged in and is a supplier for JSON endpoints
        /// </summary>
        /// <param name="customer">The current customer</param>
        /// <returns>JsonResult if validation fails, null if validation passes</returns>
        private async Task<JsonResult> ValidateSupplierAccessJsonAsync(Customer customer)
        {
            // Check if user is logged in and is a supplier
            if (await _customerService.IsGuestAsync(customer) || !await _supplierService.IsCustomerSupplierAsync(customer))
            {
                return Json(new { success = false, message = "Access denied" });
            }

            return null; // Validation passed
        }

        #endregion

        #region Preferential Goals API Methods

        /// <summary>
        /// Save preferential goal claims for a bid submission
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SavePreferentialGoalClaims([FromBody] SavePreferentialGoalClaimsRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var validationResult = await ValidateSupplierAccessJsonAsync(customer);
                if (validationResult != null)
                    return validationResult;

                // Get the supplier's draft submission ID for this RFQ
                var submissionId = await _supplierRFQService.GetOrCreateDraftSubmissionIdAsync(request.RfqId, customer.Id);

                await _supplierRFQService.SavePreferentialGoalClaimsAsync(submissionId, request.Claims.Select(gc => new PreferentialGoalClaimModel
                {
                    PreferentialGoalId = gc.PreferentialGoalId,
                    ClaimedPoints = gc.ClaimedPoints
                }).ToList());

                // Clear cache for this submission (Phase 2 Enhancement)
                await _preferentialGoalCacheService.ClearOrderPreferentialGoalsCacheAsync(request.RfqId);

                return Json(new { success = true, message = "Preferential goal claims saved successfully" });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving preferential goal claims for RFQ {request.RfqId}", ex);
                return Json(new { success = false, message = "An error occurred while saving preferential goal claims" });
            }
        }

        /// <summary>
        /// Get preferential goal claims for a bid submission
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPreferentialGoalClaims(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var validationResult = await ValidateSupplierAccessJsonAsync(customer);
                if (validationResult != null)
                    return validationResult;

                // Get the supplier's draft submission ID for this RFQ
                var submissionId = await _supplierRFQService.GetOrCreateDraftSubmissionIdAsync(rfqId, customer.Id);
                var claims = await _supplierRFQService.GetPreferentialGoalClaimsAsync(submissionId);

                return Json(new { success = true, data = claims });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting preferential goal claims for RFQ {rfqId}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving preferential goal claims" });
            }
        }

        /// <summary>
        /// Get enriched preferential goal claims with metadata for a bid submission (Phase 2 Enhancement)
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEnrichedPreferentialGoalClaims(int rfqId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var validationResult = await ValidateSupplierAccessJsonAsync(customer);
                if (validationResult != null)
                    return validationResult;

                // Get the supplier's draft submission ID for this RFQ
                var submissionId = await _supplierRFQService.GetOrCreateDraftSubmissionIdAsync(rfqId, customer.Id);

                // Use the cache service for enriched data
                var enrichedClaims = await _preferentialGoalCacheService.GetEnrichedPreferentialGoalResponsesAsync(submissionId);

                return Json(new { success = true, data = enrichedClaims });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting enriched preferential goal claims for RFQ {rfqId}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving enriched preferential goal claims" });
            }
        }

        /// <summary>
        /// Upload evidence file for a preferential goal claim
        /// </summary>
        /// <returns></returns>
        //[HttpPost]
        //public async Task<IActionResult> UploadPreferentialGoalEvidence(int rfqId, int preferentialGoalId)
        //{
        //    try
        //    {
        //        var customer = await _workContext.GetCurrentCustomerAsync();
        //        var validationResult = await ValidateSupplierAccessJsonAsync(customer);
        //        if (validationResult != null)
        //            return validationResult;

        //        var file = Request.Form.Files.FirstOrDefault();
        //        if (file == null || file.Length == 0)
        //        {
        //            return Json(new { success = false, message = "No file provided" });
        //        }

        //        // Check file size (limit to 10MB)
        //        const int maxFileSize = 10 * 1024 * 1024;
        //        if (file.Length > maxFileSize)
        //        {
        //            return Json(new { success = false, message = "File size exceeds 10MB limit" });
        //        }

        //        // Check file extension
        //        var allowedExtensions = new[] { ".pdf", ".doc", ".docx", ".jpg", ".jpeg", ".png" };
        //        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        //        if (!allowedExtensions.Contains(fileExtension))
        //        {
        //            return Json(new { success = false, message = "File type not allowed. Please upload PDF, DOC, DOCX, JPG, JPEG, or PNG files." });
        //        }

        //        var downloadId = await _supplierRFQService.SavePreferentialGoalEvidenceAsync(rfqId, preferentialGoalId, file);

        //        return Json(new
        //        {
        //            success = true,
        //            message = "Evidence file uploaded successfully",
        //            downloadId = downloadId
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.ErrorAsync($"Error uploading evidence for preferential goal {preferentialGoalId} in RFQ {rfqId}", ex);
        //        return Json(new { success = false, message = "An error occurred while uploading the evidence file" });
        //    }
        //}

        //Plugins\Nop.Plugin.SITA.SupplierPortal\Controllers\SupplierPortalController.cs

        [HttpPost]
        public async Task<IActionResult> UploadPreferentialGoalEvidence(IFormFile EvidenceFile, int PreferentialGoalId, int RFQId)
        {
            if (EvidenceFile == null || EvidenceFile.Length == 0)
                return Json(new { success = false, message = "No file selected or file is empty." });

            // Only allow PDF files
            var allowedExtensions = new[] { ".pdf" };
            var extension = Path.GetExtension(EvidenceFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return Json(new { success = false, message = "Only PDF files are allowed for evidence upload." });

            // Validate file size (10MB limit)
            const long maxFileSize = 10 * 1024 * 1024;
            if (EvidenceFile.Length > maxFileSize)
                return Json(new { success = false, message = "File exceeds the 10MB limit." });

            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Find or create submission
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == RFQId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                {
                    submission = new RFQSubmission
                    {
                        RFQId = RFQId,
                        SupplierId = currentCustomer.Id,
                        SubmissionStatus = SubmissionStatusConstants.Draft,
                        CreatedOnUtc = DateTime.UtcNow,
                        LastModifiedOnUtc = DateTime.UtcNow,
                        IsDraft = true,
                        BidReference = $"DRAFT-{Guid.NewGuid():N}".Substring(0, 20),
                        CurrencyCode = "ZAR"
                    };
                    await _rfqSubmissionRepository.InsertAsync(submission);
                }

                // Prevent duplicate evidence upload for this goal
                var existingDoc = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == $"PrefGoal_{PreferentialGoalId}");

                if (existingDoc != null)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"You have already uploaded evidence for this preferential goal."
                    });
                }

                // Convert file to byte[]
                byte[] fileBytes;
                using (var memoryStream = new MemoryStream())
                {
                    await EvidenceFile.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }

                // Save download
                var download = new Download
                {
                    DownloadGuid = Guid.NewGuid(),
                    UseDownloadUrl = false,
                    DownloadBinary = fileBytes,
                    ContentType = EvidenceFile.ContentType,
                    Filename = Path.GetFileNameWithoutExtension(EvidenceFile.FileName),
                    Extension = extension,
                    IsNew = true
                };
                await _downloadService.InsertDownloadAsync(download);

                // Save RFQSubmissionDocument
                var rfqDocument = new RFQSubmissionDocument
                {
                    RFQSubmissionId = submission.Id,
                    DownloadId = download.Id,
                    DocumentType = $"PrefGoal_{PreferentialGoalId}",
                    DocumentCategory = "Evidence",
                    IsRequired = false,
                    DisplayOrder = 0,
                    Description = $"Uploaded by {currentCustomer.Email}",
                    UploadedOnUtc = DateTime.UtcNow
                };
                await _rfqSubmissionDocumentRepository.InsertAsync(rfqDocument);

                submission.LastModifiedOnUtc = DateTime.UtcNow;
                await _rfqSubmissionRepository.UpdateAsync(submission);

                return Json(new
                {
                    success = true,
                    message = "Evidence file uploaded successfully.",
                    documentId = rfqDocument.Id,
                    downloadId = download.Id,
                    rfqSubmissionId = submission.Id
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("UploadPreferentialGoalEvidence failed", ex);
                return Json(new { success = false, message = $"Upload failed: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCurrentPreferentialGoalDocuments(int rfqId)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                if (currentCustomer == null)
                    return Json(new { success = false, message = "You must be logged in to view your submissions." });

                // Find the supplier’s submission for this RFQ
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id);

                if (submission == null)
                    return Json(new { success = true, data = new List<object>() });

                // Retrieve all documents for this submission that are evidence for preferential goals
                // Assuming DocumentType starts with "PrefGoal_" or similar, or you can filter by DocumentCategory if set
                var docs = await _rfqSubmissionDocumentRepository.Table
                    .Where(d => d.RFQSubmissionId == submission.Id && d.DocumentType.StartsWith("PrefGoal"))
                    .ToListAsync();

                // Filter by supplier ownership
                var supplierEmail = currentCustomer.Email?.Trim().ToLowerInvariant();
                var supplierDocs = docs
                    .Where(d => d.Description != null &&
                                d.Description.Trim().ToLowerInvariant().Contains(supplierEmail))
                    .ToList();

                if (!supplierDocs.Any())
                    return Json(new { success = true, data = new List<object>() });

                // Build lightweight JSON response
                var result = supplierDocs.Select(d => new
                {
                    documentId = d.Id,
                    preferentialGoalId = ExtractPreferentialGoalId(d.DocumentType), // Helper to extract goal id from DocumentType
                    fileName = d.Download?.Filename ?? d.Description ?? $"{d.DocumentType}.pdf",
                    fileUrl = Url.Action("DocumentPreview", "SupplierPortal", new { rfqId = rfqId, documentType = d.DocumentType })
                }).ToList();

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("GetCurrentPreferentialGoalDocuments failed", ex);
                return Json(new { success = false, message = "Error retrieving documents." });
            }
        }

        //Plugins\Nop.Plugin.SITA.SupplierPortal\Controllers\SupplierPortalController.cs

        [HttpPost]
        public async Task<IActionResult> RemovePreferentialGoalEvidence(int rfqId, int preferentialGoalId)
        {
            try
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                // Get the draft submission for this RFQ and supplier
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(x => x.RFQId == rfqId && x.SupplierId == currentCustomer.Id && x.IsDraft);

                if (submission == null)
                    return Json(new { success = false, message = "Draft submission not found." });

                // Get the uploaded evidence document for this preferential goal
                var documentType = $"PrefGoal_{preferentialGoalId}";
                var rfqDocument = await _rfqSubmissionDocumentRepository.Table
                    .FirstOrDefaultAsync(d => d.RFQSubmissionId == submission.Id && d.DocumentType == documentType);

                if (rfqDocument == null)
                    return Json(new { success = false, message = "Evidence document not found." });

                // Delete associated download
                var download = await _downloadService.GetDownloadByIdAsync(rfqDocument.DownloadId);
                if (download != null)
                    await _downloadService.DeleteDownloadAsync(download);

                // Delete the document
                await _rfqSubmissionDocumentRepository.DeleteAsync(rfqDocument);

                return Json(new { success = true, message = "Evidence document removed successfully." });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync("RemovePreferentialGoalEvidence failed", ex);
                return Json(new { success = false, message = $"Remove failed: {ex.Message}" });
            }
        }

        // Helper method to extract PreferentialGoalId from DocumentType string, e.g. "PrefGoal_123"
        private int ExtractPreferentialGoalId(string documentType)
        {
            if (string.IsNullOrEmpty(documentType))
                return 0;
            var parts = documentType.Split('_');
            if (parts.Length == 2 && int.TryParse(parts[1], out var id))
                return id;
            return 0;
        }

        #endregion
    }

    /// <summary>
    /// Request model for saving preferential goal claims
    /// </summary>
    public class SavePreferentialGoalClaimsRequest
    {
        public int RfqId { get; set; }
        public List<GoalClaimRequest> Claims { get; set; } = new List<GoalClaimRequest>();
    }

    /// <summary>
    /// Goal claim request model
    /// </summary>
    public class GoalClaimRequest
    {
        public int PreferentialGoalId { get; set; }
        public int ClaimedPoints { get; set; }
    }

    /// <summary>
    /// Request model for saving questionnaire responses
    /// </summary>
    public class SaveQuestionnaireResponseRequest
    {
        /// <summary>
        /// Gets or sets the question ID
        /// </summary>
        public int QuestionId { get; set; }

        /// <summary>
        /// Gets or sets the context type (e.g., "RFQSubmission")
        /// </summary>
        public string ContextType { get; set; }

        /// <summary>
        /// Gets or sets the context ID (as string, will be parsed to int)
        /// </summary>
        public string ContextId { get; set; }

        /// <summary>
        /// Gets or sets the response value
        /// </summary>
        public string ResponseValue { get; set; }
    }
}
