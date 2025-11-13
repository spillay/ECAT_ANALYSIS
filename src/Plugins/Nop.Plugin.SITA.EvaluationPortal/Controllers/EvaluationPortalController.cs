using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Vendors;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Plugin.SITA.EvaluationPortal.Services.CSD;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.SITA.EvaluationPortal.Controllers
{
    [HttpsRequirement]
    [AutoValidateAntiforgeryToken]
    public class EvaluationPortalController : BasePublicController
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly IWorkContext _workContext;
        private readonly IBidPreEvaluationService _bidPreEvaluationService;
        private readonly IBidEvaluationService _bidEvaluationService;
        private readonly IRFQEvaluationService _rfqEvaluationService;
        private readonly ICompositeViewEngine _viewEngine;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<BidEvaluation> _bidEvaluationRepository;
        private readonly IRepository<RFQEvaluation> _rfqEvaluationRepository;
        private readonly IEvaluationReportPdfService _evaluationReportPdfService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDownloadService _downloadService;
        private readonly ICsdIntegrationService _csdIntegrationService;
        private readonly IEvaluationMessageService _evaluationMessageService;
        private readonly IRepository<EvaluationMessage> _evaluationMessageRepository;
        private readonly IRepository<RFQQuestionnaire> _rfqQuestionnaireRepository;
        private readonly IRepository<RFQQuestion> _rfqQuestionRepository;
        private readonly IRepository<RFQQuestionResponse> _rfqQuestionResponseRepository;
        private readonly IScreeningReportPdfService _screeningReportPdfService;
        private readonly IEvaluationReportExcelService _excelService;
        private readonly IScreeningReportExcelService _screeningReportExcelService;
        private readonly ILogger _logger;
        private readonly IRfqService _rfqService;
        private readonly IOrderService _orderService;
        private readonly IEvaluationReportCsvService _csvService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly IRepository<Vendor> _vendorRepository;
        private readonly IRfqCancellationPdfService _rfqCancellationPdfService;
        private readonly IRFQCancellationEmailService _rfqCancellationEmailService;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<CustomerCustomerRoleMapping> _customerRoleMappingRepository;
        private readonly IRepository<CustomerRole> _customerRoleRepository;
        private readonly IRepository<RFQNotification> _notificationRepository;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly ISupplierEvaluationService _supplierEvaluationService;



        #endregion

        #region Ctor

        public EvaluationPortalController(
            ICustomerService customerService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            IWorkContext workContext,
            IBidPreEvaluationService bidPreEvaluationService,
            IBidEvaluationService bidEvaluationService,
            IRFQEvaluationService rfqEvaluationService,
            ICompositeViewEngine viewEngine,
            IRepository<SitaRFQ> sitaRfqRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository,
            IRepository<BidEvaluation> bidEvaluationRepository,
            IRepository<RFQEvaluation> rfqEvaluationRepository,
            IEvaluationReportPdfService evaluationReportPdfService,
            IWebHostEnvironment webHostEnvironment,
            IDownloadService downloadService,
            ICsdIntegrationService csdIntegrationService,
            IEvaluationMessageService evaluationMessageService,
            IRepository<EvaluationMessage> evaluationMessageRepository,
            IRepository<RFQQuestionnaire> rfqQuestionnaireRepository,
            IRepository<RFQQuestion> rfqQuestionRepository,
            IRepository<RFQQuestionResponse> rfqQuestionResponseRepository,
            IScreeningReportPdfService screeningReportPdfService,
            IEvaluationReportExcelService excelService,
            IScreeningReportExcelService screeningReportExcel,
            ILogger logger,
            IRfqService rfqService, IOrderService orderService, IEvaluationReportCsvService csvService,
            IGenericAttributeService genericAttributeService,
            IRepository<GenericAttribute> genericAttributeRepository,
            IRepository<Vendor> vendorRepository,
            IRfqCancellationPdfService rfqCancellationPdfService, IRFQCancellationEmailService rfqCancellationEmailService,
             IRepository<RFQNotification> notificationRepository,
            IRepository<Customer> customerRepository,
            IRepository<CustomerCustomerRoleMapping> customerRoleMappingRepository,
            IRepository<CustomerRole> customerRoleRepository,
            IStateProvinceService stateProvinceService,
            ISupplierEvaluationService supplierEvaluationService
            )
        {
            _customerService = customerService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _workContext = workContext;
            _bidPreEvaluationService = bidPreEvaluationService;
            _bidEvaluationService = bidEvaluationService;
            _rfqEvaluationService = rfqEvaluationService;
            _viewEngine = viewEngine;
            _sitaRfqRepository = sitaRfqRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _bidEvaluationRepository = bidEvaluationRepository;
            _rfqEvaluationRepository = rfqEvaluationRepository;
            _evaluationReportPdfService = evaluationReportPdfService;
            _webHostEnvironment = webHostEnvironment;
            _downloadService = downloadService;
            _csdIntegrationService = csdIntegrationService;
            _evaluationMessageService = evaluationMessageService;
            _evaluationMessageRepository = evaluationMessageRepository;
            _rfqQuestionnaireRepository = rfqQuestionnaireRepository;
            _rfqQuestionRepository = rfqQuestionRepository;
            _rfqQuestionResponseRepository = rfqQuestionResponseRepository;
            _screeningReportPdfService = screeningReportPdfService;
            _excelService = excelService;
            _screeningReportExcelService = screeningReportExcel;
            _logger = logger;
            _rfqService = rfqService;
            _orderService = orderService;
            _csvService = csvService;
            _genericAttributeService = genericAttributeService;
            _genericAttributeRepository = genericAttributeRepository;
            _vendorRepository = vendorRepository;
            _rfqCancellationPdfService = rfqCancellationPdfService;
            _rfqCancellationEmailService = rfqCancellationEmailService;
            _notificationRepository = notificationRepository;
            _customerRepository = customerRepository;
            _customerRoleMappingRepository = customerRoleMappingRepository;
            _customerRoleRepository = customerRoleRepository;
            _stateProvinceService = stateProvinceService;
            _supplierEvaluationService = supplierEvaluationService;
        }

        #endregion

        #region Methods

        [HttpGet]
        public virtual async Task<IActionResult> Index()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/Index.cshtml");
        }

        [HttpGet]
        public virtual async Task<IActionResult> ScreeningReport()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Get real screening report data
            var model = await _rfqEvaluationService.GetAllRFQsWithSubmissionsAsync();

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/ScreeningReport.cshtml", model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> ReviewSubmissions(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Pass the RFQ ID to the view via ViewBag for now
            ViewBag.RfqId = rfqId;

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/ReviewSubmissions.cshtml");
        }

        [HttpGet]
        public virtual async Task<IActionResult> Evaluation()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            try
            {
                // Load real RFQ data using the updated service
                var evaluationData = await _rfqEvaluationService.GetPendingEvaluationDataAsync();

                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/Evaluation.cshtml", evaluationData);
            }
            catch (Exception ex)
            {
                // Log error and show notification
                _notificationService.ErrorNotification("An error occurred while loading evaluation data: " + ex.Message);

                // Return empty model to prevent view errors
                var emptyModel = new PendingEvaluationModel();
                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/Evaluation.cshtml", emptyModel);
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> AcknowledgeReceipt(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);
                if (rfq == null)
                    return Json(new { success = false, message = "RFQ not found" });

                rfq.IsEvaluationAcknowledged = true;
                // Optionally set who acknowledged (using current customer id) - keep simple for now
                rfq.EvaluatedBy = customer.Id;

                await _sitaRfqRepository.UpdateAsync(rfq);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to acknowledge receipt: " + ex.Message });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> AwardRfQ(int rfqId, decimal? awardAmount, DateTime? awardDate, IFormFile awardLetter)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);
                if (rfq == null)
                    return Json(new { success = false, message = "RFQ not found" });

                if (rfq.RecommendedBidSubmissionId <= 0)
                    return Json(new { success = false, message = "No recommended submission available to award." });

                var submission = await _rfqSubmissionRepository.GetByIdAsync(rfq.RecommendedBidSubmissionId);
                if (submission == null)
                    return Json(new { success = false, message = "Recommended submission not found" });

                // Mark as awarded and persist supplier/metadata
                rfq.IsAwarded = true;
                // Use provided awardDate if present, otherwise use now
                rfq.AwardedOnUtc = awardDate ?? DateTime.UtcNow;
                rfq.AwardedToSupplierId = submission.SupplierId;
                rfq.AwardedBy = customer.Id;
                rfq.IsEvaluationAcknowledged = true; // ensure acknowledged

                // persist award amount if supplied
                if (awardAmount.HasValue)
                    rfq.AwardAmount = awardAmount.Value;

                // handle uploaded award letter using Nop DownloadService if provided
                int? awardLetterDownloadId = null;
                if (awardLetter != null && awardLetter.Length > 0 && _downloadService != null)
                {
                    try
                    {
                        var bytes = await _downloadService.GetDownloadBitsAsync(awardLetter);
                        var download = new Nop.Core.Domain.Media.Download
                        {
                            DownloadGuid = Guid.NewGuid(),
                            UseDownloadUrl = false,
                            DownloadBinary = bytes,
                            ContentType = awardLetter.ContentType ?? "application/octet-stream",
                            Filename = Path.GetFileNameWithoutExtension(awardLetter.FileName),
                            Extension = Path.GetExtension(awardLetter.FileName)?.ToLowerInvariant(),
                            IsNew = true
                        };

                        await _downloadService.InsertDownloadAsync(download);
                        awardLetterDownloadId = download.Id;
                        rfq.AwardLetterDownloadId = awardLetterDownloadId;
                    }
                    catch
                    {
                        // swallow download/service errors - don't block awarding
                    }
                }

                await _sitaRfqRepository.UpdateAsync(rfq);

                // Optionally send a success notification (AJAX callers will handle UI)
                return Json(new { success = true, awardLetterDownloadId = awardLetterDownloadId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to award RFQ: " + ex.Message });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> RejectRfQ(int rfqId, string reason)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            if (string.IsNullOrWhiteSpace(reason))
                return Json(new { success = false, message = "A rejection reason is required." });

            try
            {
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);
                if (rfq == null)
                    return Json(new { success = false, message = "RFQ not found" });

                // Mark as not awarded and persist reason
                rfq.IsAwarded = false;
                rfq.NotAwardedReason = reason.Trim();
                rfq.AwardedBy = customer.Id;
                rfq.AwardedOnUtc = DateTime.UtcNow;

                await _sitaRfqRepository.UpdateAsync(rfq);

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to reject RFQ: " + ex.Message });
            }
        }

        /// <summary>
        /// Filter pending awards via AJAX
        /// </summary>
        /// <param name="filterCriteria">Filter criteria</param>
        /// <returns>Filtered pending awards HTML</returns>
        [HttpPost]
        public virtual async Task<IActionResult> PendingAwardsFilter(ReportsFilterModel filterCriteria)
        {
            var model = new PendingAwardsModel
            {
                FilterCriteria = filterCriteria ?? new ReportsFilterModel()
            };

            // For now, reuse GetEvaluationReportsAsync and later adjust selection to only pending awards
            var allReports = await GetEvaluationReportsAsync(filterCriteria);
            model.Awards = allReports;
            model.TotalItems = model.Awards.Count;

            try
            {
                var html = await RenderViewToStringAsync("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/_PendingAwardsTable.cshtml", model);
                return Json(new { success = true, html = html, totalCount = model.TotalItems });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error filtering pending awards: " + ex.Message });
            }
        }

        [HttpGet]
        public virtual async Task<IActionResult> PendingEvaluation(PendingEvaluationFilterModel filterCriteria = null)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            try
            {
                // Load real RFQ data
                var pendingEvaluationData = await _rfqEvaluationService.GetPendingEvaluationDataAsync(filterCriteria);

                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/PendingEvaluation.cshtml", pendingEvaluationData);
            }
            catch (Exception ex)
            {
                // Log error and show notification
                _notificationService.ErrorNotification("An error occurred while loading pending evaluations: " + ex.Message);

                // Return empty model to prevent view errors
                var emptyModel = new PendingEvaluationModel();
                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/PendingEvaluation.cshtml", emptyModel);
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> PendingEvaluationFilter(PendingEvaluationFilterModel filterCriteria)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Json(new { success = false, message = "Authentication required" });
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                return Json(new { success = false, message = "Access denied" });
            }

            try
            {
                // Load filtered RFQ data
                var filteredData = await _rfqEvaluationService.GetPendingEvaluationDataAsync(filterCriteria);

                // Return partial view for AJAX updates
                var html = await RenderViewToStringAsync("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/_PendingEvaluationList.cshtml", filteredData);

                return Json(new
                {
                    success = true,
                    html = html,
                    totalCount = filteredData.SummaryStatistics.TotalRFQs,
                    urgentCount = filteredData.SummaryStatistics.UrgentRFQs
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Filter operation failed: " + ex.Message });
            }
        }

        [HttpGet]
        public virtual async Task<IActionResult> GetDepartmentOptions()
        {
            try
            {
                // Get unique departments from pending RFQs
                var departments = await _rfqEvaluationService.GetAvailableDepartmentsAsync();

                var options = departments.Select(d => new { value = d, text = d }).ToList();
                options.Insert(0, new { value = "", text = "All Departments" });

                return Json(new { success = true, options = options });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Failed to load departments: " + ex.Message });
            }
        }

        [HttpGet]
        public virtual async Task<IActionResult> EvaluationInProgress()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Get in-progress evaluation data
            var model = await _rfqEvaluationService.GetInProgressEvaluationDataAsync();

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluationInProgress.cshtml", model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> CompletedEvaluation()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Get completed evaluation data from database
            var model = await _rfqEvaluationService.GetCompletedEvaluationDataAsync();

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/CompletedEvaluation.cshtml", model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> EvaluateBids(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // TODO: Implement proper role-based access control for evaluators
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // TODO: Replace with real RFQ and bid data loading
            var model = await PrepareBidEvaluationListModel(rfqId, customer.Id);

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluateBids.cshtml", model);
        }

        // NOTE: This method was removed as we're implementing manual wizard-based evaluation
        // The old automatic pre-evaluation functionality is preserved in EvaluateBids_AutoPreEval_Backup.cshtml
        // TODO: Implement manual evaluation stage endpoints for:
        // - StartAdministrativeEvaluation
        // - StartTechnicalEvaluation  
        // - StartContractVerification
        // - StartPricingCalculation

        [HttpPost]
        public virtual async Task<IActionResult> StartAdministrativeEvaluation(int rfqId)
        {
            Console.WriteLine("StartAdministrativeEvaluation");
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                // Check if CSD service is available
                if (_csdIntegrationService == null)
                {
                    return Json(new { success = false, message = "CSD Integration service not available" });
                }

                // todo: remove after RFQId/OrderId harmonization
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);

                // Get RFQ submissions for this RFQ
                var submissions = _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfq.OrderId)
                    .ToList();

                if (!submissions.Any())
                {
                    return Json(new { success = false, message = $"No submissions found for RFQ #{rfqId}" });
                }

                var evaluationResults = new List<object>();

                // Perform administrative evaluation for each submission
                foreach (var submission in submissions)
                {
                    try
                    {
                        var supplier = await _customerService.GetCustomerByIdAsync(submission.SupplierId);
                        var supplierName = supplier?.Company ?? $"Supplier #{submission.SupplierId}";

                        // Get supplier's MAAA number from custom attributes or use a test number
                        // TODO: Replace with actual MAAA number retrieval from supplier profile
                        var maaaNumber = "MAAA0000263"; // Using the test number for now

                        // Get comprehensive supplier evaluation from CSD
                        var csdEvaluation = await _csdIntegrationService.GetSupplierEvaluationDetailsAsync(maaaNumber);

                        if (csdEvaluation != null)
                        {
                            // Perform administrative compliance checks
                            var adminChecks = new List<string>();
                            var adminPassed = true;

                            // 1. CSD Registration and Active Status
                            if (!csdEvaluation.IsRegistered || !csdEvaluation.IsActive)
                            {
                                adminChecks.Add("❌ Not registered or inactive in CSD");
                                adminPassed = false;
                            }
                            else
                            {
                                adminChecks.Add("✅ CSD registration verified and active");
                            }

                            // 2. Tax Compliance
                            if (!csdEvaluation.IsTaxCompliant)
                            {
                                adminChecks.Add($"❌ Tax clearance invalid: {csdEvaluation.TaxComplianceStatus}");
                                adminPassed = false;
                            }
                            else
                            {
                                var expiryInfo = csdEvaluation.TaxClearanceExpiryDate?.ToString("yyyy-MM-dd") ?? "No expiry date";
                                adminChecks.Add($"✅ Tax compliant: {csdEvaluation.TaxComplianceStatus} (Expires: {expiryInfo})");
                            }

                            // 3. Business Status
                            if (csdEvaluation.BusinessStatus?.ToLowerInvariant() != "in business")
                            {
                                adminChecks.Add($"❌ Business status concern: {csdEvaluation.BusinessStatus}");
                                adminPassed = false;
                            }
                            else
                            {
                                adminChecks.Add($"✅ Business status: {csdEvaluation.BusinessStatus}");
                            }

                            // 4. Restricted Status
                            if (csdEvaluation.IsRestricted)
                            {
                                adminChecks.Add("❌ Supplier is restricted/blacklisted");
                                adminPassed = false;
                            }
                            else
                            {
                                adminChecks.Add("✅ No restrictions or blacklisting");
                            }

                            // 5. Banking Details
                            if (!csdEvaluation.HasValidBankAccount)
                            {
                                adminChecks.Add("⚠️ No valid bank account on file");
                                // Note: This might be a warning rather than a failure depending on requirements
                            }
                            else
                            {
                                adminChecks.Add("✅ Valid bank account verified");
                            }

                            evaluationResults.Add(new
                            {
                                submissionId = submission.Id,
                                supplierName = supplierName,
                                maaaNumber = maaaNumber,
                                legalName = csdEvaluation.LegalName,
                                csdRegistered = csdEvaluation.IsRegistered,
                                isActive = csdEvaluation.IsActive,
                                taxCompliant = csdEvaluation.IsTaxCompliant,
                                taxStatus = csdEvaluation.TaxComplianceStatus,
                                businessStatus = csdEvaluation.BusinessStatus,
                                isRestricted = csdEvaluation.IsRestricted,
                                hasValidBankAccount = csdEvaluation.HasValidBankAccount,
                                adminPassed = adminPassed,
                                status = adminPassed ? "Passed" : "Failed",
                                checks = adminChecks,
                                reason = adminPassed ?
                                    "All administrative requirements met" :
                                    "One or more administrative requirements not met",
                                lastVerified = csdEvaluation.LastVerificationDate?.ToString("yyyy-MM-dd HH:mm") ?? "Unknown",
                                dataRetrieved = csdEvaluation.DataRetrievedDate.ToString("yyyy-MM-dd HH:mm")
                            });
                        }
                        else
                        {
                            evaluationResults.Add(new
                            {
                                submissionId = submission.Id,
                                supplierName = supplierName,
                                maaaNumber = maaaNumber,
                                legalName = "Unknown",
                                csdRegistered = false,
                                isActive = false,
                                taxCompliant = false,
                                taxStatus = "Unknown",
                                businessStatus = "Unknown",
                                isRestricted = true, // Fail safe - assume restricted if no data
                                hasValidBankAccount = false,
                                adminPassed = false,
                                status = "Failed",
                                checks = new List<string> { "❌ Could not retrieve supplier data from CSD" },
                                reason = "CSD lookup failed - supplier may not be registered",
                                lastVerified = "N/A",
                                dataRetrieved = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                            });
                        }
                    }
                    catch (Exception submissionEx)
                    {
                        evaluationResults.Add(new
                        {
                            submissionId = submission.Id,
                            supplierName = $"Supplier #{submission.SupplierId}",
                            maaaNumber = "N/A",
                            legalName = "Unknown",
                            csdRegistered = false,
                            isActive = false,
                            taxCompliant = false,
                            taxStatus = "Error",
                            businessStatus = "Error",
                            isRestricted = true,
                            hasValidBankAccount = false,
                            adminPassed = false,
                            status = "Error",
                            checks = new List<string> { $"❌ System error during evaluation" },
                            reason = $"Error during evaluation: {submissionEx.Message}",
                            lastVerified = "N/A",
                            dataRetrieved = DateTime.Now.ToString("yyyy-MM-dd HH:mm")
                        });
                    }
                }

                var passedCount = evaluationResults.Count(r => ((dynamic)r).status == "Passed");
                var failedCount = evaluationResults.Count(r => ((dynamic)r).status == "Failed");
                var errorCount = evaluationResults.Count(r => ((dynamic)r).status == "Error");
                var totalCount = evaluationResults.Count;

                // Save evaluation results to database
                await SaveAdministrativeEvaluationResults(rfqId, evaluationResults, customer.Id);

                // Generate detailed summary message
                var summaryMessage = new StringBuilder();
                summaryMessage.AppendLine($"Administrative evaluation completed for {totalCount} submissions:");
                summaryMessage.AppendLine($"✅ Passed: {passedCount}");
                summaryMessage.AppendLine($"❌ Failed: {failedCount}");
                if (errorCount > 0)
                    summaryMessage.AppendLine($"⚠️ Errors: {errorCount}");

                return Json(new
                {
                    success = true,
                    message = summaryMessage.ToString().Trim(),
                    results = evaluationResults,
                    summary = new
                    {
                        total = totalCount,
                        passed = passedCount,
                        failed = failedCount,
                        errors = errorCount,
                        passRate = totalCount > 0 ? Math.Round((double)passedCount / totalCount * 100, 1) : 0
                    },
                    evaluationDetails = new
                    {
                        evaluationType = "Administrative Responsiveness",
                        evaluationDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        rfqId = rfqId,
                        evaluatedBy = (await _workContext.GetCurrentCustomerAsync())?.Email ?? "System"
                    }
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Administrative evaluation failed: {ex.Message}", stackTrace = ex.StackTrace });
            }
        }

        /// <summary>
        /// Save administrative evaluation results to database
        /// </summary>
        private async Task SaveAdministrativeEvaluationResults(int rfqId, List<object> evaluationResults, int evaluatorId)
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
                            TaxComplianceStatus = result.taxStatus,
                            HasValidBeeCertificate = false, // Will be populated from CSD data later
                            IsRestricted = result.isRestricted,
                            HasValidBankAccount = result.hasValidBankAccount,
                            AdministrativeEvaluationDate = currentDateTime,
                            AdminFailureReasons = adminPassed ? null : result.reason?.ToString()
                        };
                        await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                    }
                    else
                    {
                        // Update existing evaluation
                        bidEvaluation.EvaluationStatus = adminPassed ? EvaluationStatus.Qualified : EvaluationStatus.Disqualified;
                        bidEvaluation.UpdatedOnUtc = currentDateTime;
                        bidEvaluation.CsdEvaluationResults = csdResultsJson;
                        bidEvaluation.IsCsdRegistered = result.csdRegistered;
                        bidEvaluation.IsTaxCompliant = result.taxCompliant;
                        bidEvaluation.TaxComplianceStatus = result.taxStatus;
                        bidEvaluation.IsRestricted = result.isRestricted;
                        bidEvaluation.HasValidBankAccount = result.hasValidBankAccount;
                        bidEvaluation.AdministrativeEvaluationDate = currentDateTime;
                        bidEvaluation.AdminFailureReasons = adminPassed ? null : result.reason?.ToString();
                        await _bidEvaluationRepository.UpdateAsync(bidEvaluation);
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
                Console.WriteLine($"Error saving evaluation results: {ex.Message}");
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> StartTechnicalEvaluation(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                // TODO: Implement real technical evaluation logic
                // This should assess technical specifications and compliance
                // For now, return mock success response
                return Json(new { success = true, message = "Technical evaluation completed successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Technical evaluation failed: " + ex.Message });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> StartContractVerification(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                // TODO: Implement real contract verification logic
                // This should verify special contract conditions and terms
                // For now, return mock success response
                return Json(new { success = true, message = "Contract verification completed successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Contract verification failed: " + ex.Message });
            }
        }

        [HttpPost]
        public virtual async Task<IActionResult> StartPricingCalculation(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            if (await _customerService.IsGuestAsync(customer))
                return Json(new { success = false, message = "Authentication required" });

            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "Access denied" });

            try
            {
                // Get all qualified bid evaluations for this RFQ
                var rfqEvaluationDetails = await _rfqEvaluationService.GetRFQEvaluationDetailsAsync(
                    await _rfqEvaluationService.GetRFQByIdAsync(rfqId));

                if (rfqEvaluationDetails?.Submissions == null || !rfqEvaluationDetails.Submissions.Any())
                    return Json(new { success = false, message = "No qualified bids found for pricing calculation" });

                // Get only qualified submissions that passed special conditions
                var qualifiedSubmissions = rfqEvaluationDetails.Submissions
                    .Where(s => s.IsQualified)
                    .ToList();

                if (!qualifiedSubmissions.Any())
                    return Json(new { success = false, message = "No qualified bids found for pricing calculation" });

                // Find the lowest bid amount (Pmin)
                var lowestBidAmount = qualifiedSubmissions.Min(s => s.TotalAmount);

                // Calculate pricing scores using the formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
                var bidCalculations = new List<(int SubmissionId, decimal BidAmount, int PricingScore)>();

                foreach (var submission in qualifiedSubmissions)
                {
                    // Formula: Ps = 80 * (1 - (Pt - Pmin) / Pmin)
                    // Where: Ps = Points scored, Pt = Price of tender under consideration, Pmin = Price of lowest acceptable tender
                    decimal priceDifference = submission.TotalAmount - lowestBidAmount;
                    decimal priceRatio = lowestBidAmount > 0 ? priceDifference / lowestBidAmount : 0;
                    decimal pricingScore = 80 * (1 - priceRatio);

                    // Ensure score is not negative and round to integer
                    int finalPricingScore = Math.Max(0, (int)Math.Round(pricingScore));

                    bidCalculations.Add((submission.SubmissionId, submission.TotalAmount, finalPricingScore));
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

                    var bidEvaluation = await _bidEvaluationRepository.Table
                        .FirstOrDefaultAsync(be => be.BidSubmissionId == bidCalc.SubmissionId);

                    if (bidEvaluation != null)
                    {
                        bidEvaluation.PricingScore = bidCalc.PricingScore;
                        bidEvaluation.Rank = i + 1; // Rank starts from 1
                        bidEvaluation.PricingEvaluationDate = DateTime.UtcNow;
                        bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                        await _bidEvaluationRepository.UpdateAsync(bidEvaluation);
                    }
                }

                return Json(new
                {
                    success = true,
                    message = $"Pricing calculation completed for {rankedBids.Count} bids. Lowest bid: {lowestBidAmount:C2}",
                    calculatedBids = rankedBids.Count
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Pricing calculation failed: " + ex.Message });
            }
        }

        [HttpGet]
        public virtual async Task<IActionResult> ViewDisqualificationReasons(int bidId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Get disqualification details
            var disqualificationModel = await _bidPreEvaluationService.GetDisqualificationReasonsAsync(bidId);

            if (disqualificationModel == null)
            {
                _notificationService.ErrorNotification("Bid not found or not disqualified");
                return RedirectToAction("Index");
            }

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/DisqualificationReasons.cshtml", disqualificationModel);
        }

        [HttpGet]
        public virtual async Task<IActionResult> ScreeningReportDetail(int rfqId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Get real screening report detail data
            var model = await _rfqEvaluationService.GetScreeningReportDetailAsync(rfqId);

            if (!model.RfqFound)
            {
                _notificationService.ErrorNotification("RFQ not found");
                return RedirectToAction("ScreeningReport");
            }

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/ScreeningReportDetail.cshtml", model);
        }

        [HttpGet]
        public virtual async Task<IActionResult> BidEvaluationWizard(int rfqId, int bidId, int step = 1)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // For now, just check if user is registered - you can add specific role checks later
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Check if bid is qualified for evaluation
            var isQualified = await _bidPreEvaluationService.IsBidQualifiedAsync(bidId);
            if (!isQualified)
            {
                _notificationService.ErrorNotification("This bid has been disqualified and cannot be evaluated.");
                return RedirectToAction("EvaluateBids", new { rfqId });
            }

            // Create the wizard model with sample data (now simplified to 2 steps)
            var model = new BidEvaluationWizardModel
            {
                RFQId = rfqId,
                BidId = bidId,
                CurrentStep = Math.Max(1, Math.Min(2, step)), // Ensure step is between 1-2
                EvaluatorId = customer.Id,
                RFQTitle = GetSampleRFQTitle(rfqId),
                SupplierName = GetSampleSupplierName(bidId),
                BidReference = GetSampleBidReference(bidId),
                BidAmount = GetSampleBidAmount(bidId),
                EvaluationStatus = "In Progress"
            };

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/BidEvaluationWizard.cshtml", model);
        }

        /// <summary>
        /// Get evaluation status details for a bid to display in popup
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetBidStatusDetails(int bidId)
        {
            try
            {
                // Get bid evaluation details
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidId);

                if (bidEvaluation == null)
                {
                    return Json(new { success = false, message = "No evaluation found for this bid." });
                }

                // Get supplier details for the bid
                var bidSubmission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(rs => rs.Id == bidId);

                string supplierName = "Unknown Supplier";
                if (bidSubmission != null)
                {
                    // Try to get supplier name from customer service
                    var supplier = await _customerService.GetCustomerByIdAsync(bidSubmission.SupplierId);
                    if (supplier != null)
                    {
                        supplierName = supplier.Username ?? supplier.Email ?? $"Supplier {bidSubmission.SupplierId}";
                    }
                    else
                    {
                        supplierName = $"Supplier {bidSubmission.SupplierId}";
                    }
                }

                // Prepare evaluation details
                var evaluationDetails = new
                {
                    supplierName = supplierName,
                    evaluationStatus = bidEvaluation.EvaluationStatus.ToString(),
                    statusClass = GetStatusClass(bidEvaluation.EvaluationStatus),
                    evaluationDate = bidEvaluation.AdministrativeEvaluationDate?.ToString("dd MMM yyyy HH:mm") ?? "Not evaluated",
                    administrativeResults = PrepareAdministrativeResults(bidEvaluation)
                };

                return Json(new { success = true, evaluation = evaluationDetails });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error loading evaluation details: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get CSS status class for evaluation status
        /// </summary>
        private string GetStatusClass(EvaluationStatus status)
        {
            return status switch
            {
                EvaluationStatus.Qualified => "status-completed",
                EvaluationStatus.Disqualified => "status-disqualified",
                EvaluationStatus.InProgress => "status-in-progress",
                _ => "status-awaiting-evaluation"
            };
        }

        /// <summary>
        /// Prepare administrative evaluation results for display
        /// </summary>
        private object PrepareAdministrativeResults(BidEvaluation bidEvaluation)
        {
            if (bidEvaluation.AdministrativeEvaluationDate == null)
                return null;

            return new
            {
                isCsdRegistered = bidEvaluation.IsCsdRegistered ?? false,
                isTaxCompliant = bidEvaluation.IsTaxCompliant ?? false,
                taxComplianceStatus = bidEvaluation.TaxComplianceStatus ?? "Unknown",
                hasValidBankAccount = bidEvaluation.HasValidBankAccount ?? false,
                isRestricted = bidEvaluation.IsRestricted ?? false,
                failureReasons = bidEvaluation.AdminFailureReasons
            };
        }

        [HttpPost]
        public virtual async Task<IActionResult> BidEvaluationWizard(BidEvaluationWizardModel model, string submitButton)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // Handle navigation
            switch (submitButton?.ToLower())
            {
                case "previous":
                    if (model.CurrentStep > 1)
                        model.CurrentStep--;
                    break;

                case "next":
                    if (model.CurrentStep < 2)
                        model.CurrentStep++;
                    break;

                case "submit":
                    // Save SBD evaluation data
                    await SaveSBDEvaluationData(model);

                    // Final submission logic 
                    model.IsCompleted = true;
                    model.EvaluationStatus = "Completed";
                    _notificationService.SuccessNotification("SBD Forms evaluation completed successfully!");
                    return RedirectToAction("EvaluateBids", new { rfqId = model.RFQId });

                default:
                    break;
            }

            // Clear ModelState to prevent validation issues during navigation
            ModelState.Clear();

            // Re-populate sample data for the view
            model.RFQTitle = GetSampleRFQTitle(model.RFQId);
            model.SupplierName = GetSampleSupplierName(model.BidId);
            model.BidReference = GetSampleBidReference(model.BidId);
            model.BidAmount = GetSampleBidAmount(model.BidId);

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/BidEvaluationWizard.cshtml", model);
        }

        /// <summary>
        /// Prepare the bid evaluation list model
        /// </summary>
        protected virtual async Task<EvaluateBidsModel> PrepareBidEvaluationListModel(int rfqId, int customerId)
        {
            SitaRFQ rfq = await _rfqEvaluationService.GetRFQByIdAsync(rfqId);
            if (rfq == null)
            {
                // Return basic model with RFQ ID for debugging
                return new EvaluateBidsModel
                {
                    RFQId = rfqId,
                    RFQTitle = "RFQ Not Found",
                    RFQReference = $"RFQ-{rfqId}",
                    ClosingDate = DateTime.Now,
                    Department = "Unknown",
                    ProjectedBudget = 0,
                    TotalBids = 0,
                    QualifiedBids = 0,
                    DisqualifiedBids = 0
                };
            }

            if (rfq.Status == RfqStatus.PendingEvaluation)
                await _rfqEvaluationService.StartEvaluationAsync(rfq, customerId);

            var rfqDetails = await _rfqEvaluationService.GetRFQEvaluationDetailsAsync(rfq);

            if (rfqDetails == null)
            {
                return new EvaluateBidsModel
                {
                    RFQId = rfqId,
                    RFQTitle = "RFQ Details Not Available",
                    RFQReference = $"RFQ-{rfqId}",
                    ClosingDate = DateTime.Now,
                    Department = "Unknown",
                    ProjectedBudget = 0,
                    TotalBids = 0,
                    QualifiedBids = 0,
                    DisqualifiedBids = 0
                };
            }

            var model = new EvaluateBidsModel
            {
                RFQId = rfqDetails.RFQId,
                RFQTitle = rfqDetails.Title,
                RFQReference = rfqDetails.RFQNumber,
                ClosingDate = rfqDetails.ClosingDate,
                Department = rfqDetails.Department,
                ProjectedBudget = rfqDetails.ProjectedBudget
            };

            // Get RFQ evaluation data to determine current phase
            var rfqEvaluation = await _rfqEvaluationRepository.Table
                .FirstOrDefaultAsync(re => re.RFQId == rfqId);

            model.EvaluationPhase = rfqEvaluation?.EvaluationPhase != null ? (int)rfqEvaluation.EvaluationPhase : 0;

            // Check if we have submissions in the details
            if (rfqDetails.Submissions != null && rfqDetails.Submissions.Any())
            {
                // Load evaluation data for each submission
                foreach (var submission in rfqDetails.Submissions)
                {
                    // Only auto-evaluate clauses if we're already in evaluation mode 
                    // and past the administrative phase (not for fresh RFQs)
                    if (model.EvaluationPhase > 0 && rfqEvaluation?.AdminEvaluationCompleted != null)
                    {
                        await EvaluateClausesForSubmission(submission.SubmissionId);
                    }

                    // Get evaluation data for this submission
                    var bidEvaluation = await _bidEvaluationRepository.Table
                        .FirstOrDefaultAsync(be => be.BidSubmissionId == submission.SubmissionId);

                    string evaluationStatus = "Pending";
                    bool canStartEvaluation = false;
                    bool showViewReasons = false;
                    bool isQualified = true;
                    bool csdPassed = false;
                    bool clausesPassed = false;
                    int progressPercentage = 0;

                    if (bidEvaluation != null)
                    {
                        Console.WriteLine($"Debug EvaluationStatus: {bidEvaluation.EvaluationStatus} | {bidEvaluation.EvaluationStatusId}");
                        switch (bidEvaluation.EvaluationStatus)
                        {
                            case EvaluationStatus.Qualified:
                                evaluationStatus = "Qualified";
                                isQualified = true;
                                csdPassed = bidEvaluation.IsCsdRegistered ?? false;
                                progressPercentage = 100;
                                showViewReasons = false;
                                break;
                            case EvaluationStatus.Disqualified:
                                evaluationStatus = "Disqualified";
                                isQualified = false;
                                showViewReasons = true;
                                progressPercentage = 100;
                                break;
                            case EvaluationStatus.InProgress:
                                evaluationStatus = "In Progress";
                                progressPercentage = 50;
                                break;
                            default:
                                evaluationStatus = "Awaiting Evaluation";
                                break;
                        }
                    }

                    var bidItem = new BidEvaluationItemModel
                    {
                        BidId = submission.SubmissionId,
                        SupplierName = submission.SupplierName,
                        BidReference = submission.BidReference,
                        BidAmount = submission.TotalAmount,
                        SubmissionDate = submission.SubmissionDate,
                        EvaluationStatus = evaluationStatus,
                        ProgressPercentage = progressPercentage,
                        CanStartEvaluation = canStartEvaluation,
                        ShowViewReasons = showViewReasons,
                        IsQualified = isQualified,
                        CSDPassed = csdPassed,
                        ClausesPassed = clausesPassed,
                        // SBD Evaluation Status
                        SBDEvaluationCompleted = bidEvaluation?.IsSbdDeclarationsCorrect ?? false,
                        SBDEvaluationStatus = GetSBDEvaluationStatus(bidEvaluation),
                        IsSbdDeclarationsCorrect = bidEvaluation?.IsSbdDeclarationsCorrect,
                        // Clauses Evaluation Status  
                        ComplyWithClauses = bidEvaluation?.ComplyWithClauses,
                        // Special Conditions Status
                        AcceptAllSpecialConditions = submission.AcceptAllSpecialConditions,
                        NonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty,
                        AlternativeSolution = submission.AlternativeSolution ?? string.Empty,
                        SpecialConditionsAccepted = bidEvaluation?.SpecialConditionsAccepted,
                        SpecialConditionsStatus = GetSpecialConditionsStatus(bidEvaluation, submission.AcceptAllSpecialConditions),
                        // Pricing Information
                        PricingScore = bidEvaluation?.PricingScore ?? 0,
                        Rank = bidEvaluation?.Rank ?? 0
                    };

                    model.Bids.Add(bidItem);
                }
            }
            else
            {
                // DEBUGGING: Let's check if there are any submissions directly from the repository
                var allSubmissions = await _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfqId)
                    .ToListAsync();

                if (allSubmissions.Any())
                {
                    // Add submissions regardless of status for debugging
                    foreach (var submission in allSubmissions)
                    {
                        // Get supplier name
                        var supplier = await _customerService.GetCustomerByIdAsync(submission.SupplierId);

                        var bidItem = new BidEvaluationItemModel
                        {
                            BidId = submission.Id,
                            SupplierName = supplier?.Company ?? $"Supplier #{submission.SupplierId}",
                            BidReference = submission.BidReference ?? $"BID-{submission.Id}",
                            BidAmount = submission.TotalAmount,
                            SubmissionDate = submission.SubmittedOnUtc ?? submission.CreatedOnUtc,
                            EvaluationStatus = $"Awaiting Evaluation ({submission.SubmissionStatus})", // Show actual status for debugging
                            ProgressPercentage = 0,
                            CanStartEvaluation = false,
                            ShowViewReasons = false,
                            IsQualified = true,
                            CSDPassed = false,
                            ClausesPassed = false,
                            // SBD Evaluation Status (default for debugging)
                            SBDEvaluationCompleted = false,
                            SBDEvaluationStatus = "Pending",
                            // Special Conditions Status (from submission data)
                            AcceptAllSpecialConditions = submission.AcceptAllSpecialConditions,
                            NonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty,
                            AlternativeSolution = submission.AlternativeSolution ?? string.Empty,
                            SpecialConditionsAccepted = null, // No evaluation yet
                            SpecialConditionsStatus = submission.AcceptAllSpecialConditions ? "Accepted" : "Not Accepted"
                        };

                        model.Bids.Add(bidItem);
                    }
                }
            }

            model.TotalBids = model.Bids.Count;
            // TODO: These will be calculated after manual evaluation stages are completed
            model.QualifiedBids = 0;
            model.DisqualifiedBids = 0;
            model.AllQualifiedBidsEvaluated = false;

            return model;
        }

        /// <summary>
        /// Save SBD evaluation data to the database
        /// </summary>
        protected virtual async Task SaveSBDEvaluationData(BidEvaluationWizardModel model)
        {
            try
            {
                // Get or create bid evaluation record
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == model.BidId);

                if (bidEvaluation == null)
                {
                    // Create new evaluation record
                    bidEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = model.BidId,
                        EvaluatorId = model.EvaluatorId,
                        CreatedOnUtc = DateTime.UtcNow
                    };

                    await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                }

                // Update SBD declarations field
                bidEvaluation.IsSbdDeclarationsCorrect = model.SBDDocumentsVerified;
                bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                // If rejected, send message to supplier
                if (!model.SBDDocumentsVerified && !string.IsNullOrEmpty(model.SBDRejectionMessage))
                {
                    await SendSBDRejectionMessage(model.BidId, model.SBDRejectionMessage);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the entire process
                // In a real implementation, you'd use ILogger
                System.Diagnostics.Debug.WriteLine($"Error saving SBD evaluation data: {ex.Message}");
            }
        }

        /// <summary>
        /// Send SBD rejection message to supplier
        /// </summary>
        protected virtual async Task SendSBDRejectionMessage(int bidId, string rejectionMessage)
        {
            try
            {
                // Get bid submission to find supplier
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(s => s.Id == bidId);

                if (submission == null)
                    return;

                var evaluator = await _workContext.GetCurrentCustomerAsync();

                // Send message using EvaluationMessageService
                await _evaluationMessageService.SendEvaluatorMessageAsync(
                    bidSubmissionId: bidId,
                    evaluatorId: evaluator.Id,
                    supplierId: submission.SupplierId,
                    subject: "SBD Documents Require Correction",
                    messageBody: rejectionMessage,
                    messageType: EvaluationMessageType.SBDRejection,
                    isUrgent: true
                );
            }
            catch (Exception ex)
            {
                // Log error but don't fail the entire process
                System.Diagnostics.Debug.WriteLine($"Error sending SBD rejection message: {ex.Message}");
            }
        }

        /// <summary>
        /// Get SBD evaluation status based on bid evaluation data
        /// </summary>
        protected virtual string GetSBDEvaluationStatus(BidEvaluation bidEvaluation)
        {
            if (bidEvaluation == null)
                return "Pending";

            // Check if SBD evaluation has been completed
            if (bidEvaluation.TechnicalEvaluationDate.HasValue)
            {
                // SBD evaluation has been completed
                return bidEvaluation.IsSbdDeclarationsCorrect ? "Approved" : "Rejected";
            }
            else
            {
                // SBD evaluation is still pending
                return "Pending";
            }
        }

        /// <summary>
        /// Get special conditions evaluation status based on bid evaluation data
        /// </summary>
        protected virtual string GetSpecialConditionsStatus(BidEvaluation bidEvaluation, bool supplierAccepted)
        {
            if (bidEvaluation == null)
            {
                return supplierAccepted ? "Accepted" : "Not Accepted";
            }

            // Check if contract verification has been completed
            if (bidEvaluation.ContractVerificationDate.HasValue)
            {
                // Contract verification has been completed by evaluator
                return bidEvaluation.SpecialConditionsAccepted == true ? "Accepted" : "Rejected";
            }
            else
            {
                // Show supplier's initial response
                return supplierAccepted ? "Accepted" : "Not Accepted";
            }
        }

        /// <summary>
        /// Get sample RFQ title for demo purposes
        /// </summary>
        protected virtual string GetSampleRFQTitle(int rfqId)
        {
            return rfqId switch
            {
                1 => "Office Supplies and Stationery - Annual Contract",
                2 => "IT Support and Maintenance Services",
                3 => "Cleaning and Facility Management Services",
                _ => $"Sample RFQ {rfqId} - General Procurement"
            };
        }

        /// <summary>
        /// Get sample bids data for demo purposes
        /// </summary>
        protected virtual List<(int bidId, string supplierName, string bidReference, decimal bidAmount)> GetSampleBidsForRFQ(int rfqId)
        {
            return rfqId switch
            {
                1 => new List<(int, string, string, decimal)>
                {
                    (1, "ABC Office Solutions (Pty) Ltd", "BID-2025-001-ABC", 75000.00m),
                    (2, "Office Pro Suppliers", "BID-2025-001-OPS", 68500.00m),
                    (3, "Corporate Stationery Ltd", "BID-2025-001-CSL", 82000.00m),
                    (4, "Business Supplies Co", "BID-2025-001-BSC", 71200.00m)
                },
                2 => new List<(int, string, string, decimal)>
                {
                    (5, "TechCorp IT Services", "BID-2025-002-TCS", 150000.00m),
                    (6, "Digital Solutions SA", "BID-2025-002-DSA", 145000.00m),
                    (7, "IT Support Specialists", "BID-2025-002-ISS", 165000.00m)
                },
                3 => new List<(int, string, string, decimal)>
                {
                    (8, "CleanTech Services", "BID-2025-003-CTS", 95000.00m),
                    (9, "Facility Management Pro", "BID-2025-003-FMP", 89000.00m),
                    (10, "Maintenance Masters", "BID-2025-003-MM", 102000.00m)
                },
                _ => new List<(int, string, string, decimal)>
                {
                    (rfqId * 10, $"Sample Supplier {rfqId}A", $"BID-2025-{rfqId:000}-SA", 50000.00m),
                    (rfqId * 10 + 1, $"Sample Supplier {rfqId}B", $"BID-2025-{rfqId:000}-SB", 55000.00m)
                }
            };
        }

        /// <summary>
        /// Get sample supplier name for demo purposes
        /// </summary>
        protected virtual string GetSampleSupplierName(int bidId)
        {
            return bidId switch
            {
                1 => "ABC Office Solutions (Pty) Ltd",
                2 => "Office Pro Suppliers",
                3 => "Corporate Stationery Ltd",
                4 => "Business Supplies Co",
                5 => "TechCorp IT Services",
                6 => "Digital Solutions SA",
                7 => "IT Support Specialists",
                8 => "CleanTech Services",
                9 => "Facility Management Pro",
                10 => "Maintenance Masters",
                _ => $"Sample Supplier {bidId}"
            };
        }

        /// <summary>
        /// Get sample bid reference for demo purposes
        /// </summary>
        protected virtual string GetSampleBidReference(int bidId)
        {
            return bidId switch
            {
                1 => "BID-2025-001-ABC",
                2 => "BID-2025-001-OPS",
                3 => "BID-2025-001-CSL",
                4 => "BID-2025-001-BSC",
                5 => "BID-2025-002-TCS",
                6 => "BID-2025-002-DSA",
                7 => "BID-2025-002-ISS",
                8 => "BID-2025-003-CTS",
                9 => "BID-2025-003-FMP",
                10 => "BID-2025-003-MM",
                _ => $"BID-2025-{bidId:000}-SMP"
            };
        }

        /// <summary>
        /// Get sample bid amount for demo purposes
        /// </summary>
        protected virtual decimal GetSampleBidAmount(int bidId)
        {
            return bidId switch
            {
                1 => 75000.00m,
                2 => 68500.00m,
                3 => 82000.00m,
                4 => 71200.00m,
                5 => 150000.00m,
                6 => 145000.00m,
                7 => 165000.00m,
                8 => 95000.00m,
                9 => 89000.00m,
                10 => 102000.00m,
                _ => 50000.00m + (bidId * 1000)
            };
        }

        #endregion

        #region Bid Evaluation Methods

        /// <summary>
        /// Automatically evaluate clauses compliance for a submission
        /// </summary>
        private async Task EvaluateClausesForSubmission(int submissionId)
        {
            var bidEvaluation = await _bidEvaluationRepository.Table
                .FirstOrDefaultAsync(be => be.BidSubmissionId == submissionId);
            try
            {
                // Get RFQ Clauses questionnaire for this submission's RFQ
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null) return;

                var clausesQuestionnaire = await _rfqQuestionnaireRepository.Table
                    .FirstOrDefaultAsync(q => q.QuestionnaireType == "RFQClauses");

                if (clausesQuestionnaire == null) return;

                // Get all questions for this questionnaire
                var questions = await _rfqQuestionRepository.Table
                    .Where(q => q.RFQQuestionnaireId == clausesQuestionnaire.Id)
                    .ToListAsync();

                if (!questions.Any()) return;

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

                // If non-compliant, disqualify the supplier
                if (!isCompliant && bidEvaluation.EvaluationStatus != EvaluationStatus.Disqualified)
                {
                    bidEvaluation.EvaluationStatus = EvaluationStatus.Disqualified;
                }

                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                Console.WriteLine($"Auto-evaluated clauses for submission {submissionId}: {bidEvaluation.ComplyWithClauses}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error auto-evaluating clauses for submission {submissionId}: {ex.Message}");
            }
        }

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
        /// Display the bid evaluation form for a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpGet]
        public virtual async Task<IActionResult> EvaluateBid(int bidSubmissionId)
        {
            if (bidSubmissionId <= 0)
                return RedirectToAction("Index");

            var customer = await _workContext.GetCurrentCustomerAsync();

            // Since we don't have a direct submission service, we'll create a basic model
            // and populate it with any existing evaluation data
            var existingEvaluation = await _bidEvaluationService.GetBidEvaluationAsync(bidSubmissionId, customer.Id);

            var model = new BidEvaluationModel
            {
                Id = existingEvaluation?.Id ?? 0,
                BidSubmissionId = bidSubmissionId,
                EvaluatorId = customer.Id,
                PricingScore = existingEvaluation?.PricingScore ?? 0,
                PreferentialGoalsScore = existingEvaluation?.PreferentialGoalsScore ?? 0,
                FinalScore = existingEvaluation?.FinalScore ?? 0,
                Rank = existingEvaluation?.Rank ?? 0,
                CSDStatus = existingEvaluation?.CSDStatus ?? "",
                EvaluationStatus = existingEvaluation?.EvaluationStatus ?? EvaluationStatus.NotStarted,
                ComplyWithClauses = existingEvaluation?.ComplyWithClauses ?? "",
                Comments = existingEvaluation?.Comments ?? "",

                // Display properties - we'll use basic fallback values for now
                BidSubmissionReference = $"BID-{bidSubmissionId}",
                SupplierName = "Supplier", // This will be improved when we have access to submission data
                EvaluatorName = $"{customer.FirstName} {customer.LastName}".Trim(),
                CanEdit = existingEvaluation?.EvaluationStatus != EvaluationStatus.Qualified
            };

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluateBid.cshtml", model);
        }

        /// <summary>
        /// Process the bid evaluation form submission
        /// </summary>
        /// <param name="model">Bid evaluation model</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> EvaluateBid(BidEvaluationModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload basic display data for the model
                var customer = await _workContext.GetCurrentCustomerAsync();
                model.BidSubmissionReference = $"BID-{model.BidSubmissionId}";
                model.SupplierName = "Supplier";
                model.EvaluatorName = $"{customer.FirstName} {customer.LastName}".Trim();

                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluateBid.cshtml", model);
            }

            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                if (model.Id > 0)
                {
                    // Update existing evaluation
                    var evaluation = await _bidEvaluationService.GetBidEvaluationByIdAsync(model.Id);
                    if (evaluation != null && evaluation.EvaluatorId == customer.Id)
                    {
                        evaluation.PricingScore = model.PricingScore;
                        evaluation.PreferentialGoalsScore = model.PreferentialGoalsScore;
                        evaluation.CSDStatus = model.CSDStatus;
                        evaluation.ComplyWithClauses = model.ComplyWithClauses;
                        evaluation.Comments = model.Comments;
                        evaluation.EvaluationStatus = EvaluationStatus.Qualified; // Mark as completed
                        evaluation.UpdatedOnUtc = DateTime.UtcNow;

                        await _bidEvaluationService.UpdateBidEvaluationAsync(evaluation);

                        // Recalculate final scores and rankings
                        await _bidEvaluationService.CalculateFinalScoresAsync(model.BidSubmissionId);
                        await _bidEvaluationService.UpdateRankingsAsync(model.BidSubmissionId);
                    }
                }
                else
                {
                    // Create new evaluation
                    var newEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = model.BidSubmissionId,
                        EvaluatorId = customer.Id,
                        PricingScore = model.PricingScore,
                        PreferentialGoalsScore = model.PreferentialGoalsScore,
                        CSDStatus = model.CSDStatus,
                        ComplyWithClauses = model.ComplyWithClauses,
                        Comments = model.Comments,
                        EvaluationStatus = EvaluationStatus.Qualified, // Mark as completed
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };

                    await _bidEvaluationService.InsertBidEvaluationAsync(newEvaluation);

                    // Recalculate final scores and rankings
                    await _bidEvaluationService.CalculateFinalScoresAsync(model.BidSubmissionId);
                    await _bidEvaluationService.UpdateRankingsAsync(model.BidSubmissionId);
                }

                return RedirectToAction("EvaluationSummary", new { bidSubmissionId = model.BidSubmissionId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the evaluation. Please try again.");

                // Reload basic display data for the model
                var customer = await _workContext.GetCurrentCustomerAsync();
                model.BidSubmissionReference = $"BID-{model.BidSubmissionId}";
                model.SupplierName = "Supplier";
                model.EvaluatorName = $"{customer.FirstName} {customer.LastName}".Trim();

                return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluateBid.cshtml", model);
            }
        }

        /// <summary>
        /// Display evaluation summary for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpGet]
        public virtual async Task<IActionResult> EvaluationSummary(int bidSubmissionId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // Get evaluation summary
            var summary = await _bidEvaluationService.GetEvaluationSummaryAsync(bidSubmissionId);

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/EvaluationSummary.cshtml", summary);
        }



        /// <summary>
        /// AJAX endpoint to get bid evaluation details
        /// </summary>
        /// <param name="bidEvaluationId">Bid evaluation identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpGet]
        public virtual async Task<IActionResult> GetBidEvaluationDetails(int bidEvaluationId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Json(new { success = false, message = "Authentication required" });
            }

            var evaluation = await _bidEvaluationService.GetBidEvaluationByIdAsync(bidEvaluationId);

            if (evaluation == null)
            {
                return Json(new { success = false, message = "Evaluation not found" });
            }

            // Check if user can access this evaluation (is the evaluator or has admin rights)
            if (evaluation.EvaluatorId != customer.Id)
            {
                return Json(new { success = false, message = "Access denied" });
            }

            var model = new BidEvaluationModel
            {
                Id = evaluation.Id,
                BidSubmissionId = evaluation.BidSubmissionId,
                EvaluatorId = evaluation.EvaluatorId,
                PricingScore = evaluation.PricingScore,
                PreferentialGoalsScore = evaluation.PreferentialGoalsScore,
                FinalScore = evaluation.FinalScore,
                Rank = evaluation.Rank,
                CSDStatus = evaluation.CSDStatus,
                EvaluationStatus = evaluation.EvaluationStatus,
                ComplyWithClauses = evaluation.ComplyWithClauses,
                Comments = evaluation.Comments,
                CanEdit = evaluation.EvaluationStatus != EvaluationStatus.Qualified
            };

            return Json(new { success = true, data = model });
        }

        /// <summary>
        /// AJAX endpoint to recalculate scores for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        [HttpPost]
        public virtual async Task<IActionResult> RecalculateScores(int bidSubmissionId)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in and has appropriate permissions
            if (await _customerService.IsGuestAsync(customer))
            {
                return Json(new { success = false, message = "Authentication required" });
            }

            try
            {
                await _bidEvaluationService.CalculateFinalScoresAsync(bidSubmissionId);
                await _bidEvaluationService.UpdateRankingsAsync(bidSubmissionId);

                return Json(new { success = true, message = "Scores and rankings updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error updating scores: {ex.Message}" });
            }
        }

        /// <summary>
        /// Display evaluation reports page
        /// </summary>
        /// <param name="filterCriteria">Filter criteria for reports</param>
        /// <returns>Reports view</returns>
        public virtual async Task<IActionResult> Reports(ReportsFilterModel filterCriteria = null)
        {
            var model = new EvaluationReportsModel
            {
                FilterCriteria = filterCriteria ?? new ReportsFilterModel()
            };

            // Get real data from database
            var reportItems = await GetEvaluationReportsAsync(filterCriteria);
            model.Reports = reportItems;
            model.TotalReports = reportItems.Count;
            model.CurrentPage = 1;
            model.TotalPages = 1;

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/Reports.cshtml", model);
        }

        /// <summary>
        /// Display pending awards page (RFQs ready for award)
        /// </summary>
        /// <param name="filterCriteria">Filter criteria</param>
        /// <returns>Pending awards view</returns>
        public virtual async Task<IActionResult> PendingAwards(ReportsFilterModel filterCriteria = null)
        {
            var model = new PendingAwardsModel
            {
                FilterCriteria = filterCriteria ?? new ReportsFilterModel()
            };

            // For now, reuse GetEvaluationReportsAsync to supply data; filtering logic will be adapted later
            var reportItems = await GetEvaluationReportsAsync(filterCriteria);
            // Map reports into the PendingAwards model
            model.Awards = reportItems;
            model.TotalItems = reportItems.Count;
            model.CurrentPage = 1;
            model.TotalPages = 1;

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/PendingAwards.cshtml", model);
        }

        /// <summary>
        /// Filter reports via AJAX
        /// </summary>
        /// <param name="filterCriteria">Filter criteria</param>
        /// <returns>Filtered reports HTML</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ReportsFilter(ReportsFilterModel filterCriteria)
        {
            var model = new EvaluationReportsModel
            {
                FilterCriteria = filterCriteria ?? new ReportsFilterModel()
            };

            // Get filtered data from database (centralized in GetEvaluationReportsAsync)
            var allReports = await GetEvaluationReportsAsync(filterCriteria);
            model.Reports = allReports;
            model.TotalReports = model.Reports.Count;

            try
            {
                var html = await RenderViewToStringAsync("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/_ReportsTable.cshtml", model);
                return Json(new { success = true, html = html, totalCount = model.TotalReports });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error filtering reports: {ex.Message}" });
            }
        }

        /// <summary>
        /// Get department options for reports filter
        /// </summary>
        /// <returns>Department options as JSON</returns>
        public virtual async Task<IActionResult> GetReportsDepartmentOptions()
        {
            var departments = new List<object>
            {
                new { value = "", text = "All Departments" },
                new { value = "Department of Health", text = "Department of Health" },
                new { value = "Department of Education", text = "Department of Education" }
            };

            return Json(new { success = true, options = departments });
        }

        /// <summary>
        /// Get status options for reports filter
        /// </summary>
        /// <returns>Status options as JSON</returns>
        public virtual async Task<IActionResult> GetReportsStatusOptions()
        {
            var statuses = new List<object>
            {
                new { value = "", text = "All Statuses" },
                new { value = "Completed", text = "Completed" },
                new { value = "Awarded", text = "Awarded" },
                new { value = "Cancelled", text = "Cancelled" }
            };

            return Json(new { success = true, options = statuses });
        }

        ///// <summary>
        ///// Download evaluation report in specified format
        ///// </summary>
        ///// <param name="filterCriteria">Filter criteria</param>
        ///// <returns>File download</returns>
        //[HttpPost]
        //public virtual async Task<IActionResult> DownloadReport(ReportsFilterModel filterCriteria)
        //{
        //    try
        //    {
        //        // Get filtered data from database (centralized in GetEvaluationReportsAsync)
        //        var allReports = await GetEvaluationReportsAsync(filterCriteria);

        //        var format = Request.Form["Format"].ToString().ToLower();

        //        switch (format)
        //        {
        //            case "pdf":
        //                return await GeneratePdfReport(allReports);
        //            case "excel":
        //                return await GenerateExcelReport(allReports);
        //            case "csv":
        //                return await GenerateCsvReport(allReports);
        //            default:
        //                return BadRequest("Invalid format specified");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest($"Error generating report: {ex.Message}");
        //    }
        //}

        /// <summary>
        /// Generate consolidated evaluation report for a completed RFQ evaluation
        /// </summary>
        /// <param name="rfqId">RFQ ID</param>
        /// <param name="bidId">Optional specific bid ID for single bid report</param>
        /// <returns>PDF file download</returns>
        [HttpGet]
        public virtual async Task<IActionResult> GenerateConsolidatedReport(int rfqId, int? bidId = null)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in
                if (await _customerService.IsGuestAsync(customer))
                {
                    return Challenge();
                }

                // Check if user has access (basic registered check - extend as needed)
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                    return RedirectToRoute("Homepage");
                }

                // Validate RFQ ID
                if (rfqId <= 0)
                {
                    _notificationService.ErrorNotification("Invalid RFQ ID provided");
                    return BadRequest("Invalid RFQ ID");
                }

                // Generate the consolidated PDF report
                var pdfBytes = await _evaluationReportPdfService.GenerateConsolidatedEvaluationReportAsync(rfqId, bidId);

                // Create filename with RFQ reference
                var fileName = bidId.HasValue
                    ? $"ConsolidatedEvaluationReport_RFQ{rfqId}_BID{bidId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                    : $"ConsolidatedEvaluationReport_RFQ{rfqId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (ArgumentException ex)
            {
                _notificationService.ErrorNotification($"Invalid request: {ex.Message}");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _notificationService.ErrorNotification("An error occurred while generating the consolidated evaluation report");

                // Log the error (you might want to inject ILogger for better logging)
                _logger.Error($"Error generating consolidated evaluation report for RFQ {rfqId}: {ex.Message}", ex);

                return StatusCode(500, "An error occurred while generating the report");
            }
        }

        /// <summary>
        /// Download evaluation report in specified format
        /// </summary>
        /// <param name="filterCriteria">Filter criteria</param>
        /// <returns>File download</returns>
        [HttpPost]
        public virtual async Task<IActionResult> DownloadReport(ReportsFilterModel filterCriteria)
        {
            try
            {
                // Get filtered data from database (centralized in GetEvaluationReportsAsync)
                var allReports = await GetEvaluationReportsAsync(filterCriteria);

                var format = Request.Form["Format"].ToString().ToLower();

                switch (format)
                {
                    case "pdf":
                        return await GeneratePdfReport(allReports);
                    case "excel":
                        return await GenerateExcelReport(allReports);
                    case "csv":
                        return await GenerateCsvReport(allReports);
                    default:
                        return BadRequest("Invalid format specified");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error generating report: {ex.Message}");
            }
        }

        /// <summary>
        /// Generate PDF report
        /// </summary>
        /// <param name="reports">Report data</param>
        /// <returns>PDF file</returns>
        private async Task<IActionResult> GeneratePdfReport(List<EvaluationReportItemModel> reports)
        {
            // Always generate PDF, even if reports list is empty
            var model = new EvaluationReportsModel
            {
                Reports = reports ?? new List<EvaluationReportItemModel>(),
                TotalReports = reports?.Count ?? 0,
                FilterCriteria = new ReportsFilterModel(),
                CurrentPage = 1,
                TotalPages = 1
            };

            var pdfBytes = await _evaluationReportPdfService.GeneratePdfReportAsync(model);

            var fileName = $"EvaluationReports_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }

        [HttpPost]
        public async Task<IActionResult> GenerateExcelReport(List<EvaluationReportItemModel> reports)
        {
            if (reports == null || reports.Count == 0)
                return BadRequest("No report data provided.");

            // Convert your EvaluationReportItemModel list to a ConsolidatedEvaluationReportModel
            var consolidatedModel = new ConsolidatedEvaluationReportModel
            {
                AdministrativeResults = reports.ConvertAll(r => new AdministrativeEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    AdministrativeStatus = r.Status,
                    CSDStatus = string.Empty, // if you don’t have equivalent field
                    ComplyWithClauses = string.Empty,
                    EvaluationDate = r.EvaluationDate
                }),
                TechnicalResults = reports.ConvertAll(r => new TechnicalEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    TechnicalStatus = string.Empty, // fill if applicable
                    EvaluationDate = r.EvaluationDate
                }),
                SpecialConditionsResults = reports.ConvertAll(r => new SpecialConditionsEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    SpecialConditionsStatus = string.Empty, // fill if applicable
                    RejectionReason = r.NotAwardedReason,
                    EvaluationDate = r.EvaluationDate
                }),
                PricingResults = reports.ConvertAll(r => new PricingEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    TotalBidAmount = r.FinalPrice ?? 0m,
                    PricingScore = 0m,              // fill if you have a score
                    PreferentialGoalScore = 0m,     // fill if you have a score
                    FinalScore = 0m,                // fill if you have a score
                    EvaluationDate = r.EvaluationDate
                })
            };

            // Generate the Excel file using your dedicated service
            var excelBytes = await _excelService.GenerateEvaluationReportExcelAsync(consolidatedModel);

            var fileName = $"EvaluationReports_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(excelBytes,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
        }


        /// <summary>
        /// Generate CSV report
        /// </summary>
        /// <param name="reports">Report data</param>
        /// <returns>CSV file</returns>
        /// <summary>
        /// Generate CSV report
        /// </summary>
        private async Task<IActionResult> GenerateCsvReport(List<EvaluationReportItemModel> reports)
        {
            if (reports == null || reports.Count == 0)
                return BadRequest("No report data provided.");

            // Convert to ConsolidatedEvaluationReportModel — same as Excel generation
            var consolidatedModel = new ConsolidatedEvaluationReportModel
            {
                AdministrativeResults = reports.ConvertAll(r => new AdministrativeEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    AdministrativeStatus = r.Status,
                    CSDStatus = string.Empty,
                    ComplyWithClauses = string.Empty,
                    EvaluationDate = r.EvaluationDate
                }),
                TechnicalResults = reports.ConvertAll(r => new TechnicalEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    TechnicalStatus = string.Empty,
                    EvaluationDate = r.EvaluationDate
                }),
                SpecialConditionsResults = reports.ConvertAll(r => new SpecialConditionsEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    SpecialConditionsStatus = string.Empty,
                    RejectionReason = r.NotAwardedReason,
                    EvaluationDate = r.EvaluationDate
                }),
                PricingResults = reports.ConvertAll(r => new PricingEvaluationResultModel
                {
                    BidReference = r.RFQNumber,
                    SupplierName = r.RecommendedSupplier,
                    TotalBidAmount = r.FinalPrice ?? 0m,
                    PricingScore = 0m,
                    PreferentialGoalScore = 0m,
                    FinalScore = 0m,
                    EvaluationDate = r.EvaluationDate
                })
            };

            // Use your new service to build the CSV
            var csvBytes = await _csvService.GenerateEvaluationReportCsvAsync(consolidatedModel);

            var fileName = $"EvaluationReports_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(csvBytes, "text/csv", fileName);
        }


        /// <summary>
        /// Generate CSV content from reports
        /// </summary>
        /// <param name="reports">Report data</param>
        /// <returns>CSV content string</returns>
        private string GenerateCsvContent(List<EvaluationReportItemModel> reports)
        {
            var csv = new System.Text.StringBuilder();

            // Add header
            csv.AppendLine("RFQ Number,RFQ Title,Department,Evaluation Date,Status,Recommended Supplier,Final Price");

            // Add data rows
            foreach (var report in reports)
            {
                csv.AppendLine($"\"{report.RFQNumber}\",\"{report.RFQTitle}\",\"{report.Department}\"," +
                              $"\"{report.EvaluationDate?.ToString("yyyy-MM-dd") ?? ""}\",\"{report.Status}\"," +
                              $"\"{report.RecommendedSupplier ?? ""}\",\"{report.FinalPrice?.ToString("N2") ?? ""}\"");
            }

            return csv.ToString();
        }

        /// <summary>
        /// Generate report content for text-based formats
        /// </summary>
        /// <param name="reports">Report data</param>
        /// <param name="format">Format type</param>
        /// <returns>Report content string</returns>
        private string GenerateReportContent(List<EvaluationReportItemModel> reports, string format)
        {
            var content = new System.Text.StringBuilder();

            content.AppendLine($"EVALUATION REPORTS - {format} FORMAT");
            content.AppendLine($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            content.AppendLine($"Total Reports: {reports.Count}");
            content.AppendLine();
            content.AppendLine(new string('=', 100));
            content.AppendLine();

            foreach (var report in reports)
            {
                content.AppendLine($"RFQ Number: {report.RFQNumber}");
                content.AppendLine($"RFQ Title: {report.RFQTitle}");
                content.AppendLine($"Department: {report.Department}");
                content.AppendLine($"Evaluation Date: {report.EvaluationDate?.ToString("yyyy-MM-dd") ?? "N/A"}");
                content.AppendLine($"Status: {report.Status}");
                content.AppendLine($"Recommended Supplier: {report.RecommendedSupplier ?? "N/A"}");
                content.AppendLine($"Final Price: {report.CurrencySymbol} {report.FinalPrice?.ToString("N2") ?? "N/A"}");
                content.AppendLine(new string('-', 50));
                content.AppendLine();
            }

            return content.ToString();
        }

        /// <summary>
        /// Get evaluation reports data from database
        /// </summary>
        /// <returns>List of evaluation report items</returns>
        private async Task<List<EvaluationReportItemModel>> GetEvaluationReportsAsync(ReportsFilterModel filterCriteria = null)
        {
            var reports = new List<EvaluationReportItemModel>();

            try
            {
                // Build base query for evaluated RFQs
                var query = _sitaRfqRepository.Table.Where(rfq => rfq.StatusId > (int)RfqStatus.EvaluationInProgress);

                // Apply Department filter at DB level if provided
                if (!string.IsNullOrEmpty(filterCriteria?.Department))
                {
                    var dept = filterCriteria.Department.Trim();
                    query = query.Where(r => r.Department != null && r.Department.Contains(dept));
                }

                // Apply SearchTerm to RFQ number or title at DB level if provided
                if (!string.IsNullOrEmpty(filterCriteria?.SearchTerm))
                {
                    var term = filterCriteria.SearchTerm.Trim();
                    query = query.Where(r => (r.RfqNumber != null && r.RfqNumber.Contains(term)) || (r.Title != null && r.Title.Contains(term)));
                }

                // Note: Status (Completed/Awarded/Cancelled) maps to different internal flags; we will map simple ones here
                if (!string.IsNullOrEmpty(filterCriteria?.Status))
                {
                    var status = filterCriteria.Status.Trim().ToLower();
                    if (status == "completed")
                    {
                        // Evaluated -> Completed
                        query = query.Where(r => r.StatusId == (int)RfqStatus.Evaluated);
                    }
                    else if (status == "cancelled" || status == "canceled")
                    {
                        query = query.Where(r => r.StatusId == (int)RfqStatus.Canceled);
                    }
                    else if (status == "awarded")
                    {
                        // Awarded likely remains Evaluated with a RecommendedBidSubmissionId
                        query = query.Where(r => r.RecommendedBidSubmissionId > 0);
                    }
                }

                // Apply date filters at DB level
                if (filterCriteria?.DateFrom.HasValue == true)
                {
                    var from = filterCriteria.DateFrom.Value.Date;
                    query = query.Where(r => r.CreatedOnUtc >= from);
                }

                if (filterCriteria?.DateTo.HasValue == true)
                {
                    var to = filterCriteria.DateTo.Value.Date.AddDays(1).AddTicks(-1);
                    query = query.Where(r => r.CreatedOnUtc <= to);
                }

                var evaluatedRfqs = await _sitaRfqRepository.GetAllAsync(q => query);

                foreach (var rfq in evaluatedRfqs)
                {
                    var reportItem = new EvaluationReportItemModel
                    {
                        Id = rfq.Id,
                        RFQNumber = rfq.RfqNumber,
                        RFQTitle = rfq.Title,
                        Department = rfq.Department,
                        EvaluationDate = rfq.CreatedOnUtc, // Use creation date since no modification date is available
                        Status = "Completed",
                        DetailUrl = $"/EvaluationPortal/EvaluationSummary/{rfq.Id}",
                        CurrencySymbol = "",
                        IsEvaluationAcknowledged = rfq.IsEvaluationAcknowledged,
                        IsAwarded = rfq.IsAwarded,
                        NotAwardedReason = rfq.NotAwardedReason,
                        AwardAmount = rfq.AwardAmount,
                        AwardedOnUtc = rfq.AwardedOnUtc
                    };

                    if (rfq.RecommendedBidSubmissionId > 0)
                    {
                        var recommendedSubmission = await _rfqSubmissionRepository.GetByIdAsync(rfq.RecommendedBidSubmissionId);
                        if (recommendedSubmission != null)
                        {
                            reportItem.FinalPrice = recommendedSubmission.TotalAmount;

                            var supplier = await _customerService.GetCustomerByIdAsync(recommendedSubmission.SupplierId);
                            if (supplier != null)
                            {
                                var displayName = supplier.Email;
                                if (!string.IsNullOrEmpty(supplier.Company))
                                    displayName = supplier.Company;
                                else if (!string.IsNullOrEmpty(supplier.Username))
                                    displayName = supplier.Username;

                                reportItem.RecommendedSupplier = displayName;
                            }
                            else
                            {
                                reportItem.RecommendedSupplier = $"Supplier ID: {recommendedSubmission.SupplierId}";
                            }
                        }
                    }
                    else
                    {
                        reportItem.RecommendedSupplier = "No recommendation";
                        reportItem.FinalPrice = null;
                    }

                    reports.Add(reportItem);
                }
            }
            catch (Exception ex)
            {
                // Log the exception if you have a logger available
                // For now, return empty list to avoid breaking the page
                return new List<EvaluationReportItemModel>();
            }

            return reports.OrderByDescending(r => r.EvaluationDate).ToList();
        }

        /// <summary>
        /// Generate dummy data for reports (temporary implementation) - DEPRECATED
        /// Use GetEvaluationReportsFromDatabaseAsync instead
        /// </summary>
        /// <returns>List of dummy report items</returns>
        private List<EvaluationReportItemModel> GenerateReportsDummyData()
        {
            return new List<EvaluationReportItemModel>
            {
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ # 45",
                    RFQTitle = "Supply of Devices",
                    Department = "Department of Health",
                    EvaluationDate = DateTime.Now.AddDays(-5),
                    Status = "Completed",
                    RecommendedSupplier = "ABC Furniture Co.",
                    FinalPrice = 125000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/1"
                },
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ # 46",
                    RFQTitle = "IT Equipment Procurement",
                    Department = "Department of Education",
                    EvaluationDate = DateTime.Now.AddDays(-3),
                    Status = "Awarded",
                    RecommendedSupplier = "TechSupply Inc.",
                    FinalPrice = 350000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/2"
                },
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ # 47",
                    RFQTitle = "Supply of Computer Accessories",
                    Department = "Home Affairs",
                    EvaluationDate = DateTime.Now.AddDays(-1),
                    Status = "In Progress",
                    RecommendedSupplier = "CleanPro Services",
                    FinalPrice = 85000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/3"
                },
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ # 48",
                    RFQTitle = "Supply of Devices xxx",
                    Department = "Department of Education",
                    EvaluationDate = DateTime.Now.AddDays(-7),
                    Status = "Completed",
                    RecommendedSupplier = "SecureMax Systems",
                    FinalPrice = 275000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/4"
                },
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ-2024-005",
                    RFQTitle = "Training Services",
                    Department = "HR",
                    EvaluationDate = DateTime.Now.AddDays(-2),
                    Status = "Completed",
                    RecommendedSupplier = "LearnCorp Training",
                    FinalPrice = 45000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/5"
                },
                new EvaluationReportItemModel
                {
                    RFQNumber = "RFQ-2024-006",
                    RFQTitle = "Supply of monitors",
                    Department = "Department of Education",
                    EvaluationDate = DateTime.Now.AddDays(-4),
                    Status = "Awarded",
                    RecommendedSupplier = "AuditPro Ltd.",
                    FinalPrice = 185000.00m,
                    DetailUrl = "/EvaluationPortal/EvaluationSummary/6"
                }
            };
        }

        /// <summary>
        /// Gets questionnaire data for a specific bid and questionnaire type
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetQuestionnaireData(int bidId, int rfqId, string questionnaireType = "RFQDisclosure")
        {
            try
            {
                // Get bid submission details
                var bidSubmission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(rs => rs.Id == bidId);

                if (bidSubmission == null)
                {
                    return Json(new { success = false, message = "Bid submission not found." });
                }

                // Get supplier details
                var supplier = await _customerService.GetCustomerByIdAsync(bidSubmission.SupplierId);
                string supplierName = supplier?.Company ?? supplier?.Username ?? $"Supplier {bidSubmission.SupplierId}";

                // Get questionnaire data using the generic method
                var questionnaireData = await GetQuestionnaireDataByTypeAsync(bidSubmission.Id, questionnaireType);

                if (questionnaireData == null)
                {
                    return Json(new
                    {
                        success = true,
                        data = new
                        {
                            bidId = bidId,
                            rfqId = rfqId,
                            supplierName = supplierName,
                            questionnaireType = questionnaireType,
                            questionnaireName = $"{questionnaireType} Questionnaire",
                            questions = new List<object>(),
                            responses = new List<object>()
                        }
                    });
                }

                var data = new
                {
                    bidId = bidId,
                    rfqId = rfqId,
                    supplierName = supplierName,
                    questionnaireType = questionnaireData.QuestionnaireType,
                    questionnaireName = questionnaireData.QuestionnaireName,
                    questions = questionnaireData.Questions.Select(q => new
                    {
                        id = q.Id,
                        questionKey = q.QuestionKey,
                        questionText = q.QuestionText,
                        questionType = q.QuestionType,
                        category = q.Category,
                        isRequired = q.IsRequired,
                        displayOrder = q.DisplayOrder
                    }),
                    responses = questionnaireData.Responses.Select(r => new
                    {
                        id = r.Id,
                        questionId = r.QuestionId,
                        responseValue = r.ResponseValue,
                        responseText = r.ResponseText,
                        numericValue = r.NumericValue,
                        dateValue = r.DateValue
                    })
                };

                return Json(new { success = true, data = data });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error loading questionnaire data: {ex.Message}" });
            }
        }

        /// <summary>
        /// Gets SBD Forms questionnaire data for a specific bid (legacy method for backward compatibility)
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetSBDFormsData(int bidId, int rfqId)
        {
            return await GetQuestionnaireData(bidId, rfqId, "RFQDisclosure");
        }

        /// <summary>
        /// Approves questionnaire evaluation for a bid (generic)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> ApproveQuestionnaire(int bidId, string questionnaireType = "RFQDisclosure")
        {
            try
            {
                // Get or create bid evaluation record
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidId);

                if (bidEvaluation == null)
                {
                    // Create new evaluation record
                    var bidSubmission = await _rfqSubmissionRepository.Table
                        .FirstOrDefaultAsync(rs => rs.Id == bidId);

                    if (bidSubmission == null)
                    {
                        return Json(new { success = false, message = "Bid submission not found." });
                    }

                    bidEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = bidId,
                        EvaluationStatus = EvaluationStatus.PreEvaluationCompleted,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };

                    // Set appropriate evaluation fields based on questionnaire type
                    SetEvaluationFieldsForQuestionnaireType(bidEvaluation, questionnaireType, true);

                    await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                }
                else
                {
                    // Update existing evaluation
                    bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                    // Set appropriate evaluation fields based on questionnaire type
                    SetEvaluationFieldsForQuestionnaireType(bidEvaluation, questionnaireType, true);

                    // Update evaluation status if it's still in initial state
                    if (bidEvaluation.EvaluationStatus == EvaluationStatus.NotStarted ||
                        bidEvaluation.EvaluationStatus == EvaluationStatus.PreEvaluationPending)
                    {
                        bidEvaluation.EvaluationStatus = EvaluationStatus.PreEvaluationCompleted;
                    }

                    await _bidEvaluationRepository.UpdateAsync(bidEvaluation);
                }

                var questionnaireDisplayName = GetQuestionnaireDisplayName(questionnaireType);
                return Json(new
                {
                    success = true,
                    message = $"{questionnaireDisplayName} evaluation completed successfully.",
                    debug = new
                    {
                        bidId = bidId,
                        questionnaireType = questionnaireType,
                        isSbdDeclarationsCorrect = bidEvaluation.IsSbdDeclarationsCorrect,
                        technicalEvaluationDate = bidEvaluation.TechnicalEvaluationDate
                    }
                });
            }
            catch (Exception ex)
            {
                var questionnaireDisplayName = GetQuestionnaireDisplayName(questionnaireType);
                return Json(new { success = false, message = $"Error approving {questionnaireDisplayName.ToLower()}: {ex.Message}" });
            }
        }

        /// <summary>
        /// Rejects questionnaire evaluation for a bid with feedback message
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> RejectQuestionnaire(int bidId, string questionnaireType = "RFQDisclosure", string rejectionReason = "")
        {
            Console.WriteLine($"RejectQuestionnaire: {{ bidId: {bidId}, questionnaireType: {questionnaireType}, rejectionReason: {rejectionReason} }}");
            try
            {
                // Get or create bid evaluation record
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidId);

                // Update existing evaluation
                bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;
                bidEvaluation.TechnicalEvaluationDate = DateTime.UtcNow;

                // Set appropriate evaluation fields based on questionnaire type (REJECTED)
                SetEvaluationFieldsForQuestionnaireType(bidEvaluation, questionnaireType, false);

                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                // Send rejection message to supplier
                await SendRejectionMessageToSupplier(bidId, questionnaireType, rejectionReason);

                var questionnaireDisplayName = GetQuestionnaireDisplayName(questionnaireType);
                return Json(new
                {
                    success = true,
                    message = $"{questionnaireDisplayName} evaluation rejected and feedback sent to supplier.",
                    debug = new
                    {
                        bidId = bidId,
                        questionnaireType = questionnaireType,
                        isSbdDeclarationsCorrect = bidEvaluation.IsSbdDeclarationsCorrect,
                        technicalEvaluationDate = bidEvaluation.TechnicalEvaluationDate
                    }
                });
            }
            catch (Exception ex)
            {
                var questionnaireDisplayName = GetQuestionnaireDisplayName(questionnaireType);
                return Json(new { success = false, message = $"Error rejecting {questionnaireDisplayName.ToLower()}: {ex.Message}" });
            }
        }

        /// <summary>
        /// Approves SBD Forms evaluation for a bid (backward compatibility)
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> ApproveSBDForms(int bidId)
        {
            return await ApproveQuestionnaire(bidId, "RFQDisclosure");
        }

        /// <summary>
        /// Helper method to get questionnaire data by type - mirrors the service method for controller use
        /// </summary>
        private async Task<QuestionnaireDataModel> GetQuestionnaireDataByTypeAsync(int submissionId, string questionnaireType)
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

        /// <summary>
        /// Sets evaluation fields based on questionnaire type
        /// </summary>
        private void SetEvaluationFieldsForQuestionnaireType(BidEvaluation bidEvaluation, string questionnaireType, bool approved)
        {
            switch (questionnaireType?.ToUpper())
            {
                case "RFQDISCLOSURE":
                    bidEvaluation.IsSbdDeclarationsCorrect = approved;
                    bidEvaluation.TechnicalEvaluationDate = approved ? DateTime.UtcNow : bidEvaluation.TechnicalEvaluationDate;
                    break;
                case "RFQCLAUSES":
                    bidEvaluation.ComplyWithClauses = approved ? "Compliant" : "Non-Compliant";
                    bidEvaluation.ContractVerificationDate = approved ? DateTime.UtcNow : bidEvaluation.ContractVerificationDate;
                    break;
                default:
                    // For unknown questionnaire types, just update the technical evaluation date
                    bidEvaluation.TechnicalEvaluationDate = approved ? DateTime.UtcNow : bidEvaluation.TechnicalEvaluationDate;
                    break;
            }
        }

        /// <summary>
        /// Gets display name for questionnaire type
        /// </summary>
        private string GetQuestionnaireDisplayName(string questionnaireType)
        {
            return questionnaireType?.ToUpper() switch
            {
                "RFQDISCLOSURE" => "SBD Forms",
                "RFQCLAUSES" => "RFQ Clauses",
                _ => "Questionnaire"
            };
        }

        /// <summary>
        /// Sends rejection message to supplier using EvaluationMessage infrastructure
        /// </summary>
        private async Task SendRejectionMessageToSupplier(int bidSubmissionId, string questionnaireType, string rejectionReason)
        {
            try
            {
                // Get bid submission
                var bidSubmission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(bs => bs.Id == bidSubmissionId);

                if (bidSubmission == null)
                    return;
                Console.WriteLine($"Found submission with reference: {bidSubmission.BidReference}");
                // Get current evaluator (customer)
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();

                var questionnaireDisplayName = GetQuestionnaireDisplayName(questionnaireType);
                var subject = $"{questionnaireDisplayName} Evaluation - Revisions Required";

                var messageBody = $"Dear Supplier,\n\n" +
                                $"Your {questionnaireDisplayName} submission requires revisions before it can be approved.\n\n" +
                                $"Required Changes:\n{rejectionReason}\n\n" +
                                $"Please review the feedback above and resubmit your {questionnaireDisplayName} with the necessary corrections.\n\n" +
                                $"Bid Reference: {bidSubmission.BidReference}\n" +
                                $"Evaluation Date: {DateTime.Now:yyyy-MM-dd HH:mm}\n\n" +
                                $"Best regards,\n" +
                                $"Evaluation Team";

                // Create evaluation message
                var evaluationMessage = new EvaluationMessage
                {
                    BidSubmissionId = bidSubmissionId,
                    EvaluatorCustomerId = currentCustomer.Id,
                    SupplierCustomerId = bidSubmission.SupplierId,
                    Subject = subject,
                    MessageBody = messageBody,
                    MessageType = (int)EvaluationMessageType.SBDRejection,
                    IsUrgent = true,
                    ResponseDeadlineUtc = DateTime.UtcNow.AddDays(5), // 5 days to respond
                    CreatedOnUtc = DateTime.UtcNow,
                    IsRead = false,
                };

                // Save the message
                await _evaluationMessageRepository.InsertAsync(evaluationMessage);

                Console.WriteLine($"Result Id: {evaluationMessage.BidSubmissionId}");

                // Log success for debugging
                Console.WriteLine($"Evaluation message saved successfully for bid {bidSubmissionId}");
            }
            catch (Exception ex)
            {
                // Log the actual error for debugging
                Console.WriteLine($"Error saving evaluation message for bid {bidSubmissionId}: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                // Don't throw - rejection should still work even if message fails
            }
        }

        /// <summary>
        /// Accept special conditions for a bid
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> AcceptSpecialConditions(int bidSubmissionId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Get or create bid evaluation record
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidSubmissionId);

                if (bidEvaluation == null)
                {
                    bidEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = bidSubmissionId,
                        EvaluatorId = customer.Id,
                        CreatedOnUtc = DateTime.UtcNow
                    };
                    await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                }

                // Update special conditions acceptance
                bidEvaluation.SpecialConditionsAccepted = true;
                bidEvaluation.ContractVerificationDate = DateTime.UtcNow;
                bidEvaluation.ContractFailureReasons = null; // Clear any previous rejection reasons
                bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                return Json(new { success = true, message = "Special conditions accepted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while accepting special conditions." });
            }
        }

        /// <summary>
        /// Reject special conditions for a bid
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> RejectSpecialConditions(int bidSubmissionId, string rejectionReason)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    return Json(new { success = false, message = "Rejection reason is required." });
                }

                var customer = await _workContext.GetCurrentCustomerAsync();

                // Get or create bid evaluation record
                var bidEvaluation = await _bidEvaluationRepository.Table
                    .FirstOrDefaultAsync(be => be.BidSubmissionId == bidSubmissionId);

                if (bidEvaluation == null)
                {
                    bidEvaluation = new BidEvaluation
                    {
                        BidSubmissionId = bidSubmissionId,
                        EvaluatorId = customer.Id,
                        CreatedOnUtc = DateTime.UtcNow
                    };
                    await _bidEvaluationRepository.InsertAsync(bidEvaluation);
                }

                // Update special conditions rejection
                bidEvaluation.SpecialConditionsAccepted = false;
                bidEvaluation.ContractVerificationDate = DateTime.UtcNow;
                bidEvaluation.ContractFailureReasons = rejectionReason;
                bidEvaluation.UpdatedOnUtc = DateTime.UtcNow;

                await _bidEvaluationRepository.UpdateAsync(bidEvaluation);

                return Json(new { success = true, message = "Special conditions rejected successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred while rejecting special conditions." });
            }
        }

        //[HttpPost]
        //public virtual async Task<IActionResult> CancelRFQ(int rfqId)
        //{
        //    try
        //    {
        //        var customer = await _workContext.GetCurrentCustomerAsync();

        //        if (await _customerService.IsGuestAsync(customer))
        //            return Json(new { success = false, message = "Authentication required" });

        //        if (rfqId <= 0)
        //            return Json(new { success = false, message = "Invalid RFQ ID" });

        //        // Fetch by Id or OrderId just in case the view sends OrderId
        //        var rfq = await _sitaRfqRepository.Table
        //            .FirstOrDefaultAsync(x => x.Id == rfqId || x.OrderId == rfqId);

        //        if (rfq == null)
        //            return Json(new { success = false, message = "RFQ not found" });

        //        if (rfq.CreatedBy != customer.Id)
        //            return Json(new { success = false, message = "You do not have permission to cancel this RFQ." });

        //        if (rfq.Status == RfqStatus.Awarded)
        //            return Json(new { success = false, message = "Cannot cancel an RFQ that has already been awarded." });

        //        if (rfq.Status == RfqStatus.Canceled)
        //            return Json(new { success = false, message = "RFQ is already cancelled." });

        //        rfq.Status = RfqStatus.Canceled;
        //        rfq.CancelledByUser = customer.Id;
        //        rfq.CancelledDateUtc = DateTime.UtcNow;

        //        await _sitaRfqRepository.UpdateAsync(rfq);

        //        await _logger.InformationAsync(
        //            $"RFQ {rfq.RfqNumber} (ID: {rfq.Id}) cancelled by {customer.Username} (ID: {customer.Id}).");

        //        _notificationService.SuccessNotification($"RFQ {rfq.RfqNumber} has been successfully cancelled.");

        //        return Json(new
        //        {
        //            success = true,
        //            message = $"RFQ {rfq.RfqNumber} has been successfully cancelled.",
        //            rfqNumber = rfq.RfqNumber
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.ErrorAsync($"Error cancelling RFQ {rfqId}: {ex.Message}", ex);
        //        return Json(new { success = false, message = "An error occurred while cancelling the RFQ. Please try again." });
        //    }
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual async Task<IActionResult> CancelRFQ(int rfqId, string cancellationReason)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();

                // Check if user is logged in
                if (await _customerService.IsGuestAsync(customer))
                {
                    _notificationService.ErrorNotification("You must be logged in to cancel an RFQ.");
                    return RedirectToAction("History", "Order");
                }

                // Validate RFQ ID
                if (rfqId <= 0)
                {
                    _notificationService.ErrorNotification("Invalid RFQ ID provided");
                    return BadRequest("Invalid RFQ ID");
                }

                // Get the RFQ
                var rfq = await _sitaRfqRepository.Table
                    .FirstOrDefaultAsync(x => x.Id == rfqId || x.OrderId == rfqId);

                if (rfq == null)
                {
                    _notificationService.ErrorNotification("RFQ not found.");
                    return RedirectToAction("History", "Order");
                }

                // Check status
                if (rfq.Status == RfqStatus.Awarded)
                {
                    _notificationService.ErrorNotification("Cannot cancel an RFQ that has already been awarded.");
                    return RedirectToAction("History", "Order");
                }

                if (rfq.Status == RfqStatus.Canceled)
                {
                    _notificationService.ErrorNotification("Cannot cancel an RFQ that has already been canceled.");
                    return RedirectToAction("History", "Order");
                }

                // Validate cancellation reason
                if (string.IsNullOrWhiteSpace(cancellationReason))
                {
                    _notificationService.ErrorNotification("A cancellation reason is required.");
                    return RedirectToAction("History", "Order");
                }

                // Update RFQ status and reason
                rfq.Status = RfqStatus.Canceled;
                rfq.CancelledByUser = customer.Id;
                rfq.CancelledDateUtc = DateTime.UtcNow;
                rfq.CancellationReason = cancellationReason.Trim();

                await _sitaRfqRepository.UpdateAsync(rfq);
                await _logger.InformationAsync($"RFQ {rfq.RfqNumber} status updated to Cancelled.");

                // Try updating the related Order
                var order = await _orderService.GetOrderByIdAsync(rfq.OrderId);
                if (order != null)
                {
                    order.OrderStatusId = (int)OrderStatus.Cancelled;
                    await _orderService.UpdateOrderAsync(order);
                    await _logger.InformationAsync($"Order {order.CustomOrderNumber} linked to RFQ {rfq.RfqNumber} marked as Cancelled.");
                }
                else
                {
                    await _logger.WarningAsync($"No order found for RFQ {rfq.RfqNumber} with OrderId {rfq.OrderId}.");
                }

                // Get buyer's company name
                var companyName = customer.Company;
                if (string.IsNullOrEmpty(companyName))
                {
                    companyName = rfq.Department ?? "STATE-OWNED ENTITY OR GOVERNMENT DEPARTMENT";
                }

                await _logger.InformationAsync($"Starting PDF generation for RFQ {rfq.RfqNumber}...");

                // Generate PDF
                var pdfBytes = await _rfqCancellationPdfService.GenerateCancellationPdfAsync(
                    rfq,
                    cancellationReason,
                    customer,
                    companyName
                );

                var fileName = $"RFQ_Cancellation_{rfq.RfqNumber}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.pdf";

                // SEND EMAIL NOTIFICATIONS TO ALL SUPPLIERS WITH PDF ATTACHMENT
                // CHANGED: Pass rfq.OrderId instead of rfqId
                await _rfqCancellationEmailService.SendCancellationNotificationToSuppliersAsync(
                    rfq.OrderId, // ← CHANGED: Use OrderId instead of rfqId
                    cancellationReason,
                    pdfBytes,
                    fileName,
                    customer);

                // SEND CONFIRMATION EMAIL TO CUSTOMER
                await _rfqCancellationEmailService.SendCancellationConfirmationToCustomerAsync(
                    customer.Id, rfq.RfqNumber, cancellationReason);

                await _logger.InformationAsync($"RFQ {rfq.RfqNumber} (ID: {rfqId}) cancelled by user {customer.Username} (ID: {customer.Id}). Reason: {rfq.CancellationReason}");
                _notificationService.SuccessNotification($"RFQ {rfq.RfqNumber} and linked order have been successfully cancelled. All suppliers have been notified.");

                // Redirect back to RFQ list/history instead of downloading file
                return RedirectToAction("History", "Order");
            }
            catch (Exception ex)
            {
                // Detailed error logging
                await _logger.ErrorAsync($"Error cancelling RFQ {rfqId}: {ex.Message}", ex);
                await _logger.ErrorAsync($"Stack trace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    await _logger.ErrorAsync($"Inner exception: {ex.InnerException.Message}");
                    await _logger.ErrorAsync($"Inner stack trace: {ex.InnerException.StackTrace}");
                }

                _notificationService.ErrorNotification("An error occurred while cancelling the RFQ. Please try again.");
                return RedirectToAction("History", "Order");
            }
        }


        /// <summary>
        /// Display the Cancelled RFQs page
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> CancelledRFQs()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in
            if (await _customerService.IsGuestAsync(customer))
            {
                return Challenge();
            }

            // Check if user is registered
            if (!await _customerService.IsRegisteredAsync(customer))
            {
                _notificationService.ErrorNotification("Access denied to Evaluation Portal");
                return RedirectToRoute("Homepage");
            }

            // Initialize model with default values
            var model = new CancelledRFQsModel();

            // Get distinct departments for dropdown
            var allRfqs = await _sitaRfqRepository.GetAllAsync(query =>
            {
                return from rfq in query
                       where rfq.StatusId == (int)RfqStatus.Canceled
                       select rfq;
            });

            model.AvailableDepartments = allRfqs.Select(r => r.Department)
                .Where(d => !string.IsNullOrEmpty(d))
                .Distinct()
                .OrderBy(d => d)
                .ToList();

            // Get distinct cancelled by users for dropdown (we'll fetch user names later)
            var cancelledByUserIds = allRfqs.Where(r => r.CancelledByUser.HasValue)
                .Select(r => r.CancelledByUser.Value)
                .Distinct()
                .ToList();

            // Convert Customer IDs to usernames for dropdown
            model.AvailableCancelledByUsers = new List<string>();
            foreach (var customerId in cancelledByUserIds)
            {
                var customerWhoCancelled = await _customerService.GetCustomerByIdAsync(customerId);
                if (customerWhoCancelled != null)
                {
                    var displayName = !string.IsNullOrEmpty(customerWhoCancelled.Username) ? customerWhoCancelled.Username :
                                     (!string.IsNullOrEmpty($"{customerWhoCancelled.FirstName} {customerWhoCancelled.LastName}".Trim()) ?
                                     $"{customerWhoCancelled.FirstName} {customerWhoCancelled.LastName}".Trim() :
                                     $"Customer {customerId}");
                    model.AvailableCancelledByUsers.Add(displayName);
                }
            }

            model.TotalCount = allRfqs.Count();

            // Load initial data (first page)
            await LoadCancelledRFQsData(model);

            return View("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/CancelledRFQs.cshtml", model);
        }

        /// <summary>
        /// Filter cancelled RFQs based on search criteria
        /// </summary>
        [HttpPost]
        public virtual async Task<IActionResult> CancelledRFQsFilter(CancelledRFQsModel model)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();

            // Check if user is logged in and registered
            if (await _customerService.IsGuestAsync(customer) || !await _customerService.IsRegisteredAsync(customer))
            {
                return Json(new { success = false, message = "Access denied" });
            }

            try
            {
                // Reload dropdown data
                var allRfqs = await _sitaRfqRepository.GetAllAsync(query =>
                {
                    return from rfq in query
                           where rfq.StatusId == (int)RfqStatus.Canceled
                           select rfq;
                });

                model.AvailableDepartments = allRfqs.Select(r => r.Department)
                    .Where(d => !string.IsNullOrEmpty(d))
                    .Distinct()
                    .OrderBy(d => d)
                    .ToList();

                // Get distinct cancelled by users for dropdown
                var cancelledByUserIds = allRfqs.Where(r => r.CancelledByUser.HasValue)
                    .Select(r => r.CancelledByUser.Value)
                    .Distinct()
                    .ToList();

                // Convert Customer IDs to usernames for dropdown
                model.AvailableCancelledByUsers = new List<string>();
                foreach (var customerId in cancelledByUserIds)
                {
                    var customerWhoCancelled = await _customerService.GetCustomerByIdAsync(customerId);
                    if (customerWhoCancelled != null)
                    {
                        var displayName = !string.IsNullOrEmpty(customerWhoCancelled.Username) ? customerWhoCancelled.Username :
                                         (!string.IsNullOrEmpty($"{customerWhoCancelled.FirstName} {customerWhoCancelled.LastName}".Trim()) ?
                                         $"{customerWhoCancelled.FirstName} {customerWhoCancelled.LastName}".Trim() :
                                         $"Customer {customerId}");
                        model.AvailableCancelledByUsers.Add(displayName);
                    }
                }

                model.TotalCount = allRfqs.Count();

                // Load filtered data
                await LoadCancelledRFQsData(model);

                // Render the partial view
                var html = await RenderViewToStringAsync("~/Plugins/SITA.EvaluationPortal/Views/EvaluationPortal/_CancelledRFQsList.cshtml", model);

                return Json(new
                {
                    success = true,
                    html = html,
                    totalCount = model.TotalCount,
                    filteredCount = model.FilteredCount,
                    currentPage = model.Paging.PageIndex + 1,
                    totalPages = model.Paging.TotalPages,
                    hasNextPage = model.Paging.HasNextPage,
                    hasPreviousPage = model.Paging.HasPreviousPage
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error filtering cancelled RFQs: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while filtering RFQs" });
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Load cancelled RFQs data based on current filter settings
        /// </summary>
        private async Task LoadCancelledRFQsData(CancelledRFQsModel model)
        {
            // Build the query with filters
            var query = _sitaRfqRepository.Table.Where(rfq => rfq.StatusId == (int)RfqStatus.Canceled);

            // Apply filters
            if (!string.IsNullOrEmpty(model.SelectedDepartment))
            {
                query = query.Where(rfq => rfq.Department == model.SelectedDepartment);
            }

            if (!string.IsNullOrEmpty(model.RFQNumber))
            {
                query = query.Where(rfq => rfq.RfqNumber == model.RFQNumber);
            }

            if (!string.IsNullOrEmpty(model.Title))
            {
                query = query.Where(rfq => rfq.Title == model.Title);
            }

            // Handle CancelledByUser filter
            if (!string.IsNullOrEmpty(model.CancelledByUser))
            {
                // Get all cancelled RFQs first to find the matching customer
                var allCancelledRfqs = await query.Where(r => r.CancelledByUser.HasValue).ToListAsync();
                var matchingCustomerIds = new List<int>();

                foreach (var rfq in allCancelledRfqs)
                {
                    if (rfq.CancelledByUser.HasValue)
                    {
                        var customer = await _customerService.GetCustomerByIdAsync(rfq.CancelledByUser.Value);
                        if (customer != null)
                        {
                            var displayName = !string.IsNullOrEmpty(customer.Username) ? customer.Username :
                                            (!string.IsNullOrEmpty($"{customer.FirstName} {customer.LastName}".Trim()) ?
                                            $"{customer.FirstName} {customer.LastName}".Trim() :
                                            $"Customer {customer.Id}");

                            if (displayName == model.CancelledByUser)
                            {
                                matchingCustomerIds.Add(customer.Id);
                            }
                        }
                    }
                }

                if (matchingCustomerIds.Any())
                {
                    query = query.Where(rfq => matchingCustomerIds.Contains(rfq.CancelledByUser.Value));
                }
                else
                {
                    // No matches found, return empty result
                    query = query.Where(rfq => false);
                }
            }

            // Date filters
            if (!string.IsNullOrEmpty(model.CancelledFromDate) && DateTime.TryParse(model.CancelledFromDate, out var fromDate))
            {
                query = query.Where(rfq => rfq.CancelledDateUtc.HasValue && rfq.CancelledDateUtc.Value.Date >= fromDate.Date);
            }

            if (!string.IsNullOrEmpty(model.CancelledToDate) && DateTime.TryParse(model.CancelledToDate, out var toDate))
            {
                query = query.Where(rfq => rfq.CancelledDateUtc.HasValue && rfq.CancelledDateUtc.Value.Date <= toDate.Date);
            }

            // Execute the query and order results
            var filteredRFQs = await query.OrderByDescending(rfq => rfq.CancelledDateUtc ?? rfq.CreatedOnUtc).ToListAsync();
            model.FilteredCount = filteredRFQs.Count;

            // Apply paging
            model.Paging.TotalRecords = model.FilteredCount;
            var pagedRFQs = filteredRFQs
                .Skip(model.Paging.PageIndex * model.Paging.PageSize)
                .Take(model.Paging.PageSize)
                .ToList();

            // Get submission counts for each RFQ
            var rfqIds = pagedRFQs.Select(r => r.Id).ToList();
            var submissionQueryable = _rfqSubmissionRepository.Table.Where(s => rfqIds.Contains(s.RFQId));
            var submissionCounts = await Task.FromResult(
                submissionQueryable.GroupBy(s => s.RFQId)
                    .Select(g => new { RFQId = g.Key, Count = g.Count() })
                    .ToList()
            );

            var submissionLookup = submissionCounts.ToDictionary(sc => sc.RFQId, sc => sc.Count);

            // Map to view models with proper customer names
            var rfqModels = new List<CancelledRFQItemModel>();
            foreach (var rfq in pagedRFQs)
            {
                var cancelledByUserName = "Unknown";
                if (rfq.CancelledByUser.HasValue)
                {
                    var cancellingCustomer = await _customerService.GetCustomerByIdAsync(rfq.CancelledByUser.Value);
                    if (cancellingCustomer != null)
                    {
                        cancelledByUserName = !string.IsNullOrEmpty(cancellingCustomer.Username) ? cancellingCustomer.Username :
                                            (!string.IsNullOrEmpty($"{cancellingCustomer.FirstName} {cancellingCustomer.LastName}".Trim()) ?
                                            $"{cancellingCustomer.FirstName} {cancellingCustomer.LastName}".Trim() :
                                            $"Customer {cancellingCustomer.Id}");
                    }
                }

                rfqModels.Add(new CancelledRFQItemModel
                {
                    Id = rfq.Id,
                    RFQNumber = rfq.RfqNumber,
                    Title = rfq.Title,
                    Department = rfq.Department,
                    ClosingDate = rfq.ClosingDateUtc,
                    CancelledDate = rfq.CancelledDateUtc,
                    CancelledByUser = cancelledByUserName,
                    TotalSubmissions = submissionLookup.TryGetValue(rfq.Id, out var count) ? count : 0,
                    Description = rfq.Description
                });
            }
            model.RFQs = rfqModels;

            // Calculate summary statistics
            model.SummaryStatistics = new CancelledRFQsSummaryModel
            {
                TotalCancelledRFQs = model.FilteredCount,
                RecentlyCancelled = filteredRFQs.Count(r => r.CancelledDateUtc.HasValue &&
                    r.CancelledDateUtc.Value >= DateTime.UtcNow.AddDays(-30)),
                TotalWithSubmissions = filteredRFQs.Count(r => submissionLookup.ContainsKey(r.Id) && submissionLookup[r.Id] > 0)
            };
        }

        /// <summary>
        /// Renders a view to string for AJAX responses
        /// </summary>
        /// <param name="viewName">Name of the view</param>
        /// <param name="model">Model to pass to the view</param>
        /// <returns>Rendered HTML string</returns>
        private async Task<string> RenderViewToStringAsync(string viewName, object model)
        {
            // Support both view names and explicit paths. If a full path (starts with ~/ or contains ".cshtml") is
            // supplied, try GetView first. Otherwise fall back to FindView which searches view locations.
            ViewEngineResult viewResult;
            if (!string.IsNullOrEmpty(viewName) && (viewName.StartsWith("~/") || viewName.IndexOf(".cshtml", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                viewResult = _viewEngine.GetView(executingFilePath: null, viewPath: viewName, isMainPage: false);
                if (!viewResult.Success)
                {
                    // fallback to FindView for view name resolution
                    viewResult = _viewEngine.FindView(ControllerContext, viewName, false);
                }
            }
            else
            {
                viewResult = _viewEngine.FindView(ControllerContext, viewName, false);
            }

            if (!viewResult.Success)
            {
                throw new InvalidOperationException($"View '{viewName}' not found");
            }

            using var stringWriter = new StringWriter();
            var viewContext = new ViewContext(
                ControllerContext,
                viewResult.View,
                ViewData,
                TempData,
                stringWriter,
                new HtmlHelperOptions()
            );

            ViewData.Model = model;
            await viewResult.View.RenderAsync(viewContext);

            return stringWriter.ToString();
        }


        [HttpPost]
        public virtual async Task<IActionResult> DownloadScreeningReport()
        {
            try
            {
                var rfqReports = await GetScreeningReportsAsync();
                var format = Request.Form["Format"].ToString().ToLower();

                return format switch
                {
                    "pdf" => await GenerateScreeningPdfReport(rfqReports),
                    "excel" => await GenerateScreeningExcelReport(rfqReports),
                    "csv" => GenerateScreeningCsvReport(rfqReports),
                    _ => BadRequest("Invalid format specified")
                };
            }
            catch (Exception ex)
            {
                return BadRequest($"Error generating screening report: {ex.Message}");
            }
        }



        private async Task<IActionResult> GenerateScreeningPdfReport(List<ScreeningReportRFQModel> rfqReports)
        {
            var reportItems = new List<ScreeningReportSubmissionModel>();

            foreach (var rfq in rfqReports ?? Enumerable.Empty<ScreeningReportRFQModel>())
            {
                if (rfq.Submissions != null && rfq.Submissions.Any())
                {
                    int rowIndex = 1;
                    foreach (var sub in rfq.Submissions)
                    {
                        reportItems.Add(new ScreeningReportSubmissionModel
                        {
                            Id = sub.Id,
                            SupplierId = sub.SupplierId,
                            SupplierName = sub.SupplierName,
                            BidReference = sub.BidReference,
                            SubmittedOn = sub.SubmittedOn,
                            SubmittedOnString = sub.SubmittedOnString,
                            TotalAmount = sub.TotalAmount,
                            TotalAmountString = sub.TotalAmount.ToString("N2"),
                            Status = sub.Status,
                            Comments = sub.Comments ?? "",
                        });
                        rowIndex++;
                    }
                }
                else
                {
                    reportItems.Add(new ScreeningReportSubmissionModel
                    {
                        SupplierName = "No submissions",
                        TotalAmount = 0,
                        TotalAmountString = "0.00",
                        Comments = "",
                        Status = ""
                    });
                }
            }

            var model = new ScreeningReportModel
            {
                RFQs = rfqReports,
                TotalRFQsWithSubmissions = rfqReports.Count(r => r.Submissions != null && r.Submissions.Any()),
                TotalSubmissions = reportItems.Count
            };

            var pdfBytes = await _screeningReportPdfService.GeneratePdfReportAsync(model);
            var fileName = $"ScreeningReports_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
        }
        private async Task<IActionResult> GenerateScreeningExcelReport(List<ScreeningReportRFQModel> rfqReports)
        {
            if (rfqReports == null || !rfqReports.Any())
                return BadRequest("No screening data available.");

            // Generate Excel bytes using the dedicated service
            var excelBytes = await _screeningReportExcelService.GenerateScreeningReportExcelAsync(rfqReports);

            var fileName = $"ScreeningReports_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(
                excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }

        private IActionResult GenerateScreeningCsvReport(List<ScreeningReportRFQModel> rfqReports)
        {
            var csvContent = GenerateScreeningCsvContent(rfqReports);
            var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
            var fileName = $"ScreeningReports_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv", fileName);
        }

        private string GenerateScreeningCsvContent(List<ScreeningReportRFQModel> rfqReports)
        {
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("RFQ Number,Title,Closing Date,No,Supplier Name,Submission Date,Total Amount,Status,Comments");

            foreach (var rfq in rfqReports ?? Enumerable.Empty<ScreeningReportRFQModel>())
            {
                if (rfq.Submissions != null && rfq.Submissions.Any())
                {
                    int index = 1;
                    foreach (var sub in rfq.Submissions)
                    {
                        csv.AppendLine($"\"{rfq.RfqNumber}\",\"{rfq.Title}\",\"{rfq.ClosingDate:yyyy-MM-dd}\"," +
                                       $"\"{index}\",\"{sub.SupplierName}\",\"{sub.SubmittedOn:yyyy-MM-dd HH:mm}\"," +
                                       $"\"{sub.TotalAmount:N2}\",\"{sub.Status}\",\"{sub.Comments}\"");
                        index++;
                    }
                }
                else
                {
                    csv.AppendLine($"\"{rfq.RfqNumber}\",\"{rfq.Title}\",\"{rfq.ClosingDate:yyyy-MM-dd}\"," +
                                   $"\"\",\"No submissions\",\"\",\"\",\"\",\"\"");
                }
            }

            return csv.ToString();
        }

        private async Task<List<ScreeningReportRFQModel>> GetScreeningReportsAsync()
        {
            var reports = new List<ScreeningReportRFQModel>();
            var rfqs = await _sitaRfqRepository.Table.ToListAsync();

            foreach (var rfq in rfqs)
            {
                var submissions = await _rfqSubmissionRepository.Table
                    .Where(s => s.RFQId == rfq.Id)
                    .ToListAsync();

                var rfqModel = new ScreeningReportRFQModel
                {
                    Id = rfq.Id,
                    RfqNumber = rfq.RfqNumber,
                    Title = rfq.Title,
                    Department = rfq.Department,
                    PublicationDate = rfq.PublicationDateUtc,
                    PublicationDateString = rfq.PublicationDateUtc?.ToString("yyyy-MM-dd"),
                    ClosingDate = rfq.ClosingDateUtc,
                    ClosingDateString = rfq.ClosingDateUtc?.ToString("yyyy-MM-dd HH:mm"),
                    SubmissionCount = submissions.Count,
                    AverageBidAmount = submissions.Any() ? submissions.Average(s => s.TotalAmount) : 0,
                    AverageBidAmountString = submissions.Any() ? submissions.Average(s => s.TotalAmount).ToString("N2") : "0.00",
                    Submissions = new List<ScreeningReportSubmissionModel>()
                };

                foreach (var sub in submissions)
                {
                    var supplier = await _customerService.GetCustomerByIdAsync(sub.SupplierId);
                    var supplierName = supplier != null
                        ? (!string.IsNullOrEmpty(supplier.Company) ? supplier.Company : supplier.Username)
                        : $"Supplier ID: {sub.SupplierId}";

                    rfqModel.Submissions.Add(new ScreeningReportSubmissionModel
                    {
                        Id = sub.Id,
                        SupplierId = sub.SupplierId,
                        SupplierName = supplierName,
                        BidReference = sub.BidReference,
                        SubmittedOn = sub.SubmittedOnUtc,
                        SubmittedOnString = sub.SubmittedOnUtc?.ToString("yyyy-MM-dd HH:mm"),
                        TotalAmount = sub.TotalAmount,
                        TotalAmountString = sub.TotalAmount.ToString("N2"),
                        Status = sub.SubmissionStatus,
                        Comments = sub.InternalNotes ?? ""
                    });
                }

                reports.Add(rfqModel);
            }

            return reports.OrderByDescending(r => r.PublicationDate).ToList();
        }

       

        /// <summary>
        /// Gets the total number of suppliers (no product check, no exclusions, no province filter).
        /// </summary>
        [HttpGet]
        public virtual async Task<IActionResult> GetSuppliers(int provinceId)
        {
            // Step 1: Get Supplier Role
            var supplierRole = await _customerService.GetCustomerRoleBySystemNameAsync("Suppliers");
            if (supplierRole == null)
                return Json(new { success = false, message = "Supplier role not found." });

            // Step 2: Get all customers in Supplier role
            var suppliers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { supplierRole.Id });
            if (!suppliers.Any())
                return Json(new { success = true, totalSuppliersAvailable = 0 });

            // Step 3: Get vendor IDs linked to suppliers
            var vendorIds = suppliers
                .Where(s => s.VendorId != 0)
                .Select(s => s.VendorId)
                .Distinct()
                .ToList();
            if (!vendorIds.Any())
                return Json(new { success = true, totalSuppliersAvailable = 0 });

            // Step 4: Verify vendors exist
            var existingVendorIds = await _vendorRepository.Table
                .Where(v => vendorIds.Contains(v.Id))
                .Select(v => v.Id)
                .ToListAsync();
            if (!existingVendorIds.Any())
                return Json(new { success = true, totalSuppliersAvailable = 0 });

            // Step 5: Get target province name from custom mapping
            var targetProvinceName = GetProvinceNameById(provinceId);
            if (string.IsNullOrEmpty(targetProvinceName))
                return Json(new { success = true, totalSuppliersAvailable = 0 });

            // Step 6: Get all state provinces to map IDs to names
            var allStateProvinces = await _stateProvinceService.GetStateProvincesAsync();

            // Step 7: Filter suppliers by province name match
            var suppliersWithValidVendor = suppliers
                .Where(s => existingVendorIds.Contains(s.VendorId))
                .Where(s => s.StateProvinceId > 0) // Check if StateProvinceId is set (not 0)
                .Where(s =>
                {
                    var supplierStateProvince = allStateProvinces.FirstOrDefault(sp => sp.Id == s.StateProvinceId);
                    return supplierStateProvince != null &&
                           supplierStateProvince.Name.Equals(targetProvinceName, StringComparison.OrdinalIgnoreCase);
                })
                .ToList();

            return Json(new
            {
                success = true,
                totalSuppliersAvailable = suppliersWithValidVendor.Count
            });
        }

        ///// <summary>
        ///// Gets the count of suppliers with MAAA numbers in a province (without CSD validation)
        ///// </summary>
        ///// <param name="provinceId">The province ID (1-9 for South African provinces)</param>
        ///// <returns>JSON response with count of suppliers with MAAA numbers</returns>
        //[HttpGet]
        //public virtual async Task<IActionResult> GetTotalSuppliersAvailableByValidity(int provinceId)
        //{
        //    try
        //    {
        //        await _logger.InformationAsync($"Starting GetTotalSuppliersAvailableByValidity for province ID: {provinceId}");

        //        // Validate province ID
        //        if (provinceId <= 0 || provinceId > 9)
        //        {
        //            await _logger.WarningAsync($"Invalid province ID provided: {provinceId}");
        //            return Json(new { success = false, message = "Invalid province ID. Please provide a province ID between 1 and 9." });
        //        }

        //        // Get suppliers with MAAA numbers count (without CSD validation)
        //        var suppliersWithMaaaCount = await _supplierEvaluationService.GetEligibleSuppliersByProvince(provinceId);

        //        var provinceName = GetProvinceNameById(provinceId);

        //        await _logger.InformationAsync($"Completed GetTotalSuppliersAvailableByValidity: Found {suppliersWithMaaaCount} suppliers with MAAA numbers in {provinceName}");

        //        // Return the results
        //        return Json(new
        //        {
        //            success = true,
        //            provinceId = provinceId,
        //            provinceName = provinceName,
        //            totalSuppliersAvailable = suppliersWithMaaaCount,
        //            message = $"Found {suppliersWithMaaaCount} suppliers with MAAA numbers in {provinceName}"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.ErrorAsync($"Error in GetTotalSuppliersAvailableByValidity for province {provinceId}: {ex.Message}", ex);
        //        return Json(new { success = false, message = "An error occurred while retrieving suppliers with MAAA numbers." });
        //    }
        //}

        /// <summary>
        /// Gets all eligible suppliers in a province by checking their CSD eligibility
        /// </summary>
        /// <param name="provinceId">The province ID (1-9 for South African provinces)</param>
        /// <returns>JSON response with list of eligible suppliers</returns>
        [HttpGet]
        public virtual async Task<IActionResult> GetTotalSuppliersAvailableByValidity(int provinceId)
        {
            try
            {
                await _logger.InformationAsync($"Starting GetEligibleSuppliersByProvince for province ID: {provinceId}");

                // Validate province ID
                if (provinceId <= 0 || provinceId > 9)
                {
                    await _logger.WarningAsync($"Invalid province ID provided: {provinceId}");
                    return Json(new { success = false, message = "Invalid province ID. Please provide a province ID between 1 and 9." });
                }

                // Get eligible suppliers from the service (with full CSD validation)
                var eligibleSuppliers = await _supplierEvaluationService.GetEligibleSuppliersByProvinceAsync(provinceId);

                var provinceName = GetProvinceNameById(provinceId);

                await _logger.InformationAsync($"Completed GetEligibleSuppliersByProvince: Found {eligibleSuppliers.Count} eligible suppliers in {provinceName}");

                // Return the results
                return Json(new
                {
                    success = true,
                    provinceId = provinceId,
                    provinceName = provinceName,
                    totalEligibleSuppliers = eligibleSuppliers.Count,
                    eligibleSuppliers = eligibleSuppliers.Select(s => new
                    {
                        customerId = s.CustomerId,
                        vendorId = s.VendorId,
                        maaaNumber = s.MaaaNumber,
                        legalName = s.LegalName,
                        province = s.Province,
                        isTaxCompliant = s.IsTaxCompliant,
                        hasValidBEE = s.HasValidBEE,
                        isActive = s.IsActive
                    })
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in GetEligibleSuppliersByProvince for province {provinceId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving eligible suppliers." });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetSuppliersWithMaaaCountByProvince(int provinceId)
        {
            try
            {
                if (provinceId <= 0)
                {
                    return BadRequest(new { error = "Province ID must be greater than 0" });
                }

                var count = await _supplierEvaluationService.GetSuppliersWithMaaaCountAsync(provinceId);

                return Json(new
                {
                    success = true,
                    provinceId,
                    count
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error retrieving suppliers count with MAAA numbers for province {provinceId}", ex);
                return Json(new { success = false, error = "An error occurred while retrieving suppliers count" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPreviouslyAwardedSuppliers(int provinceId)
        {
            try
            {
                var previouslyAwardedCount = await _supplierEvaluationService.GetPreviouslyAwardedSuppliersCountAsync(provinceId);

                return Json(new
                {
                    success = true,
                    previouslyAwardedCount = previouslyAwardedCount,
                    provinceId = provinceId
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting previously awarded suppliers for province {provinceId}: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "Error loading previously awarded suppliers data"
                });
            }
        }


        /// <summary>
        /// Helper to map provinceId to province name
        /// </summary>
        private string GetProvinceNameById(int provinceId)
        {
            return provinceId switch
            {
                3 => "Gauteng",
                4 => "Mpumalanga",
                13 => "Eastern Cape",
                14 => "Free State",
                18 => "KwaZulu-Natal",
                19 => "Limpopo",
                20 => "Northern Cape",
                21 => "North West",
                22 => "Western Cape",
                _ => "" // Unknown province
            };
        }

        #endregion
    }
}
