using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Services.Pdf;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Localization;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class EvaluationReportPdfService : IEvaluationReportPdfService
    {
        #region Fields
        private readonly ILocalizationService _localizationService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;
        private readonly IWorkContext _workContext;
        private readonly IRFQEvaluationService _rfqEvaluationService;
        private readonly IRepository<RFQEvaluation> _rfqEvaluationRepository;
        private readonly ICustomerService _customerService;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<BidEvaluation> _bidEvaluationRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        #endregion

        #region Ctor
        public EvaluationReportPdfService(
            ILocalizationService localizationService,
            ISettingService settingService,
            IStoreContext storeContext,
            IWorkContext workContext,
            IRFQEvaluationService rfqEvaluationService,
            IRepository<RFQEvaluation> rfqEvaluationRepository,
            ICustomerService customerService,
            IRepository<Customer> customerRepository,
            IRepository<BidEvaluation> bidEvaluationRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository)
        {
            _localizationService = localizationService;
            _settingService = settingService;
            _storeContext = storeContext;
            _workContext = workContext;
            _rfqEvaluationService = rfqEvaluationService;
            _rfqEvaluationRepository = rfqEvaluationRepository;
            _customerService = customerService;
            _customerRepository = customerRepository;
            _bidEvaluationRepository = bidEvaluationRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
        }
        #endregion

        #region Methods

        public async Task<byte[]> GeneratePdfReportAsync(EvaluationReportsModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var store = await _storeContext.GetCurrentStoreAsync();
            var language = await _workContext.GetWorkingLanguageAsync();
            var user = await _workContext.GetCurrentCustomerAsync();
            var pdfSettings = await _settingService.LoadSettingAsync<PdfSettings>(store.Id);

            var source = new EvaluationReportSource
            {
                Language = language,
                PageSize = pdfSettings.LetterPageSizeEnabled ? PageSizes.Letter : PageSizes.A4,
                FontFamily = pdfSettings.FontFamily,
                ReportsModel = model,
                StoreUrl = store.Url?.Trim('/'),
                LogoData = null, // NO LOGO
                GeneratedBy = $"{user.FirstName} {user.LastName}"
            };

            await using var pdfStream = new MemoryStream();
            new EvaluationReportDocument(source, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        public async Task<byte[]> GenerateConsolidatedEvaluationReportAsync(int rfqId, int? bidId = null)
        {
            if (rfqId <= 0)
                throw new ArgumentException("RFQ ID must be greater than 0", nameof(rfqId));

            var store = await _storeContext.GetCurrentStoreAsync();
            var language = await _workContext.GetWorkingLanguageAsync();
            var user = await _workContext.GetCurrentCustomerAsync();
            var pdfSettings = await _settingService.LoadSettingAsync<PdfSettings>(store.Id);

            var consolidatedModel = await PrepareConsolidatedEvaluationReportModelAsync(rfqId, bidId);

            var source = new ConsolidatedEvaluationReportSource
            {
                Language = language,
                PageSize = pdfSettings.LetterPageSizeEnabled ? PageSizes.Letter : PageSizes.A4,
                FontFamily = pdfSettings.FontFamily,
                ConsolidatedReportModel = consolidatedModel,
                StoreUrl = store.Url?.Trim('/'),
                LogoData = null, // NO LOGO
                GeneratedBy = $"{user.FirstName} {user.LastName}"
            };

            await using var pdfStream = new MemoryStream();
            new ConsolidatedEvaluationReportDocument(source, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        public async Task<byte[]> GenerateAdministrativeReportAsync(int rfqId, int? bidId = null)
        {
            if (rfqId <= 0)
                throw new ArgumentException("RFQ ID must be greater than 0", nameof(rfqId));

            var consolidatedModel = await PrepareConsolidatedEvaluationReportModelAsync(rfqId, bidId);
            var reportSource = await PrepareReportSourceAsync(consolidatedModel);

            await using var pdfStream = new MemoryStream();
            new AdministrativeEvaluationReportDocument(reportSource, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        public async Task<byte[]> GenerateTechnicalReportAsync(int rfqId, int? bidId = null)
        {
            if (rfqId <= 0)
                throw new ArgumentException("RFQ ID must be greater than 0", nameof(rfqId));

            var consolidatedModel = await PrepareConsolidatedEvaluationReportModelAsync(rfqId, bidId);
            var reportSource = await PrepareReportSourceAsync(consolidatedModel);

            await using var pdfStream = new MemoryStream();
            new TechnicalEvaluationReportDocument(reportSource, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        public async Task<byte[]> GenerateSpecialConditionsReportAsync(int rfqId, int? bidId = null)
        {
            if (rfqId <= 0)
                throw new ArgumentException("RFQ ID must be greater than 0", nameof(rfqId));

            var consolidatedModel = await PrepareConsolidatedEvaluationReportModelAsync(rfqId, bidId);
            var reportSource = await PrepareReportSourceAsync(consolidatedModel);

            await using var pdfStream = new MemoryStream();
            new SpecialConditionsEvaluationReportDocument(reportSource, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        public async Task<byte[]> GeneratePricingReportAsync(int rfqId, int? bidId = null)
        {
            if (rfqId <= 0)
                throw new ArgumentException("RFQ ID must be greater than 0", nameof(rfqId));

            var consolidatedModel = await PrepareConsolidatedEvaluationReportModelAsync(rfqId, bidId);
            var reportSource = await PrepareReportSourceAsync(consolidatedModel);

            await using var pdfStream = new MemoryStream();
            new PricingEvaluationReportDocument(reportSource, _localizationService)
                .GeneratePdf(pdfStream);

            return pdfStream.ToArray();
        }

        private async Task<ConsolidatedEvaluationReportSource> PrepareReportSourceAsync(ConsolidatedEvaluationReportModel model)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var language = await _workContext.GetWorkingLanguageAsync();
            var user = await _workContext.GetCurrentCustomerAsync();
            var pdfSettings = await _settingService.LoadSettingAsync<PdfSettings>(store.Id);

            return new ConsolidatedEvaluationReportSource
            {
                Language = language,
                PageSize = pdfSettings.LetterPageSizeEnabled ? PageSizes.Letter : PageSizes.A4,
                FontFamily = pdfSettings.FontFamily,
                ConsolidatedReportModel = model,
                StoreUrl = store.Url?.Trim('/'),
                LogoData = null, // NO LOGO
                GeneratedBy = $"{user.FirstName} {user.LastName}"
            };
        }

        private async Task<ConsolidatedEvaluationReportModel> PrepareConsolidatedEvaluationReportModelAsync(int rfqId, int? bidId = null)
        {
            try
            {
                var model = new ConsolidatedEvaluationReportModel();

                var rfq = await _rfqEvaluationService.GetRFQByIdAsync(rfqId);
                if (rfq == null)
                    throw new ArgumentException($"RFQ with ID {rfqId} not found", nameof(rfqId));

                var rfqEvaluation = await _rfqEvaluationRepository.Table
                    .FirstOrDefaultAsync(e => e.RFQId == rfqId);

                var bidEvaluationsQuery = from bidEval in _bidEvaluationRepository.Table
                                          join submission in _rfqSubmissionRepository.Table
                                              on bidEval.BidSubmissionId equals submission.Id
                                          join customer in _customerRepository.Table
                                              on submission.SupplierId equals customer.Id
                                          where submission.RFQId == rfqId
                                          select new
                                          {
                                              BidEvaluation = bidEval,
                                              Submission = submission,
                                              CustomerName = customer.Company ?? customer.FirstName + " " + customer.LastName ?? $"Supplier {customer.Id}"
                                          };

                var bidEvaluationsData = await bidEvaluationsQuery.ToListAsync();

                model.RFQId = rfq.Id;
                model.RFQReference = rfq.RfqNumber;
                model.RFQTitle = rfq.Title;
                model.Department = rfq.Department;
                model.ClosingDate = rfq.ClosingDateUtc ?? DateTime.UtcNow;
                model.ProjectedBudget = rfq.ApprovedBudget ?? 0m;

                model.EvaluationStartDate = rfq.EvaluationStartedOnUtc ?? DateTime.UtcNow.AddDays(-25);
                model.EvaluationCompletionDate = rfq.EvaluationCompletedOnUtc;

                model.EvaluatorName = "System";
                if (rfq.EvaluatedBy.HasValue)
                {
                    var customer = await _customerService.GetCustomerByIdAsync(rfq.EvaluatedBy.Value);
                    model.EvaluatorName = customer != null ? customer.FirstName + " " + customer.LastName : $"Evaluator {rfq.EvaluatedBy}";
                }

                if (rfqEvaluation != null)
                {
                    model.TotalBidsReceived = rfqEvaluation.TotalSubmissions;
                    model.QualifiedBids = rfqEvaluation.PricingCompletedCount;
                    model.DisqualifiedBids = rfqEvaluation.TotalSubmissions - rfqEvaluation.PricingCompletedCount;
                    model.ProgressPercentage = rfqEvaluation.EvaluationStatus == RFQEvaluationStatus.Completed ? 100 : 75;
                }
                else
                {
                    model.TotalBidsReceived = 0;
                    model.QualifiedBids = 0;
                    model.DisqualifiedBids = 0;
                    model.ProgressPercentage = 0;
                }

                // Mark all steps complete for PDF generation
                model.IsAdministrativeStepComplete = true;
                model.IsTechnicalStepComplete = true;
                model.IsSpecialConditionsStepComplete = true;
                model.IsPricingStepComplete = true;

                // Populate results for administrative, technical, special conditions, pricing
                foreach (var bidData in bidEvaluationsData)
                {
                    var bidEval = bidData.BidEvaluation;
                    var submission = bidData.Submission;
                    var supplierName = bidData.CustomerName;

                    // Administrative
                    var adminStatus = "Pending";
                    if (bidEval.AdministrativeEvaluationDate.HasValue)
                    {
                        var isQualified = bidEval.IsCsdRegistered == true &&
                                         bidEval.IsTaxCompliant == true &&
                                         bidEval.IsRestricted == false &&
                                         string.IsNullOrEmpty(bidEval.AdminFailureReasons);

                        adminStatus = isQualified ? "Qualified" : "Disqualified";
                    }

                    model.AdministrativeResults.Add(new AdministrativeEvaluationResultModel
                    {
                        BidId = submission.Id,
                        SupplierName = supplierName,
                        BidReference = submission.BidReference ?? $"BID-{submission.Id:D3}",
                        BidAmount = submission.TotalAmount,
                        AdministrativeStatus = adminStatus,
                        CSDStatus = bidEval.IsCsdRegistered == true ? "Verified" : "Pending",
                        ComplyWithClauses = bidEval.ComplyWithClauses ?? "Pending",
                        EvaluationDate = bidEval.AdministrativeEvaluationDate,
                        CsdStatusResults = new List<CsdStatusItemModel>(),
                        ClausesResults = new List<ClauseComplianceItemModel>()
                    });

                    // Technical
                    var technicalStatus = "Pending";
                    if (bidEval.AdministrativeEvaluationDate.HasValue)
                    {
                        var passedAdminStep = bidEval.IsCsdRegistered == true &&
                                             bidEval.IsTaxCompliant == true &&
                                             bidEval.IsRestricted == false &&
                                             string.IsNullOrEmpty(bidEval.AdminFailureReasons);

                        if (passedAdminStep)
                        {
                            technicalStatus = bidEval.TechnicalEvaluationDate.HasValue && !bidEval.IsSbdDeclarationsCorrect ? "Disqualified" : "Qualified";
                        }
                        else
                        {
                            technicalStatus = "Disqualified";
                        }
                    }

                    model.TechnicalResults.Add(new TechnicalEvaluationResultModel
                    {
                        BidId = submission.Id,
                        SupplierName = supplierName,
                        BidReference = submission.BidReference ?? $"BID-{submission.Id:D3}",
                        TechnicalStatus = technicalStatus,
                        EvaluationDate = bidEval.TechnicalEvaluationDate,
                        SbdDocumentResults = new List<SbdDocumentItemModel>(),
                        TechnicalRequirementResults = new List<TechnicalRequirementItemModel>()
                    });

                    // Special Conditions
                    var specialStatus = bidEval.SpecialConditionsAccepted.HasValue
                        ? bidEval.SpecialConditionsAccepted.Value ? "Accepted" : "Rejected"
                        : "Pending";

                    model.SpecialConditionsResults.Add(new SpecialConditionsEvaluationResultModel
                    {
                        BidId = submission.Id,
                        SupplierName = supplierName,
                        BidReference = submission.BidReference ?? $"BID-{submission.Id:D3}",
                        SpecialConditionsStatus = specialStatus,
                        RejectionReason = bidEval.SpecialConditionsRejectionReason,
                        EvaluationDate = bidEval.SpecialConditionsEvaluationDate,
                        SpecialConditionItems = new List<SpecialConditionItemModel>(),
                        ContractRequirementItems = new List<ContractRequirementItemModel>()
                    });

                    // Pricing
                    model.PricingResults.Add(new PricingEvaluationResultModel
                    {
                        BidId = submission.Id,
                        SupplierName = supplierName,
                        BidReference = submission.BidReference ?? $"BID-{submission.Id:D3}",
                        TotalBidAmount = submission.TotalAmount,
                        PricingScore = bidEval.PricingScore,
                        MaxPricingScore = 100,
                        PricingPercentageScore = bidEval.PricingScore,
                        PriceRanking = bidEval.PricingScore,
                        PreferentialGoalScore = bidEval.PreferentialGoalsScore,
                        Rank = bidEval.Rank,
                        FinalScore = bidEval.FinalScore == 0 ? bidEval.PricingScore + bidEval.PreferentialGoalsScore : bidEval.FinalScore,
                        EvaluationDate = bidEval.PricingEvaluationDate,
                        PriceAnalysisItems = new List<PriceAnalysisItemModel>()
                    });
                }

                // Set final recommendation
                if (rfqEvaluation?.RecommendedSubmissionId.HasValue == true)
                {
                    var winningBid = bidEvaluationsData.FirstOrDefault(b => b.Submission.Id == rfqEvaluation.RecommendedSubmissionId.Value);
                    if (winningBid != null)
                    {
                        model.RecommendedSupplier = winningBid.CustomerName;
                        model.RecommendedBidAmount = winningBid.Submission.TotalAmount;
                        model.RecommendedSupplierFinalScore = winningBid.BidEvaluation.FinalScore;
                        model.RecommendedSupplierRank = winningBid.BidEvaluation.Rank;
                        model.RecommendationNotes = $"{winningBid.CustomerName} has been selected as the recommended supplier " +
                                                    $"with a final score of {winningBid.BidEvaluation.FinalScore:F1}.";
                    }
                }

                model.ReportGeneratedDate = DateTime.Now;
                model.GeneratedBy = "System Administrator";

                return model;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EvaluationReportPdfService - PrepareModel] ERROR: {ex.Message}");
                throw;
            }
        }

        #endregion
    }
}
