using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Messages;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Services.Messages;
using Nop.Services.Stores;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ notification service implementation
    /// </summary>
    public partial class RfqNotificationService : IRfqNotificationService
    {
        #region Fields

        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly IStoreContext _storeContext;
        private readonly IEmailAccountService _emailAccountService;
        private readonly IQueuedEmailService _queuedEmailService;
        private readonly EmailAccountSettings _emailAccountSettings;

        #endregion

        #region Ctor

        public RfqNotificationService(
            IWorkflowMessageService workflowMessageService,
            IStoreContext storeContext,
            IEmailAccountService emailAccountService,
            IQueuedEmailService queuedEmailService,
            EmailAccountSettings emailAccountSettings)
        {
            _workflowMessageService = workflowMessageService;
            _storeContext = storeContext;
            _emailAccountService = emailAccountService;
            _queuedEmailService = queuedEmailService;
            _emailAccountSettings = emailAccountSettings;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Sends RFQ approval request email to manager
        /// </summary>
        public virtual async Task SendApprovalRequestEmailAsync(SitaRFQ rfq, Customer manager)
        {
            if (rfq == null)
                throw new ArgumentNullException(nameof(rfq));

            if (manager == null)
                throw new ArgumentNullException(nameof(manager));

            var store = await _storeContext.GetCurrentStoreAsync();
            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId) 
                ?? throw new Exception("Email account not found");

            var subject = $"RFQ Approval Request - {rfq.RfqNumber}";
            
            var body = $@"
                <html>
                <body>
                    <h2>RFQ Approval Request</h2>
                    <p>Dear {manager.FirstName} {manager.LastName},</p>
                    <p>A new RFQ has been submitted for your approval.</p>
                    
                    <h3>RFQ Details:</h3>
                    <ul>
                        <li><strong>RFQ Number:</strong> {rfq.RfqNumber}</li>
                        <li><strong>Title:</strong> {rfq.Title}</li>
                        <li><strong>Department:</strong> {rfq.Department}</li>
                        <li><strong>Publication Date:</strong> {rfq.PublicationDateUtc?.ToString("yyyy-MM-dd HH:mm")} UTC</li>
                        <li><strong>Closing Date:</strong> {rfq.ClosingDateUtc?.ToString("yyyy-MM-dd HH:mm")} UTC</li>
                        <li><strong>Approved Budget:</strong> {rfq.ApprovedBudget:C}</li>
                    </ul>
                    
                    <p>Please login to the Manager Portal to review and approve/reject this RFQ.</p>
                    <p><a href=""{store.Url}ManagerPortal/ViewRfq/{rfq.Id}"">View RFQ Details</a></p>
                    
                    <p>Best regards,<br/>eCatalogue System</p>
                </body>
                </html>
            ";

            await _queuedEmailService.InsertQueuedEmailAsync(new Nop.Core.Domain.Messages.QueuedEmail
            {
                Priority = (Nop.Core.Domain.Messages.QueuedEmailPriority)5,
                From = emailAccount.Email,
                FromName = emailAccount.DisplayName,
                To = manager.Email,
                ToName = $"{manager.FirstName} {manager.LastName}",
                Subject = subject,
                Body = body,
                CreatedOnUtc = DateTime.UtcNow,
                EmailAccountId = emailAccount.Id
            });
        }

        /// <summary>
        /// Sends RFQ approval email to buyer
        /// </summary>
        public virtual async Task SendApprovalEmailAsync(SitaRFQ rfq, Customer buyer)
        {
            if (rfq == null)
                throw new ArgumentNullException(nameof(rfq));

            if (buyer == null)
                throw new ArgumentNullException(nameof(buyer));

            var store = await _storeContext.GetCurrentStoreAsync();
            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId) 
                ?? throw new Exception("Email account not found");

            var subject = $"RFQ Approved - {rfq.RfqNumber}";
            
            var body = $@"
                <html>
                <body>
                    <h2>RFQ Approved</h2>
                    <p>Dear {buyer.FirstName} {buyer.LastName},</p>
                    <p>Your RFQ <strong>{rfq.RfqNumber}</strong> has been approved by your manager.</p>
                    
                    <h3>RFQ Details:</h3>
                    <ul>
                        <li><strong>RFQ Number:</strong> {rfq.RfqNumber}</li>
                        <li><strong>Title:</strong> {rfq.Title}</li>
                        <li><strong>Department:</strong> {rfq.Department}</li>
                        <li><strong>Approved Date:</strong> {rfq.ApprovedOnUtc?.ToString("yyyy-MM-dd HH:mm")} UTC</li>
                    </ul>
                    
                    <p>You can now publish this RFQ.</p>
                    
                    <p>Best regards,<br/>eCatalogue System</p>
                </body>
                </html>
            ";

            await _queuedEmailService.InsertQueuedEmailAsync(new Nop.Core.Domain.Messages.QueuedEmail
            {
                Priority = (Nop.Core.Domain.Messages.QueuedEmailPriority)5,
                From = emailAccount.Email,
                FromName = emailAccount.DisplayName,
                To = buyer.Email,
                ToName = $"{buyer.FirstName} {buyer.LastName}",
                Subject = subject,
                Body = body,
                CreatedOnUtc = DateTime.UtcNow,
                EmailAccountId = emailAccount.Id
            });
        }

        /// <summary>
        /// Sends RFQ rejection email to buyer
        /// </summary>
        public virtual async Task SendRejectionEmailAsync(SitaRFQ rfq, Customer buyer, string rejectionReason)
        {
            if (rfq == null)
                throw new ArgumentNullException(nameof(rfq));

            if (buyer == null)
                throw new ArgumentNullException(nameof(buyer));

            var store = await _storeContext.GetCurrentStoreAsync();
            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(_emailAccountSettings.DefaultEmailAccountId) 
                ?? throw new Exception("Email account not found");

            var subject = $"RFQ Rejected - {rfq.RfqNumber}";
            
            var body = $@"
                <html>
                <body>
                    <h2>RFQ Rejected</h2>
                    <p>Dear {buyer.FirstName} {buyer.LastName},</p>
                    <p>Your RFQ <strong>{rfq.RfqNumber}</strong> has been rejected by your manager.</p>
                    
                    <h3>RFQ Details:</h3>
                    <ul>
                        <li><strong>RFQ Number:</strong> {rfq.RfqNumber}</li>
                        <li><strong>Title:</strong> {rfq.Title}</li>
                        <li><strong>Department:</strong> {rfq.Department}</li>
                        <li><strong>Rejected Date:</strong> {rfq.RejectedOnUtc?.ToString("yyyy-MM-dd HH:mm")} UTC</li>
                    </ul>
                    
                    <h3>Rejection Reason:</h3>
                    <p style=""padding: 10px; background-color: #f8d7da; border: 1px solid #f5c6cb; border-radius: 4px; color: #721c24;"">
                        {rejectionReason}
                    </p>
                    
                    <p>Please review the rejection reason, make the necessary changes, and resubmit the RFQ for approval.</p>
                    
                    <p>Best regards,<br/>eCatalogue System</p>
                </body>
                </html>
            ";

            await _queuedEmailService.InsertQueuedEmailAsync(new Nop.Core.Domain.Messages.QueuedEmail
            {
                Priority = (Nop.Core.Domain.Messages.QueuedEmailPriority)5,
                From = emailAccount.Email,
                FromName = emailAccount.DisplayName,
                To = buyer.Email,
                ToName = $"{buyer.FirstName} {buyer.LastName}",
                Subject = subject,
                Body = body,
                CreatedOnUtc = DateTime.UtcNow,
                EmailAccountId = emailAccount.Id
            });
        }

        #endregion
    }
}
