using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Media;
using Nop.Core.Infrastructure;
using Nop.Services.Orders;
using Nop.Services.Catalog;
using Nop.Services.Media;
using Nop.Services.Logging;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Data;
using Nop.Plugin.SITA.Core.Helpers;
using Microsoft.IdentityModel.Tokens;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Represents the RFQ service implementation
    /// </summary>
    public class SupplierRFQService : ISupplierRFQService
    {
        #region Fields

        private readonly IOrderService _orderService;
        private readonly IRepository<Order> _orderRepository;
        private readonly IProductService _productService;
        private readonly IRepository<RFQNotification> _rfqNotificationRepository;
        private readonly IRepository<RFQSubmission> _rfqSubmissionRepository;
        private readonly IRepository<RFQSubmissionItem> _rfqSubmissionItemRepository;
        private readonly IRepository<RFQSubmissionDocument> _rfqSubmissionDocumentRepository;
        private readonly IRepository<RFQSubmissionPreferentialGoal> _rfqSubmissionPreferentialGoalRepository;
        private readonly IDownloadService _downloadService;
        private readonly IRFQQuestionnaireService _rfqQuestionnaireService;
        private readonly ILogger _logger;
        private readonly IPreferentialGoalCacheService _preferentialGoalCacheService;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;

        #endregion

        #region Ctor

        public SupplierRFQService(
            IOrderService orderService,
            IRepository<Order> orderRepository,
            IProductService productService,
            IRepository<RFQNotification> rfqNotificationRepository,
            IRepository<RFQSubmission> rfqSubmissionRepository,
            IRepository<RFQSubmissionItem> rfqSubmissionItemRepository,
            IRepository<RFQSubmissionDocument> rfqSubmissionDocumentRepository,
            IRepository<RFQSubmissionPreferentialGoal> rfqSubmissionPreferentialGoalRepository,
            IDownloadService downloadService,
            IRFQQuestionnaireService rfqQuestionnaireService,
            ILogger logger,
            IPreferentialGoalCacheService preferentialGoalCacheService,
            IRepository<SitaRFQ> sitaRfqRepository)
        {
            _orderService = orderService;
            _orderRepository = orderRepository;
            _productService = productService;
            _rfqNotificationRepository = rfqNotificationRepository;
            _rfqSubmissionRepository = rfqSubmissionRepository;
            _rfqSubmissionItemRepository = rfqSubmissionItemRepository;
            _rfqSubmissionDocumentRepository = rfqSubmissionDocumentRepository;
            _rfqSubmissionPreferentialGoalRepository = rfqSubmissionPreferentialGoalRepository;
            _downloadService = downloadService;
            _rfqQuestionnaireService = rfqQuestionnaireService;
            _logger = logger;
            _preferentialGoalCacheService = preferentialGoalCacheService;
            _sitaRfqRepository = sitaRfqRepository;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets all published RFQs
        /// </summary>
        public virtual async Task<IPagedList<RFQModel>> GetPublishedRFQsAsync(
            int pageIndex = 0,
            int pageSize = int.MaxValue,
            string searchTitle = null,
            string searchDepartment = null,
            string searchCategory = null,
            RFQStatus? searchStatus = null,
            DateTime? publicationDateFrom = null,
            DateTime? publicationDateTo = null,
            int supplierId = 0)
        {
            if (supplierId <= 0)
            {
                throw new ArgumentException("Supplier ID must be greater than zero", nameof(supplierId));
            }

            // Query orders that match RFQNotification entries
            var query = from notification in _rfqNotificationRepository.Table
                        join rfq in _sitaRfqRepository.Table on notification.RFQId equals rfq.Id
                        join order in _orderRepository.Table on rfq.OrderId equals order.Id
                        where (publicationDateFrom == null || order.CreatedOnUtc >= publicationDateFrom) &&
                              (publicationDateTo == null || order.CreatedOnUtc <= publicationDateTo) &&
                              (notification.SupplierId == supplierId) && rfq.StatusId == (int)RfqStatus.Published
                        select order;

            // Apply pagination
            var orders = await query
                .OrderBy(order => order.CreatedOnUtc) // Optional: Add ordering for consistent results
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var rfqs = new List<RFQModel>();
            foreach (var order in orders)
            {
                rfqs.Add(await ConvertOrderToRFQAsync(order, supplierId));
            }

            // Apply additional filtering in memory (if necessary)
            if (!string.IsNullOrEmpty(searchTitle))
                rfqs = rfqs.Where(r => r.Title?.Contains(searchTitle, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(searchDepartment))
                rfqs = rfqs.Where(r => r.Department?.Contains(searchDepartment, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (!string.IsNullOrEmpty(searchCategory))
                rfqs = rfqs.Where(r => r.Category?.Contains(searchCategory, StringComparison.OrdinalIgnoreCase) == true).ToList();

            if (searchStatus.HasValue)
                rfqs = rfqs.Where(r => r.Status == searchStatus.Value).ToList();

            return new PagedList<RFQModel>(rfqs, pageIndex, pageSize);
        }

        /// <summary>
        /// Gets newly published RFQs (within last 30 days)
        /// </summary>
        public virtual async Task<IPagedList<RFQModel>> GetNewlyPublishedRFQsAsync(int pageIndex = 0, int pageSize = 20, int supplierId = 0)
        {
            var fromDate = DateTime.UtcNow.AddDays(-30);
            return await GetPublishedRFQsAsync(pageIndex, pageSize, publicationDateFrom: fromDate, searchStatus: RFQStatus.New, supplierId: supplierId);
        }

        /// <summary>
        /// Gets an RFQ by identifier
        /// </summary>
        public virtual async Task<RFQModel> GetRFQByIdAsync(int rfqId, int? supplierId)
        {
            var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);
            var order = await _orderService.GetOrderByIdAsync(rfq.OrderId);
            return order != null ? await ConvertOrderToRFQAsync(order, supplierId) : null;
        }

        /// <summary>
        /// Gets RFQs by status
        /// </summary>
        public virtual async Task<IPagedList<RFQModel>> GetRFQsByStatusAsync(RFQStatus status, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            return await GetPublishedRFQsAsync(pageIndex, pageSize, searchStatus: status);
        }

        /// <summary>
        /// Gets RFQ submissions by supplier - Updated to query actual database
        /// </summary>
        public virtual async Task<IPagedList<RFQSubmissionModel>> GetRFQSubmissionsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var submissions = await _rfqSubmissionRepository.GetAllAsync(query =>
                query.Where(s => s.SupplierId == supplierId));

            var models = new List<RFQSubmissionModel>();
            foreach (var submission in submissions)
            {
                models.Add(await MapToSubmissionModelAsync(submission));
            }

            return new PagedList<RFQSubmissionModel>(models, pageIndex, pageSize);
        }

        /// <summary>
        /// Gets pending RFQ submissions by supplier
        /// </summary>
        public virtual async Task<IPagedList<RFQSubmissionModel>> GetPendingRFQSubmissionsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var allSubmissions = await GetRFQSubmissionsBySupplierAsync(supplierId, 0, int.MaxValue);
            var pendingSubmissions = allSubmissions.Where(s => s.Status == SubmissionStatus.Draft || s.Status == SubmissionStatus.UnderReview).ToList();
            return new PagedList<RFQSubmissionModel>(pendingSubmissions, pageIndex, pageSize);
        }

        /// <summary>
        /// Gets submitted RFQ bids by supplier
        /// </summary>
        public virtual async Task<IPagedList<RFQSubmissionModel>> GetSubmittedRFQBidsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var allSubmissions = await GetRFQSubmissionsBySupplierAsync(supplierId, 0, int.MaxValue);
            var submittedBids = allSubmissions.Where(s => s.Status == SubmissionStatus.Submitted ||
                                                         s.Status == SubmissionStatus.Accepted ||
                                                         s.Status == SubmissionStatus.Rejected).ToList();
            return new PagedList<RFQSubmissionModel>(submittedBids, pageIndex, pageSize);
        }

        /// <summary>
        /// Gets submitted bids with RFQ data for display in submitted bids page
        /// </summary>
        public virtual async Task<IPagedList<RFQModel>> GetSubmittedBidsWithRFQDataAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            // Query submitted RFQ submissions and join with orders to get RFQ data
            var query = from submission in _rfqSubmissionRepository.Table
                        join rfq in _sitaRfqRepository.Table on submission.RFQId equals rfq.Id
                        join order in _orderRepository.Table on rfq.OrderId equals order.Id
                        where submission.SupplierId == supplierId &&
                              submission.SubmissionStatus == "Submitted"
                        select new { Submission = submission, Order = order };

            var results = await query.ToListAsync();
            var submittedBidsRFQs = new List<RFQModel>();

            foreach (var result in results)
            {
                var rfqModel = await ConvertOrderToRFQAsync(result.Order, supplierId);
                // Mark this RFQ as having a submitted bid
                rfqModel.HasSubmittedBid = true;
                rfqModel.SubmissionDate = result.Submission.CreatedOnUtc;
                rfqModel.BidReference = result.Submission.BidReference;
                submittedBidsRFQs.Add(rfqModel);
            }

            return new PagedList<RFQModel>(submittedBidsRFQs, pageIndex, pageSize);
        }

        /// <summary>
        /// Submits an RFQ bid - Updated to work with actual database
        /// </summary>
        public virtual async Task<bool> SubmitRFQBidAsync(RFQSubmissionModel submission)
        {
            try
            {
                // Get the existing draft submission
                var existingSubmission = await GetDraftSubmissionEntityAsync(submission.RFQId, submission.SupplierId);
                if (existingSubmission != null)
                {
                    // Update the submission with final data before submitting
                    existingSubmission.TotalAmount = submission.QuotedPrice;
                    existingSubmission.DeliveryTimeframe = submission.DeliveryTimeframe;
                    existingSubmission.InternalNotes = submission.ProposalNotes;
                    existingSubmission.AcceptTermsConditions = !string.IsNullOrEmpty(submission.Terms);
                    existingSubmission.AcceptAllSpecialConditions = submission.AcceptAllSpecialConditions;
                    existingSubmission.NonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty;
                    existingSubmission.AlternativeSolution = submission.AlternativeSolution ?? string.Empty;
                    existingSubmission.LastModifiedOnUtc = DateTime.UtcNow;

                    // Save the updated data
                    await _rfqSubmissionRepository.UpdateAsync(existingSubmission);

                    // Now submit the bid
                    return await SubmitBidFinalAsync(existingSubmission.Id);
                }
                return false;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error submitting RFQ bid: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Updates an RFQ submission
        /// </summary>
        public virtual async Task<bool> UpdateRFQSubmissionAsync(RFQSubmissionModel submission)
        {
            // This would be implemented when we add the database entities
            await Task.CompletedTask;
            return true;
        }

        /// <summary>
        /// Withdraws an RFQ submission
        /// </summary>
        public virtual async Task<bool> WithdrawRFQSubmissionAsync(int submissionId, int supplierId)
        {
            // This would be implemented when we add the database entities
            await Task.CompletedTask;
            return true;
        }

        /// <summary>
        /// Checks if supplier has already submitted a bid for an RFQ
        /// </summary>
        public virtual async Task<bool> HasSupplierSubmittedBidAsync(int rfqId, int supplierId)
        {
            // This would be implemented when we add the database entities
            await Task.CompletedTask;
            return false;
        }

        /// <summary>
        /// Gets RFQ submission by RFQ and supplier
        /// </summary>
        public virtual async Task<RFQSubmissionModel> GetRFQSubmissionAsync(int rfqId, int supplierId)
        {
            // This would be implemented when we add the database entities
            await Task.CompletedTask;
            return null;
        }

        /// <summary>
        /// Gets RFQ categories
        /// </summary>
        public virtual async Task<IList<string>> GetRFQCategoriesAsync()
        {
            await Task.CompletedTask;
            return new List<string>
            {
                "IT Services",
                "Construction",
                "Consulting",
                "Equipment & Supplies",
                "Professional Services",
                "Maintenance & Repairs",
                "Software Development",
                "Training & Education",
                "Transportation",
                "Healthcare Services"
            };
        }

        /// <summary>
        /// Gets departments
        /// </summary>
        public virtual async Task<IList<string>> GetDepartmentsAsync()
        {
            await Task.CompletedTask;
            return new List<string>
            {
                "Department of Agriculture",
                "Department of Health",
                "Department of Education",
                "Department of Transport",
                "Department of Justice",
                "Department of Finance",
                "Department of Energy",
                "Department of Environment",
                "Department of Defense",
                "Department of Social Services"
            };
        }

        /// <summary>
        /// Acknowledges an RFQ for a supplier
        /// </summary>
        public virtual async Task<bool> AcknowledgeRFQAsync(int rfqId, int supplierId)
        {
            try
            {
                // Check if already acknowledged
                var notification = await _rfqNotificationRepository.Table
                .FirstOrDefaultAsync(n => n.RFQId == rfqId &&
                                        n.NotificationType == "RFQ Sent" &&
                                        n.SupplierId == supplierId);

                if (notification != null)
                {
                    notification.IsAcknowledged = true;
                    notification.AcknowledgedOnUtc = DateTime.UtcNow;
                    await _rfqNotificationRepository.UpdateAsync(notification);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Checks if supplier has acknowledged an RFQ
        /// </summary>
        public virtual async Task<bool> HasSupplierAcknowledgedRFQAsync(int rfqId, int supplierId)
        {
            var notification = await _rfqNotificationRepository.Table
                .FirstOrDefaultAsync(n => n.RFQId == rfqId &&
                                        n.NotificationType == "RFQ Sent" &&
                                        n.SupplierId == supplierId &&
                                        n.IsAcknowledged);

            return notification != null;
        }

        /// <summary>
        /// Gets acknowledged RFQs for a supplier (pending submissions)
        /// </summary>
        public virtual async Task<IPagedList<RFQModel>> GetAcknowledgedRFQsBySupplierAsync(int supplierId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            // Query RFQs where:
            // 1. Notification exists for this supplier and IsAcknowledged = true
            // 2. No RFQSubmission OR RFQSubmission.SubmissionStatus != "Submitted"
            // 3. RFQ is still open (CreatedOnUtc + 30 days > now)
            var query = from notification in _rfqNotificationRepository.Table
                        join rfq in _sitaRfqRepository.Table on notification.RFQId equals rfq.Id
                        join order in _orderRepository.Table on rfq.OrderId equals order.Id
                        where notification.SupplierId == supplierId &&
                              notification.IsAcknowledged &&
                              notification.NotificationType == "RFQ Sent"
                        orderby order.CreatedOnUtc descending // Show most recent first
                        select new { Order = order, RFQId = notification.RFQId };

            var results = await query.ToListAsync();
            var acknowledgedRFQs = new List<RFQModel>();

            foreach (var result in results)
            {
                // Check if supplier has submitted a bid
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(s => s.RFQId == result.RFQId && s.SupplierId == supplierId);

                // Only include if no submission or submission status is not "Submitted"
                if (submission == null || submission.SubmissionStatus != "Submitted")
                {
                    var rfqModel = await ConvertOrderToRFQAsync(result.Order, supplierId);
                    acknowledgedRFQs.Add(rfqModel);
                }
            }

            return new PagedList<RFQModel>(acknowledgedRFQs, pageIndex, pageSize);
        }

        /// <summary>
        /// Creates a notification for an RFQ
        /// </summary>
        public virtual async Task CreateNotificationAsync(int rfqId, string notificationType)
        {
            var notification = new RFQNotification
            {
                RFQId = rfqId,
                NotificationType = notificationType,
                IsAcknowledged = false,
                CreatedOnUtc = DateTime.UtcNow
            };

            await _rfqNotificationRepository.InsertAsync(notification);
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Converts an order to an RFQ model
        /// </summary>
        /// <param name="order">Order</param>
        /// <returns>RFQ model</returns>
        protected virtual async Task<RFQModel> ConvertOrderToRFQAsync(Order order)
        {
            return await ConvertOrderToRFQAsync(order, null);
        }

        /// <summary>
        /// Converts an order to an RFQ model with supplier context
        /// </summary>
        /// <param name="order">Order</param>
        /// <param name="supplierId">Supplier ID for context-specific data</param>
        /// <returns>RFQ model</returns>
        protected virtual async Task<RFQModel> ConvertOrderToRFQAsync(Order order, int? supplierId)
        {
            var rfq = await _sitaRfqRepository.Table.FirstOrDefaultAsync(r => r.OrderId == order.Id);
            var orderItems = await _orderService.GetOrderItemsAsync(order.Id);
            var rfqOrderItems = new List<RFQOrderItemModel>();

            foreach (var orderItem in orderItems)
            {
                var product = await _productService.GetProductByIdAsync(orderItem.ProductId);
                if (product != null)
                {
                    rfqOrderItems.Add(new RFQOrderItemModel
                    {
                        Id = orderItem.Id,
                        ProductName = product.Name,
                        ProductSku = product.Sku,
                        Quantity = orderItem.Quantity,
                        UnitOfMeasure = "Units", // Default unit
                        ProductSpecifications = product.ShortDescription ?? product.FullDescription ?? string.Empty,
                        UnitPrice = orderItem.UnitPriceExclTax,
                        TotalPrice = orderItem.PriceExclTax,
                        ProductCategory = "General" // Default category for now
                    });
                }
            }

            // Helper function to extract values from checkout attributes
            string GetFromCheckoutAttributes(Order order, string propertyName)
            {
                if (string.IsNullOrEmpty(order.CheckoutAttributeDescription))
                    return string.Empty;

                // Split the data into individual records using <br /> as the separator
                var records = order.CheckoutAttributeDescription.Split(new[] { "<br />" }, StringSplitOptions.RemoveEmptyEntries);

                foreach (var record in records)
                {
                    // Split each record into key and value using : as the separator
                    var keyValue = record.Split(new[] { ":" }, 2, StringSplitOptions.RemoveEmptyEntries);
                    if (keyValue.Length == 2 && keyValue[0].Trim().Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                    {
                        return keyValue[1].Trim();
                    }
                }

                return string.Empty;
            }

            var department = GetFromCheckoutAttributes(order, "Department");
            var description = GetFromCheckoutAttributes(order, "RFQ description");
            var specialConditions = GetFromCheckoutAttributes(order, "Special Conditions");
            var approvedBudget = RFQUtils.GetFromCheckoutAttributes(order, "Approved Budget");

            // Check acknowledgment status
            var acknowledgmentNotification = await _rfqNotificationRepository.Table
                    .Where(n => n.RFQId == rfq.Id &&
                               n.NotificationType == "RFQ Sent" &&
                               n.SupplierId == supplierId && n.IsAcknowledged)
                    .FirstOrDefaultAsync();

            // Check if supplier has submitted a bid (if supplierId provided)
            bool hasSubmittedBid = false;
            if (supplierId.HasValue)
            {
                var submission = await _rfqSubmissionRepository.Table
                    .FirstOrDefaultAsync(s => s.RFQId == rfq.Id && s.SupplierId == supplierId.Value);
                hasSubmittedBid = submission != null && submission.SubmissionStatus == "Submitted";
            }

            return new RFQModel
            {
                Id = rfq.Id,
                Title = $"{rfq.RfqNumber} - {description ?? order.Id.ToString()}",
                Description = !string.IsNullOrEmpty(description) ? description : $"Request for quotation based on order #{order.Id}",
                ReferenceNumber = rfq.RfqNumber ?? order.Id.ToString(),
                Department = !string.IsNullOrEmpty(department) ? department : "N/A", // Default if not found
                PublicationDate = rfq?.PublicationDateUtc ?? DateTime.UtcNow,
                ClosingDate = rfq?.ClosingDateUtc ?? DateTime.UtcNow.AddDays(30),
                EstimatedValue = RFQUtils.ParseCheckoutAttributeDecimal(approvedBudget),
                Status = (acknowledgmentNotification != null && acknowledgmentNotification.IsAcknowledged) ? RFQStatus.Acknowledged : RFQStatus.New,
                Category = "RFB 740",
                IsUrgent = false,
                ContactPerson = "Procurement Officer",
                ContactEmail = "procurement@sita.co.za",
                Documents = string.Empty,
                IsAcknowledged = acknowledgmentNotification?.IsAcknowledged == true,
                AcknowledgedOnUtc = acknowledgmentNotification?.AcknowledgedOnUtc,
                HasSubmittedBid = hasSubmittedBid,
                CreatedOnUtc = order.CreatedOnUtc,
                UpdatedOnUtc = order.CreatedOnUtc,
                OrderItems = rfqOrderItems,
                SpecialConditions = specialConditions,
            };
        }

        #region Phase 2: Enhanced Bid Submission Methods

        /// <summary>
        /// Gets or creates a draft submission ID for initialization (doesn't overwrite existing data)
        /// </summary>
        public virtual async Task<int> GetOrCreateDraftSubmissionIdAsync(int rfqId, int supplierId)
        {
            var submission = await GetDraftSubmissionEntityAsync(rfqId, supplierId);

            if (submission == null)
            {
                submission = new RFQSubmission
                {
                    RFQId = rfqId,
                    SupplierId = supplierId,
                    BidReference = await GenerateBidReferenceAsync(),
                    IsDraft = true,
                    CreatedOnUtc = DateTime.UtcNow,
                    SubmissionStatus = "Draft",
                    NonAcceptedConditions = string.Empty,
                    AlternativeSolution = string.Empty,
                    AcceptAllSpecialConditions = false
                };
                await _rfqSubmissionRepository.InsertAsync(submission);
            }
            return submission.Id;
        }

        /// <summary>
        /// Creates or updates a draft submission with wizard data
        /// </summary>
        public virtual async Task<int> CreateOrUpdateDraftAsync(BidSubmissionWizardModel model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            var submission = await GetDraftSubmissionEntityAsync(model.RFQId, model.SupplierId);

            if (submission == null)
            {
                submission = new RFQSubmission
                {
                    RFQId = model.RFQId,
                    SupplierId = model.SupplierId,
                    BidReference = await GenerateBidReferenceAsync(),
                    IsDraft = true,
                    CreatedOnUtc = DateTime.UtcNow,
                    SubmissionStatus = SubmissionStatusConstants.Draft,
                    NonAcceptedConditions = string.Empty,
                    AlternativeSolution = string.Empty,
                    AcceptAllSpecialConditions = false,
					ForexDesc = "This is a test check"

				};
                await _rfqSubmissionRepository.InsertAsync(submission);
            }

            // Update fields from wizard model
            submission.LastModifiedOnUtc = DateTime.UtcNow;
            submission.TotalAmount = model.TotalQuotedPrice;
            submission.InternalNotes = model.ProposalNotes;
            submission.AcceptTermsConditions = model.AcceptTermsAndConditions;
            submission.DeliveryTimeframe = model.DeliveryTimeframe;
            submission.ForexDesc = model.ForexDesc;

			// Update special conditions fields
			if (model.CurrentStep == 3)
            {
                submission.AcceptAllSpecialConditions = model.AcceptAllSpecialConditions;
                submission.NonAcceptedConditions = model.NonAcceptedConditions ?? string.Empty;
                submission.AlternativeSolution = model.AlternativeSolution ?? string.Empty;
            }

            // Save/Update the submission first to ensure we have a valid ID
            await _rfqSubmissionRepository.UpdateAsync(submission);

            // Save individual order item prices - Only if OrderItems has data with pricing
            if (model.OrderItems != null && model.OrderItems.Any())
            {


                // Check if any order item has pricing data - only save if we have pricing information
                var orderItemsWithPricing = model.OrderItems.Where(oi => oi.UnitPrice.HasValue && oi.UnitPrice.Value > 0).ToList();

                if (orderItemsWithPricing.Any())
                {
                    // Get existing submission items for update/insert logic
                    var existingItems = await _rfqSubmissionItemRepository.GetAllAsync(query =>
                        query.Where(item => item.RFQSubmissionId == submission.Id));


                    // Update or insert submission items using repository
                    var submissionItems = new List<RFQSubmissionItem>();
                    foreach (var orderItem in orderItemsWithPricing)
                    {
                        // Check if submission item already exists for this order item
                        var existingItem = existingItems.FirstOrDefault(ei => ei.RFQItemId == orderItem.OrderItemId);

                        if (existingItem != null)
                        {
                            // Update existing item
                            existingItem.UnitPrice = orderItem.UnitPrice ?? 0;
                            existingItem.Quantity = orderItem.Quantity;
                            existingItem.LineTotal = (orderItem.UnitPrice ?? 0) * orderItem.Quantity;

                            try
                            {
                                await _rfqSubmissionItemRepository.UpdateAsync(existingItem);
                                submissionItems.Add(existingItem);
                            }
                            catch (Exception ex)
                            {
                                await _logger.ErrorAsync($"Error updating submission item: {ex.Message}", ex);
                                throw;
                            }
                        }
                        else
                        {
                            // Create new item
                            var submissionItem = new RFQSubmissionItem
                            {
                                RFQSubmissionId = submission.Id,
                                RFQItemId = orderItem.OrderItemId,
                                UnitPrice = orderItem.UnitPrice ?? 0,
                                Quantity = orderItem.Quantity,
                                LineTotal = (orderItem.UnitPrice ?? 0) * orderItem.Quantity,
                                VatInd = orderItem.VatInd
                            };

                            try
                            {
                                await _rfqSubmissionItemRepository.InsertAsync(submissionItem);
                                submissionItems.Add(submissionItem);
                            }
                            catch (Exception ex)
                            {
                                await _logger.ErrorAsync($"Error inserting submission item: {ex.Message}", ex);
                                throw;
                            }
                        }
                    }

                    // Recalculate total from items if needed
                    if (model.TotalQuotedPrice == 0 && submissionItems.Any())
                    {
                        submission.TotalAmount = submissionItems.Sum(i => i.LineTotal);
                        model.TotalQuotedPrice = submission.TotalAmount;
                        // Update submission with recalculated total
                        await _rfqSubmissionRepository.UpdateAsync(submission);
                    }
                }

            }

            return submission.Id;
        }

        /// <summary>
        /// Loads questionnaire data for bid submission wizard
        /// </summary>
        public virtual async Task LoadQuestionnaireDataAsync(BidSubmissionWizardModel model, int submissionId)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                // For now, load the first available questionnaire (as per user requirements)
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync("RFQDisclosure");
                var questionnaire = questionnaires.FirstOrDefault();

                if (questionnaire != null)
                {
                    model.QuestionnaireId = questionnaire.Id;

                    // Get questions for this questionnaire
                    var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id);
                    model.DisclosureQuestions = questions.ToList();

                    // Store questionnaire object for each question (for view access)
                    foreach (var question in model.DisclosureQuestions)
                    {
                        question.RFQQuestionnaire = questionnaire;
                    }

                    // Load existing responses if any
                    var responses = await _rfqQuestionnaireService.GetResponsesAsync("RFQSubmission", submissionId);
                    model.DisclosureResponses = responses.ToDictionary(r => r.RFQQuestionId.ToString(), r => r.ResponseValue ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading questionnaire data: {ex.Message}", ex);
                // Initialize empty collections on error
                model.DisclosureQuestions = new List<RFQQuestion>();
                model.DisclosureResponses = new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// Loads clauses questionnaire data for bid submission wizard
        /// </summary>
        public virtual async Task LoadClausesQuestionnaireDataAsync(BidSubmissionWizardModel model, int submissionId)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                // Load the first available clauses questionnaire
                var questionnaires = await _rfqQuestionnaireService.GetRFQQuestionnairesByTypeAsync("RFQClauses");
                var questionnaire = questionnaires.FirstOrDefault();

                if (questionnaire != null)
                {
                    model.ClausesQuestionnaireId = questionnaire.Id;

                    // Get questions for this questionnaire
                    var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id);
                    model.ClausesQuestions = questions.ToList();

                    // Store questionnaire object for each question (for view access)
                    foreach (var question in model.ClausesQuestions)
                    {
                        question.RFQQuestionnaire = questionnaire;
                    }

                    // Load existing responses if any
                    var responses = await _rfqQuestionnaireService.GetResponsesAsync("RFQSubmission", submissionId);
                    model.ClausesResponses = responses.ToDictionary(r => r.RFQQuestionId.ToString(), r => r.ResponseValue ?? string.Empty);
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading clauses questionnaire data: {ex.Message}", ex);
                // Initialize empty collections on error
                model.ClausesQuestions = new List<RFQQuestion>();
                model.ClausesResponses = new Dictionary<string, string>();
            }
        }

        /// <summary>
        /// Gets a draft submission for editing
        /// </summary>
        public virtual async Task<RFQSubmissionModel> GetDraftSubmissionAsync(int rfqId, int supplierId)
        {
            var submission = await GetDraftSubmissionEntityAsync(rfqId, supplierId);
            return submission != null ? await MapToSubmissionModelAsync(submission) : null;
        }

        /// <summary>
        /// Saves a bid document using NopCommerce Download entity
        /// </summary>
        public virtual async Task<int> SaveBidDocumentAsync(int submissionId, byte[] fileContent, string fileName,
            string contentType, string documentType, string description, bool isRequired = false)
        {
            if (fileContent == null || fileContent.Length == 0)
                throw new ArgumentException("File content cannot be empty", nameof(fileContent));

            try
            {
                // Create Download entity
                var download = new Download
                {
                    DownloadGuid = Guid.NewGuid(),
                    UseDownloadUrl = false,
                    DownloadBinary = fileContent,
                    ContentType = contentType,
                    Filename = System.IO.Path.GetFileNameWithoutExtension(fileName),
                    Extension = System.IO.Path.GetExtension(fileName)?.ToLowerInvariant(),
                    IsNew = true
                };

                await _downloadService.InsertDownloadAsync(download);

                // Create document reference
                var document = new RFQSubmissionDocument
                {
                    RFQSubmissionId = submissionId,
                    DownloadId = download.Id,
                    DocumentType = documentType,
                    DocumentCategory = isRequired ? "Required" : "Supporting",
                    IsRequired = isRequired,
                    Description = description,
                    UploadedOnUtc = DateTime.UtcNow
                };

                await _rfqSubmissionDocumentRepository.InsertAsync(document);
                return document.Id;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving bid document: {ex.Message}", ex);
                throw;
            }
        }

        /// <summary>
        /// Gets submission documents
        /// </summary>
        public virtual async Task<IList<RFQSubmissionDocumentModel>> GetSubmissionDocumentsAsync(int submissionId)
        {
            var documents = await _rfqSubmissionDocumentRepository.GetAllAsync(query =>
                query.Where(d => d.RFQSubmissionId == submissionId));

            var models = new List<RFQSubmissionDocumentModel>();
            foreach (var doc in documents)
            {
                var download = await _downloadService.GetDownloadByIdAsync(doc.DownloadId);
                if (download != null)
                {
                    models.Add(new RFQSubmissionDocumentModel
                    {
                        Id = doc.Id,
                        RFQSubmissionId = doc.RFQSubmissionId,
                        DownloadId = doc.DownloadId,
                        DocumentType = doc.DocumentType,
                        DocumentCategory = doc.DocumentCategory,
                        IsRequired = doc.IsRequired,
                        DisplayOrder = doc.DisplayOrder,
                        Description = doc.Description,
                        UploadedOnUtc = doc.UploadedOnUtc,
                        FileName = $"{download.Filename}{download.Extension}",
                        FileSize = download.DownloadBinary?.Length ?? 0
                    });
                }
            }

            return models.OrderBy(d => d.DisplayOrder).ToList();
        }

        /// <summary>
        /// Deletes a submission document
        /// </summary>
        public virtual async Task<bool> DeleteSubmissionDocumentAsync(int documentId, int submissionId)
        {
            try
            {
                var document = await _rfqSubmissionDocumentRepository.GetByIdAsync(documentId);
                if (document == null || document.RFQSubmissionId != submissionId)
                    return false;

                // Delete the download entity
                var download = await _downloadService.GetDownloadByIdAsync(document.DownloadId);
                if (download != null)
                    await _downloadService.DeleteDownloadAsync(download);

                // Delete the document reference
                await _rfqSubmissionDocumentRepository.DeleteAsync(document);
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error deleting submission document: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Saves disclosure responses using questionnaire service
        /// </summary>
        public virtual async Task<bool> SaveDisclosureResponsesAsync(int submissionId, IList<DisclosureResponseModel> responses)
        {
            try
            {
                // Get the submission to obtain the supplier (customer) ID
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.ErrorAsync($"RFQ submission with ID {submissionId} not found");
                    return false;
                }

                foreach (var response in responses)
                {
                    // Convert DisclosureResponseModel to questionnaire response format
                    if (int.TryParse(response.QuestionKey, out var questionId))
                    {
                        // Get the question to obtain the questionnaire ID
                        var question = await _rfqQuestionnaireService.GetRFQQuestionByIdAsync(questionId);
                        if (question == null)
                        {
                            await _logger.ErrorAsync($"Question with ID {questionId} not found");
                            continue;
                        }

                        var questionResponse = new RFQQuestionResponse
                        {
                            RFQQuestionnaireId = question.RFQQuestionnaireId,
                            RFQQuestionId = questionId,
                            ContextType = "RFQSubmission",
                            ContextId = submissionId,
                            ResponseValue = response.ResponseValue ?? string.Empty,
                            RespondedOnUtc = DateTime.UtcNow,
                            RespondedByCustomerId = submission.SupplierId
                        };

                        await _rfqQuestionnaireService.SaveResponseAsync(questionResponse);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving disclosure responses: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Gets disclosure responses for a submission using questionnaire service
        /// </summary>
        public virtual async Task<IList<DisclosureResponseModel>> GetDisclosureResponsesAsync(int submissionId)
        {
            try
            {
                var responses = await _rfqQuestionnaireService.GetResponsesAsync("RFQSubmission", submissionId);

                // Get all questions for mapping
                var questionIds = responses.Select(r => r.RFQQuestionId).Distinct().ToList();
                var questions = new Dictionary<int, RFQQuestion>();

                foreach (var questionId in questionIds)
                {
                    var question = await _rfqQuestionnaireService.GetRFQQuestionByIdAsync(questionId);
                    if (question != null)
                    {
                        questions[questionId] = question;
                    }
                }

                return responses.Select(r => new DisclosureResponseModel
                {
                    Id = r.Id,
                    RFQSubmissionId = submissionId,
                    QuestionKey = r.RFQQuestionId.ToString(),
                    QuestionText = questions.ContainsKey(r.RFQQuestionId) ? questions[r.RFQQuestionId].QuestionText : string.Empty,
                    ResponseValue = r.ResponseValue,
                    ResponseType = questions.ContainsKey(r.RFQQuestionId) ? questions[r.RFQQuestionId].QuestionType : "text",
                    IsRequired = questions.ContainsKey(r.RFQQuestionId) ? questions[r.RFQQuestionId].IsRequired : false,
                    DisplayOrder = questions.ContainsKey(r.RFQQuestionId) ? questions[r.RFQQuestionId].DisplayOrder : 0
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting disclosure responses: {ex.Message}", ex);
                return new List<DisclosureResponseModel>();
            }
        }

        /// <summary>
        /// Submits a final bid (converts draft to submitted)
        /// </summary>
        public virtual async Task<bool> SubmitBidFinalAsync(int submissionId)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null || !submission.IsDraft)
                    return false;

                // Calculate total amount from submission items before submitting
                var submissionItems = await _rfqSubmissionItemRepository.GetAllAsync(query =>
                    query.Where(item => item.RFQSubmissionId == submissionId));

                if (submissionItems.Any())
                {
                    submission.TotalAmount = submissionItems.Sum(item => item.LineTotal);
                }

                // Validate submission
                // TODO: re-implement this, should not get from database.
                // var validationResult = await ValidateSubmissionAsync(submissionId);
                // if (!validationResult.IsValid)
                //     throw new InvalidOperationException($"Validation failed: {string.Join(", ", validationResult.Errors)}");

                // Finalize submission
                submission.IsDraft = false;
                submission.SubmittedOnUtc = DateTime.UtcNow;
                submission.SubmissionStatus = "Submitted";
                submission.LastModifiedOnUtc = DateTime.UtcNow;

                await _rfqSubmissionRepository.UpdateAsync(submission);
                // Log the submission
                await _logger.InformationAsync($"Bid submitted successfully: {submission.BidReference} with total amount: {submission.TotalAmount}");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error submitting final bid: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Validates a submission before final submission
        /// </summary>
        public virtual async Task<ValidationResult> ValidateSubmissionAsync(int submissionId)
        {
            var result = new ValidationResult();

            var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
            if (submission == null)
            {
                result.AddError("Submission not found");
                return result;
            }

            // Business rule validations
            if (submission.TotalAmount <= 0)
                result.AddError("Total amount must be greater than zero");

            if (!submission.AcceptTermsConditions)
                result.AddError("Terms and conditions must be accepted");

            // Check for required documents
            var documents = await GetSubmissionDocumentsAsync(submissionId);
            if (!documents.Any())
                result.AddError("At least one supporting document is required");

            // Check submission items
            var items = await GetSubmissionItemsAsync(submissionId);
            if (!items.Any())
                result.AddError("At least one line item is required");

            foreach (var item in items.Where(i => i.UnitPrice <= 0))
                result.AddError($"Unit price for item '{item.ProductName}' must be greater than zero");

            // Validate disclosure responses if disclosure form is enabled
            // TODO: Implement validation using IRFQQuestionnaireService
            try
            {
                var disclosureResponses = await GetDisclosureResponsesAsync(submissionId);
                if (disclosureResponses.Any())
                {
                    // TODO: Replace with _rfqQuestionnaireService.ValidateQuestionnaireResponsesAsync when implemented
                    // var disclosureValidation = await _rfqQuestionnaireService.ValidateQuestionnaireResponsesAsync(submission.RFQId, disclosureResponses);
                    // if (!disclosureValidation.IsValid)
                    // {
                    //     foreach (var error in disclosureValidation.Errors)
                    //     {
                    //         result.AddError(error);
                    //     }
                    // }
                }
                else
                {
                    // TODO: Check if disclosure form is required for this RFQ using new service
                    // var questionnaire = await _rfqQuestionnaireService.GetRFQQuestionnaireByTypeAsync(submission.RFQId, QuestionnaireTypes.RFQDisclosure);
                    // if (questionnaire != null && questionnaire.IsActive)
                    // {
                    //     var requiredQuestions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(questionnaire.Id, true); // required only
                    //     if (requiredQuestions.Any())
                    //     {
                    //         result.AddError("Disclosure form responses are required for this RFQ submission.");
                    //     }
                    // }
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating disclosure responses for submission {submissionId}: {ex.Message}", ex);
                result.AddError("Error validating disclosure form responses");
            }

            return result;
        }

        /// <summary>
        /// Generates a unique bid reference number
        /// </summary>
        public virtual async Task<string> GenerateBidReferenceAsync()
        {
            var date = DateTime.UtcNow;
            var dateString = date.ToString("yyyyMMdd");

            // Count submissions for today to get sequence number
            var todayCount = await _rfqSubmissionRepository.GetAllAsync(query =>
                query.Where(s => s.CreatedOnUtc.Date == date.Date));

            var sequence = (todayCount.Count() + 1).ToString("D4");
            return $"BID-{dateString}-{sequence}";
        }

        /// <summary>
        /// Gets submission items for a submission
        /// </summary>
        public virtual async Task<IList<RFQSubmissionItemModel>> GetSubmissionItemsAsync(int submissionId)
        {
            var items = await _rfqSubmissionItemRepository.GetAllAsync(query =>
                query.Where(i => i.RFQSubmissionId == submissionId));

            return items.Select(i => new RFQSubmissionItemModel
            {
                Id = i.Id,
                RFQSubmissionId = i.RFQSubmissionId,
                OrderItemId = i.RFQItemId,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity,
                LineTotal = i.LineTotal,
                ProductSku = i.ProductSku,
                ProductName = i.ProductName,
                SupplierPartNumber = i.SupplierPartNumber,
                Specifications = i.Specifications,
                LeadTimeDays = i.LeadTimeDays,
                Notes = i.Notes,
                VatInd = i.VatInd
            }).ToList();
        }

        /// <summary>
        /// Saves submission items
        /// </summary>
        public virtual async Task<bool> SaveSubmissionItemsAsync(int submissionId, IList<RFQSubmissionItemModel> items)
        {
            try
            {
                // Remove existing items
                var existingItems = await _rfqSubmissionItemRepository.GetAllAsync(query =>
                    query.Where(i => i.RFQSubmissionId == submissionId));

                foreach (var existing in existingItems)
                    await _rfqSubmissionItemRepository.DeleteAsync(existing);

                // Add new items
                foreach (var item in items)
                {
                    var entity = new RFQSubmissionItem
                    {
                        RFQSubmissionId = submissionId,
                        RFQItemId = item.OrderItemId,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        LineTotal = item.UnitPrice * item.Quantity,
                        ProductSku = item.ProductSku,
                        ProductName = item.ProductName,
                        SupplierPartNumber = item.SupplierPartNumber,
                        Specifications = item.Specifications,
                        LeadTimeDays = item.LeadTimeDays,
                        Notes = item.Notes
                    };
                    await _rfqSubmissionItemRepository.InsertAsync(entity);
                }

                // Update submission total
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission != null)
                {
                    submission.TotalAmount = items.Sum(i => i.LineTotal);
                    submission.LastModifiedOnUtc = DateTime.UtcNow;
                    await _rfqSubmissionRepository.UpdateAsync(submission);
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving submission items: {ex.Message}", ex);
                return false;
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets a draft submission entity
        /// </summary>
        private async Task<RFQSubmission> GetDraftSubmissionEntityAsync(int rfqId, int supplierId)
        {
            var submissions = await _rfqSubmissionRepository.GetAllAsync(query =>
                query.Where(s => s.RFQId == rfqId && s.SupplierId == supplierId && s.IsDraft));

            return submissions.FirstOrDefault();
        }

        /// <summary>
        /// Maps submission entity to model
        /// </summary>
        private Task<RFQSubmissionModel> MapToSubmissionModelAsync(RFQSubmission submission)
        {
            return Task.FromResult(new RFQSubmissionModel
            {
                Id = submission.Id,
                RFQId = submission.RFQId,
                SupplierId = submission.SupplierId,
                BidReference = submission.BidReference,
                QuotedPrice = submission.TotalAmount,
                TotalAmount = submission.TotalAmount,
                DeliveryTimeframe = submission.DeliveryTimeframe,
                ProposalNotes = submission.InternalNotes,
                Terms = submission.AcceptTermsConditions.ToString(),
                SubmissionStatus = submission.SubmissionStatus,
                IsDraft = submission.IsDraft,
                CreatedOnUtc = submission.CreatedOnUtc,
                SubmittedOnUtc = submission.SubmittedOnUtc,
                LastModifiedOnUtc = submission.LastModifiedOnUtc,
                // Map special conditions fields
                AcceptAllSpecialConditions = submission.AcceptAllSpecialConditions,
                NonAcceptedConditions = submission.NonAcceptedConditions ?? string.Empty,
                AlternativeSolution = submission.AlternativeSolution ?? string.Empty
            });
        }

        #endregion

        #region Submission Status Management

        /// <summary>
        /// Updates submission status with validation
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="status">New status</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if status was updated successfully
        /// </returns>
        public virtual async Task<bool> UpdateSubmissionStatusAsync(int submissionId, string status)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.WarningAsync($"RFQ submission not found: {submissionId}");
                    return false;
                }

                // Validate status
                if (!SubmissionStatusConstants.IsValid(status))
                {
                    await _logger.WarningAsync($"Invalid submission status: {status}");
                    return false;
                }

                // Check if transition is allowed
                if (!submission.CanTransitionToStatus(status))
                {
                    await _logger.WarningAsync($"Status transition not allowed from {submission.SubmissionStatus} to {status}");
                    return false;
                }

                // Update status and related fields
                submission.SubmissionStatus = status;
                submission.LastModifiedOnUtc = DateTime.UtcNow;

                // Update submission date if moving to submitted status
                if (status == SubmissionStatusConstants.Submitted && submission.SubmissionStatus != SubmissionStatusConstants.Submitted)
                {
                    submission.SubmittedOnUtc = DateTime.UtcNow;
                    submission.IsDraft = false;
                }

                await _rfqSubmissionRepository.UpdateAsync(submission);

                await _logger.InformationAsync($"RFQ submission {submissionId} status updated to {status}");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error updating submission status for {submissionId} to {status}", ex);
                return false;
            }
        }

        /// <summary>
        /// Completes a wizard step and updates status accordingly
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="step">Wizard step to complete (1-5)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step was completed successfully
        /// </returns>
        public virtual async Task<bool> CompleteWizardStepAsync(int submissionId, int step)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.WarningAsync($"RFQ submission not found: {submissionId}");
                    return false;
                }

                // Complete the step using the domain logic
                if (!submission.CompleteStep(step))
                {
                    await _logger.WarningAsync($"Cannot complete step {step} for submission {submissionId}");
                    return false;
                }

                submission.LastModifiedOnUtc = DateTime.UtcNow;
                await _rfqSubmissionRepository.UpdateAsync(submission);

                await _logger.InformationAsync($"Step {step} completed for RFQ submission {submissionId}");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error completing step {step} for submission {submissionId}", ex);
                return false;
            }
        }

        /// <summary>
        /// Validates if step transition is allowed
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <param name="targetStep">Target wizard step (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if transition is allowed
        /// </returns>
        public virtual async Task<bool> CanProgressToStepAsync(int submissionId, int targetStep)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.WarningAsync($"RFQ submission not found: {submissionId}");
                    return false;
                }

                return submission.CanProgressToStep(targetStep);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking step progression for submission {submissionId} to step {targetStep}", ex);
                return false;
            }
        }

        /// <summary>
        /// Gets the current wizard step for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the current wizard step (1-4)
        /// </returns>
        public virtual async Task<int> GetCurrentWizardStepAsync(int submissionId)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.WarningAsync($"RFQ submission not found: {submissionId}");
                    return 1; // Default to first step
                }

                return submission.GetCurrentWizardStep();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting current wizard step for submission {submissionId}", ex);
                return 1; // Default to first step
            }
        }

        /// <summary>
        /// Gets completion percentage for a submission
        /// </summary>
        /// <param name="submissionId">Submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the completion percentage (0-100)
        /// </returns>
        public virtual async Task<int> GetSubmissionCompletionPercentageAsync(int submissionId)
        {
            try
            {
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission == null)
                {
                    await _logger.WarningAsync($"RFQ submission not found: {submissionId}");
                    return 0;
                }

                return submission.GetCompletionPercentage();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting completion percentage for submission {submissionId}", ex);
                return 0;
            }
        }

        #endregion

        /// <summary>
        /// Loads saved pricing data for bid submission wizard
        /// </summary>
        public virtual async Task LoadSavedPricingAsync(BidSubmissionWizardModel model, int submissionId)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            try
            {
                // Get the submission entity and items separately using repository
                var submission = await _rfqSubmissionRepository.GetByIdAsync(submissionId);
                if (submission != null)
                {
                    var submissionItems = await _rfqSubmissionItemRepository.GetAllAsync(query =>
                        query.Where(item => item.RFQSubmissionId == submissionId));

                    if (submissionItems.Any())
                    {
                        // Update order items with saved prices
                        foreach (var orderItem in model.OrderItems)
                        {
                            var savedItem = submissionItems
                                .FirstOrDefault(si => si.RFQItemId == orderItem.OrderItemId);

                            if (savedItem != null)
                            {
                                orderItem.UnitPrice = savedItem.UnitPrice;
                                // TotalPrice is computed automatically from UnitPrice * Quantity
                            }
                        }

                        // Update total quoted price
                        model.TotalQuotedPrice = submission.TotalAmount;
                    }
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading saved pricing data: {ex.Message}", ex);
                // Continue without saved pricing on error
            }
        }

        /// <summary>
        /// Saves preferential goal claims for an RFQ submission
        /// </summary>
        public virtual async Task<bool> SavePreferentialGoalClaimsAsync(int submissionId, IList<PreferentialGoalClaimModel> goalClaims)
        {
            try
            {
                // Get existing claims for this submission
                var existingClaims = await _rfqSubmissionPreferentialGoalRepository.GetAllAsync(
                    query => query.Where(g => g.RFQSubmissionId == submissionId));

                // Delete existing claims that are not in the new list
                var existingGoalIds = existingClaims.Select(c => c.PreferentialGoalId).ToList();
                var newGoalIds = goalClaims.Select(c => c.PreferentialGoalId).ToList();
                var claimsToDelete = existingClaims.Where(c => !newGoalIds.Contains(c.PreferentialGoalId)).ToList();

                foreach (var claimToDelete in claimsToDelete)
                {
                    await _rfqSubmissionPreferentialGoalRepository.DeleteAsync(claimToDelete);
                }

                // Update or insert new claims
                foreach (var goalClaim in goalClaims)
                {
                    if (goalClaim.ClaimedPoints <= 0)
                        continue; // Skip goals with zero claimed points

                    var existingClaim = existingClaims.FirstOrDefault(c => c.PreferentialGoalId == goalClaim.PreferentialGoalId);

                    if (existingClaim != null)
                    {
                        // Update existing claim
                        existingClaim.ClaimedPoints = goalClaim.ClaimedPoints;
                        existingClaim.SubmittedOnUtc = DateTime.UtcNow;
                        await _rfqSubmissionPreferentialGoalRepository.UpdateAsync(existingClaim);
                    }
                    else
                    {
                        // Insert new claim
                        var newClaim = new RFQSubmissionPreferentialGoal
                        {
                            RFQSubmissionId = submissionId,
                            PreferentialGoalId = goalClaim.PreferentialGoalId,
                            ClaimedPoints = goalClaim.ClaimedPoints,
                            DownloadId = goalClaim.DownloadId,
                            SubmittedOnUtc = DateTime.UtcNow
                        };
                        await _rfqSubmissionPreferentialGoalRepository.InsertAsync(newClaim);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving preferential goal claims: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Gets preferential goal claims for an RFQ submission
        /// </summary>
        public virtual async Task<IList<PreferentialGoalClaimModel>> GetPreferentialGoalClaimsAsync(int submissionId)
        {
            try
            {
                var claims = await _rfqSubmissionPreferentialGoalRepository.GetAllAsync(
                    query => query.Where(g => g.RFQSubmissionId == submissionId)
                                  .OrderBy(g => g.PreferentialGoalId));

                var result = new List<PreferentialGoalClaimModel>();

                foreach (var claim in claims)
                {
                    var model = new PreferentialGoalClaimModel
                    {
                        Id = claim.Id,
                        PreferentialGoalId = claim.PreferentialGoalId,
                        ClaimedPoints = claim.ClaimedPoints,
                        DownloadId = claim.DownloadId
                    };

                    // Get evidence filename if available
                    if (claim.DownloadId.HasValue)
                    {
                        var download = await _downloadService.GetDownloadByIdAsync(claim.DownloadId.Value);
                        if (download != null)
                        {
                            model.EvidenceFileName = download.Filename;
                        }
                    }

                    result.Add(model);
                }

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting preferential goal claims: {ex.Message}", ex);
                return new List<PreferentialGoalClaimModel>();
            }
        }

        /// <summary>
        /// Saves evidence file for a preferential goal claim
        /// </summary>
        public virtual async Task<int> SavePreferentialGoalEvidenceAsync(int submissionId, int goalId, IFormFile file)
        {
            try
            {
                // Save the file using NopCommerce's download service
                var downloadService = EngineContext.Current.Resolve<Nop.Services.Media.IDownloadService>();

                byte[] fileBytes;
                using (var ms = new MemoryStream())
                {
                    await file.CopyToAsync(ms);
                    fileBytes = ms.ToArray();
                }

                var download = new Nop.Core.Domain.Media.Download
                {
                    DownloadGuid = Guid.NewGuid(),
                    UseDownloadUrl = false,
                    DownloadBinary = fileBytes,
                    ContentType = file.ContentType,
                    Filename = file.FileName,
                    Extension = Path.GetExtension(file.FileName),
                    IsNew = true
                };

                await downloadService.InsertDownloadAsync(download);

                var existingClaim = await _rfqSubmissionPreferentialGoalRepository.GetAllAsync(
                    query => query.Where(g => g.RFQSubmissionId == submissionId && g.PreferentialGoalId == goalId));

                var claim = existingClaim.FirstOrDefault();
                if (claim != null)
                {
                    // Update existing claim with evidence
                    claim.DownloadId = download.Id;
                    claim.SubmittedOnUtc = DateTime.UtcNow;
                    await _rfqSubmissionPreferentialGoalRepository.UpdateAsync(claim);

                    // Also save as RFQSubmissionDocument for consistency and audit trail
                    var document = new RFQSubmissionDocument
                    {
                        RFQSubmissionId = submissionId,
                        DownloadId = download.Id,
                        DocumentType = "PreferentialGoalEvidence",
                        DocumentCategory = "Evidence",
                        Description = $"GoalId:{goalId}",
                        IsRequired = false,
                        DisplayOrder = 0,
                        UploadedOnUtc = DateTime.UtcNow
                    };
                    await _rfqSubmissionDocumentRepository.InsertAsync(document);
                }
                else
                {
                    // Create new claim with evidence (claimed points = 0)
                    var newClaim = new RFQSubmissionPreferentialGoal
                    {
                        RFQSubmissionId = submissionId,
                        PreferentialGoalId = goalId,
                        ClaimedPoints = 0,
                        DownloadId = download.Id,
                        SubmittedOnUtc = DateTime.UtcNow
                    };
                    await _rfqSubmissionPreferentialGoalRepository.InsertAsync(newClaim);

                    // Also save as RFQSubmissionDocument
                    var document = new RFQSubmissionDocument
                    {
                        RFQSubmissionId = submissionId,
                        DownloadId = download.Id,
                        DocumentType = "PreferentialGoalEvidence",
                        DocumentCategory = "Evidence",
                        Description = $"GoalId:{goalId}",
                        IsRequired = false,
                        DisplayOrder = 0,
                        UploadedOnUtc = DateTime.UtcNow
                    };
                    await _rfqSubmissionDocumentRepository.InsertAsync(document);
                }

                return download.Id;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving preferential goal evidence: {ex.Message}", ex);
                return 0;
            }
        }

        /// <summary>
        /// Gets preferential goals metadata for an RFQ with caching (Phase 2 Enhancement)
        /// </summary>
        public virtual async Task<IList<PreferentialGoalResponseModel>> GetPreferentialGoalsWithMetadataAsync(int rfqId)
        {
            try
            {
                // Use cache service to get preferential goals for this RFQ
                var preferentialGoals = await _preferentialGoalCacheService.GetPreferentialGoalsByOrderIdAsync(rfqId);

                return preferentialGoals.Select(pg => new PreferentialGoalResponseModel
                {
                    Id = pg.Id,
                    PreferentialGoalId = pg.Id,
                    PreferentialGoal = pg.PreferentialGoal,
                    Percentage = pg.Percentage,
                    MaxPoints = pg.Points,
                    ClaimedPoints = 0, // Default to 0 since this is for metadata only
                    ClaimedPercentage = 0,
                    RequiresEvidence = !string.IsNullOrEmpty(pg.PreferentialGoal) && pg.Points > 0,
                    ValidationStatus = "Not claimed"
                }).ToList();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting preferential goals metadata for RFQ {rfqId}: {ex.Message}", ex);
                return new List<PreferentialGoalResponseModel>();
            }
        }

        /// <summary>
        /// Gets enriched preferential goal claims with all metadata (Phase 2 Enhancement)
        /// </summary>
        public virtual async Task<IList<PreferentialGoalResponseModel>> GetEnrichedPreferentialGoalClaimsAsync(int submissionId)
        {
            try
            {
                // Delegate to the cache service for enriched data
                return await _preferentialGoalCacheService.GetEnrichedPreferentialGoalResponsesAsync(submissionId);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting enriched preferential goal claims for submission {submissionId}: {ex.Message}", ex);
                return new List<PreferentialGoalResponseModel>();
            }
        }

        #endregion
    }
}
