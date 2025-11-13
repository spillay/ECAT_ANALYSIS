using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Services.Customers;
using Nop.Services.Messages;
using Nop.Services.Common;
using System.Linq;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ approval service implementation
    /// </summary>
    public partial class RfqApprovalService : IRfqApprovalService
    {
        #region Fields

        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly IRfqService _rfqService;
        private readonly ICustomerService _customerService;
        private readonly IRfqNotificationService _rfqNotificationService;
        private readonly IGenericAttributeService _genericAttributeService;

        #endregion

        #region Ctor

        public RfqApprovalService(
            IRepository<SitaRFQ> rfqRepository,
            IRfqService rfqService,
            ICustomerService customerService,
            IRfqNotificationService rfqNotificationService,
            IGenericAttributeService genericAttributeService)
        {
            _rfqRepository = rfqRepository;
            _rfqService = rfqService;
            _customerService = customerService;
            _rfqNotificationService = rfqNotificationService;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Submits an RFQ for manager approval
        /// </summary>
        public virtual async Task<(bool Success, string ErrorMessage)> SubmitForApprovalAsync(int rfqId, int managerId)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return (false, "RFQ not found");

            // Validate that RFQ is in Draft or Rejected status
            if (rfq.StatusId != (int)RfqStatus.Draft && rfq.StatusId != (int)RfqStatus.Rejected)
                return (false, $"RFQ cannot be submitted for approval. Current status: {rfq.StatusId}");

            // Validate manager exists and has Manager role
            var manager = await _customerService.GetCustomerByIdAsync(managerId);
            if (manager == null)
                return (false, "Manager not found");

            var managerRoles = await _customerService.GetCustomerRolesAsync(manager);
            // Check for both "Managers" and "BuyerManager" roles
            if (!managerRoles.Any(r => 
                r.SystemName == "Managers" || r.Name == "Managers" ||
                r.SystemName == "BuyerManager" || r.Name == "BuyerManager"))
                return (false, "Selected user is not a manager");

            // Validate publication date hasn't expired
            if (rfq.PublicationDateUtc.HasValue && rfq.PublicationDateUtc.Value < DateTime.UtcNow)
                return (false, "Publication date has expired. Please update the RFQ before submitting for approval.");

            // Validate all mandatory fields are captured
            var validationResult = await ValidateMandatoryFieldsAsync(rfq);
            if (!validationResult.IsValid)
                return (false, validationResult.ErrorMessage);

            // Update RFQ status and approval fields
            rfq.StatusId = (int)RfqStatus.PendingApproval;
            rfq.SubmittedForApprovalOnUtc = DateTime.UtcNow;
            rfq.SubmittedToManagerId = managerId;
            rfq.ApprovedByManagerId = null;
            rfq.ApprovedOnUtc = null;
            rfq.RejectedOnUtc = null;
            rfq.RejectionReason = null;
            rfq.IsEditedAfterApproval = false;

            await _rfqService.UpdateRfqAsync(rfq);

            // Send email notification to manager
            await SendApprovalRequestEmailAsync(rfq, manager);

            return (true, string.Empty);
        }

        /// <summary>
        /// Approves an RFQ
        /// </summary>
        public virtual async Task<(bool Success, string ErrorMessage)> ApproveRfqAsync(int rfqId, int managerId)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return (false, "RFQ not found");

            // Validate that RFQ is in PendingApproval status
            if (rfq.StatusId != (int)RfqStatus.PendingApproval)
                return (false, $"RFQ cannot be approved. Current status: {rfq.StatusId}");

            // Validate that the manager is the one who should approve this RFQ
            if (rfq.SubmittedToManagerId != managerId)
                return (false, "You are not authorized to approve this RFQ");

            // Validate publication date hasn't expired
            if (rfq.PublicationDateUtc.HasValue && rfq.PublicationDateUtc.Value < DateTime.UtcNow)
                return (false, "Publication date has expired. Cannot approve this RFQ.");

			// Update RFQ status and approval fields
			// 20251111: Removed Temp Until Complete Solution on Buyer Portal rfq.StatusId = (int)RfqStatus.Prepared;			
			rfq.ApprovedByManagerId = managerId;
            rfq.ApprovedOnUtc = DateTime.UtcNow;
            rfq.RejectedOnUtc = null;
            rfq.RejectionReason = null;
			// FIXME: 20251111: Ensure that PublishedOnUtc is populated please fix when full solution of the Buyer is done
            if(rfq.PublicationDateUtc.Value.Year == DateTime.Today.Year 
                && rfq.PublicationDateUtc.Value.Month == DateTime.Today.Month 
                && rfq.PublicationDateUtc.Value.Day == DateTime.Today.Day
                && rfq.PublicationDateUtc.Value.Hour == DateTime.Today.Hour)
            {
				rfq.StatusId = (int)RfqStatus.Published;
				rfq.PublishedOnUtc = DateTime.UtcNow;
            }
            else
            {
				rfq.StatusId = (int)RfqStatus.Prepared;
			}


                await _rfqService.UpdateRfqAsync(rfq);

            // Send approval email to buyer
            var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
            if (buyer != null)
                await SendApprovalEmailAsync(rfq, buyer);

            return (true, string.Empty);
        }

        /// <summary>
        /// Rejects an RFQ
        /// </summary>
        public virtual async Task<(bool Success, string ErrorMessage)> RejectRfqAsync(int rfqId, int managerId, string rejectionReason)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return (false, "RFQ not found");

            // Validate that RFQ is in PendingApproval status
            if (rfq.StatusId != (int)RfqStatus.PendingApproval)
                return (false, $"RFQ cannot be rejected. Current status: {rfq.StatusId}");

            // Validate that the manager is the one who should approve this RFQ
            if (rfq.SubmittedToManagerId != managerId)
                return (false, "You are not authorized to reject this RFQ");

            // Validate rejection reason is provided
            if (string.IsNullOrWhiteSpace(rejectionReason))
                return (false, "Rejection reason is required");

            // Update RFQ status and rejection fields
            rfq.StatusId = (int)RfqStatus.Rejected;
            rfq.RejectedOnUtc = DateTime.UtcNow;
            rfq.RejectionReason = rejectionReason;
            rfq.ApprovedByManagerId = null;
            rfq.ApprovedOnUtc = null;

            await _rfqService.UpdateRfqAsync(rfq);

            // Send rejection email to buyer
            var buyer = await _customerService.GetCustomerByIdAsync(rfq.CreatedBy);
            if (buyer != null)
                await SendRejectionEmailAsync(rfq, buyer, rejectionReason);

            return (true, string.Empty);
        }

        /// <summary>
        /// Gets all pending approval RFQs for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetPendingApprovalsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.StatusId == (int)RfqStatus.PendingApproval && r.SubmittedToManagerId == managerId)
                .OrderByDescending(r => r.SubmittedForApprovalOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Gets all approved RFQs for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetApprovedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.ApprovedByManagerId == managerId && r.StatusId == (int)RfqStatus.Prepared)
                .OrderByDescending(r => r.ApprovedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Gets all rejected RFQs for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetRejectedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.StatusId == (int)RfqStatus.Rejected && r.SubmittedToManagerId == managerId)
                .OrderByDescending(r => r.RejectedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Gets all published RFQs for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetPublishedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.ApprovedByManagerId == managerId && r.StatusId == (int)RfqStatus.Published)
                .OrderByDescending(r => r.PublishedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Gets all cancelled RFQs for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetCancelledRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.ApprovedByManagerId == managerId && r.StatusId == (int)RfqStatus.Canceled)
                .OrderByDescending(r => r.CancelledDateUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Gets all RFQs under evaluation for a specific manager
        /// </summary>
        public virtual async Task<IPagedList<SitaRFQ>> GetRfqsUnderEvaluationForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table
                .Where(r => r.ApprovedByManagerId == managerId && 
                           (r.StatusId == (int)RfqStatus.PendingEvaluation || 
                            r.StatusId == (int)RfqStatus.EvaluationInProgress || 
                            r.StatusId == (int)RfqStatus.Evaluated))
                .OrderByDescending(r => r.EvaluationStartedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Validates if a buyer can submit an RFQ for approval
        /// </summary>
        public virtual async Task<(bool IsValid, string ErrorMessage)> ValidateSubmitForApprovalAsync(int rfqId, int buyerId)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return (false, "RFQ not found");

            // Check if buyer owns this RFQ
            if (rfq.CreatedBy != buyerId)
                return (false, "You are not authorized to submit this RFQ");

            // Check if buyer is linked to a manager
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            var managerIdAttribute = await _genericAttributeService.GetAttributeAsync<int?>(buyer, SitaCustomerAttributeNames.ManagerId);
            
            if (!managerIdAttribute.HasValue || managerIdAttribute.Value == 0)
                return (false, "You must be linked to a manager in order to submit the RFQ for approval. Your manager must register on the system.");

            // Validate manager exists and has Manager role
            var manager = await _customerService.GetCustomerByIdAsync(managerIdAttribute.Value);
            if (manager == null)
                return (false, "Your assigned manager was not found. Please update your profile with the correct manager.");

            // Validate publication date
            if (rfq.PublicationDateUtc.HasValue && rfq.PublicationDateUtc.Value < DateTime.UtcNow)
                return (false, "Publication date has expired. Please update the RFQ before submitting for approval.");

            // Validate mandatory fields
            var validationResult = await ValidateMandatoryFieldsAsync(rfq);
            if (!validationResult.IsValid)
                return (false, validationResult.ErrorMessage);

            return (true, string.Empty);
        }

        /// <summary>
        /// Checks if a buyer has any pending or draft RFQs (one RFQ at a time rule)
        /// </summary>
        public virtual async Task<bool> HasPendingOrDraftRfqsAsync(int buyerId, int? excludeRfqId = null)
        {
            var query = _rfqRepository.Table
                .Where(r => r.CreatedBy == buyerId && 
                           (r.StatusId == (int)RfqStatus.Draft || 
                            r.StatusId == (int)RfqStatus.PendingApproval || 
                            r.StatusId == (int)RfqStatus.Prepared ||
                            r.StatusId == (int)RfqStatus.Rejected));

            if (excludeRfqId.HasValue)
                query = query.Where(r => r.Id != excludeRfqId.Value);

            return await query.AnyAsync();
        }

        /// <summary>
        /// Checks if an RFQ can be edited based on its approval status
        /// </summary>
        public virtual async Task<bool> CanEditRfqAsync(int rfqId)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return false;

            // Cannot edit if pending approval
            if (rfq.StatusId == (int)RfqStatus.PendingApproval)
                return false;

            // Can edit if Draft or Rejected
            if (rfq.StatusId == (int)RfqStatus.Draft || rfq.Status == RfqStatus.Rejected)
                return true;

            // Can edit if Prepared (approved but not yet published)
            if (rfq.StatusId == (int)RfqStatus.Prepared)
                return true;

            // Can edit published RFQ before closing date
            if (rfq.StatusId == (int)RfqStatus.Published && rfq.ClosingDateUtc.HasValue && rfq.ClosingDateUtc.Value > DateTime.UtcNow)
                return true;

            return false;
        }

        /// <summary>
        /// Marks an RFQ as edited after approval (requires re-approval)
        /// </summary>
        public virtual async Task MarkAsEditedAfterApprovalAsync(int rfqId)
        {
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);
            if (rfq == null)
                return;

            // Only mark as edited if RFQ was previously approved
            if (rfq.ApprovedOnUtc.HasValue)
            {
                rfq.IsEditedAfterApproval = true;
                rfq.StatusId = (int)RfqStatus.Draft; // Revert to draft status
                await _rfqService.UpdateRfqAsync(rfq);
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Validates that all mandatory fields are captured
        /// </summary>
        private async Task<(bool IsValid, string ErrorMessage)> ValidateMandatoryFieldsAsync(SitaRFQ rfq)
        {
            if (string.IsNullOrWhiteSpace(rfq.Title))
                return (false, "RFQ Title is required");

            if (string.IsNullOrWhiteSpace(rfq.Description))
                return (false, "RFQ Description is required");

            if (!rfq.PublicationDateUtc.HasValue)
                return (false, "Publication Date is required");

            if (!rfq.ClosingDateUtc.HasValue)
                return (false, "Closing Date is required");

            if (string.IsNullOrWhiteSpace(rfq.Department))
                return (false, "Department is required");

            if (rfq.ValidityPeriod <= 0)
                return (false, "Validity Period must be greater than 0");

            return await Task.FromResult((true, string.Empty));
        }

        /// <summary>
        /// Sends approval request email to manager
        /// </summary>
        private async Task SendApprovalRequestEmailAsync(SitaRFQ rfq, Customer manager)
        {
            await _rfqNotificationService.SendApprovalRequestEmailAsync(rfq, manager);
        }

        /// <summary>
        /// Sends approval email to buyer
        /// </summary>
        private async Task SendApprovalEmailAsync(SitaRFQ rfq, Customer buyer)
        {
            await _rfqNotificationService.SendApprovalEmailAsync(rfq, buyer);
        }

        /// <summary>
        /// Sends rejection email to buyer
        /// </summary>
        private async Task SendRejectionEmailAsync(SitaRFQ rfq, Customer buyer, string rejectionReason)
        {
            await _rfqNotificationService.SendRejectionEmailAsync(rfq, buyer, rejectionReason);
        }

        #endregion
    }
}
