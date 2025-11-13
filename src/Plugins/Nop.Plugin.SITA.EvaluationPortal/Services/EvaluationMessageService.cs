using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Services.Messages;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents an evaluation message service implementation
    /// </summary>
    public partial class EvaluationMessageService : IEvaluationMessageService
    {
        #region Fields

        private readonly IRepository<EvaluationMessage> _evaluationMessageRepository;
        private readonly IRepository<Customer> _customerRepository;
        private readonly IWorkflowMessageService _workflowMessageService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public EvaluationMessageService(
            IRepository<EvaluationMessage> evaluationMessageRepository,
            IRepository<Customer> customerRepository,
            IWorkflowMessageService workflowMessageService,
            ICustomerService customerService,
            IWorkContext workContext,
            ILogger logger)
        {
            _evaluationMessageRepository = evaluationMessageRepository;
            _customerRepository = customerRepository;
            _workflowMessageService = workflowMessageService;
            _customerService = customerService;
            _workContext = workContext;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get messages for a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>List of evaluation messages</returns>
        public virtual async Task<IList<EvaluationMessage>> GetMessagesForBidSubmissionAsync(int bidSubmissionId)
        {
            if (bidSubmissionId <= 0)
                return new List<EvaluationMessage>();

            var query = _evaluationMessageRepository.Table
                       .Where(m => m.BidSubmissionId == bidSubmissionId)
                       .OrderBy(m => m.CreatedOnUtc);

            return await Task.FromResult(query.ToList());
        }

        /// <summary>
        /// Get conversation thread between evaluator and supplier
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>List of messages in conversation thread</returns>
        public virtual async Task<IList<EvaluationMessage>> GetMessageThreadAsync(int bidSubmissionId, int evaluatorId, int supplierId)
        {
            if (bidSubmissionId <= 0 || evaluatorId <= 0 || supplierId <= 0)
                return new List<EvaluationMessage>();

            var query = _evaluationMessageRepository.Table
                       .Where(m => m.BidSubmissionId == bidSubmissionId &&
                             ((m.EvaluatorCustomerId == evaluatorId && m.SupplierCustomerId == supplierId) ||
                              (m.EvaluatorCustomerId == supplierId && m.SupplierCustomerId == evaluatorId)))
                       .OrderBy(m => m.CreatedOnUtc);

            return await Task.FromResult(query.ToList());
        }

        /// <summary>
        /// Get messages for a specific customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="isInbox">True for inbox (received messages), false for sent messages</param>
        /// <returns>List of evaluation messages</returns>
        public virtual async Task<IList<EvaluationMessage>> GetMessagesForCustomerAsync(int customerId, bool isInbox = true)
        {
            if (customerId <= 0)
                return new List<EvaluationMessage>();

            var query = from m in _evaluationMessageRepository.Table
                        where (isInbox && m.SupplierCustomerId == customerId) || (!isInbox && m.EvaluatorCustomerId == customerId)
                        orderby m.CreatedOnUtc descending
                        select m;

            return await query.ToListAsync();
        }

        /// <summary>
        /// Get evaluation message by identifier
        /// </summary>
        /// <param name="messageId">Message identifier</param>
        /// <returns>Evaluation message</returns>
        public virtual async Task<EvaluationMessage> GetMessageByIdAsync(int messageId)
        {
            return await _evaluationMessageRepository.GetByIdAsync(messageId, cache => default);
        }

        /// <summary>
        /// Send message from evaluator to supplier
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="subject">Message subject</param>
        /// <param name="messageBody">Message body</param>
        /// <param name="messageType">Message type</param>
        /// <param name="isUrgent">Whether message is urgent</param>
        /// <param name="responseDeadline">Response deadline (optional)</param>
        /// <returns>True if message sent successfully</returns>
        public virtual async Task<bool> SendEvaluatorMessageAsync(int bidSubmissionId, int evaluatorId, int supplierId,
            string subject, string messageBody, EvaluationMessageType messageType, bool isUrgent = false,
            DateTime? responseDeadline = null)
        {
            try
            {
                if (bidSubmissionId <= 0 || evaluatorId <= 0 || supplierId <= 0 || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(messageBody))
                    return false;

                // Create evaluation message record
                var message = new EvaluationMessage
                {
                    BidSubmissionId = bidSubmissionId,
                    EvaluatorCustomerId = evaluatorId,
                    SupplierCustomerId = supplierId,
                    Subject = subject,
                    MessageBody = messageBody,
                    MessageType = (int)messageType,
                    IsUrgent = isUrgent,
                    ResponseDeadlineUtc = responseDeadline,
                    CreatedOnUtc = DateTime.UtcNow,
                };

                await InsertEvaluationMessageAsync(message);

                // Send email notification
                var evaluator = await _customerRepository.GetByIdAsync(evaluatorId);
                var supplier = await _customerRepository.GetByIdAsync(supplierId);

                if (evaluator != null && supplier != null)
                {
                    await SendEvaluationMessageNotificationAsync(message, evaluator, supplier);
                }

                // Publish event
                // TODO: Re-enable when event publishing is properly configured
                // await _eventPublisher.PublishAsync(new EvaluationMessageSentEvent(message));

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending evaluator message: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Send reply from supplier to evaluator
        /// </summary>
        /// <param name="parentMessageId">Parent message identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="messageBody">Reply message body</param>
        /// <returns>True if reply sent successfully</returns>
        public virtual async Task<bool> SendSupplierReplyAsync(int parentMessageId, int supplierId, string messageBody)
        {
            try
            {
                if (parentMessageId <= 0 || supplierId <= 0 || string.IsNullOrWhiteSpace(messageBody))
                    return false;

                var parentMessage = await GetMessageByIdAsync(parentMessageId);
                if (parentMessage == null)
                    return false;

                var replyMessage = new EvaluationMessage
                {
                    BidSubmissionId = parentMessage.BidSubmissionId,
                    EvaluatorCustomerId = supplierId,
                    SupplierCustomerId = parentMessage.EvaluatorCustomerId,
                    Subject = parentMessage.Subject.StartsWith("Re: ") ? parentMessage.Subject : $"Re: {parentMessage.Subject}",
                    MessageBody = messageBody,
                    MessageType = parentMessage.MessageType,
                    ParentMessageId = parentMessageId,
                    IsUrgent = false,
                    CreatedOnUtc = DateTime.UtcNow
                };

                await InsertEvaluationMessageAsync(replyMessage);

                // Send email notification
                var supplier = await _customerRepository.GetByIdAsync(supplierId);
                var evaluator = await _customerRepository.GetByIdAsync(parentMessage.EvaluatorCustomerId);

                if (supplier != null && evaluator != null)
                {
                    await SendEvaluationReplyNotificationAsync(replyMessage, supplier, evaluator);
                }

                // Publish event
                // TODO: Re-enable when event publishing is properly configured
                // await _eventPublisher.PublishAsync(new EvaluationReplyReceivedEvent(replyMessage));

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending supplier reply: {ex.Message}", ex);
                return false;
            }
        }

        /// <summary>
        /// Mark message as read
        /// </summary>
        /// <param name="messageId">Message identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Task</returns>
        public virtual async Task MarkAsReadAsync(int messageId, int customerId)
        {
            if (messageId <= 0 || customerId <= 0)
                return;

            var message = await GetMessageByIdAsync(messageId);
            if (message != null && message.SupplierCustomerId == customerId && !message.IsRead)
            {
                message.IsRead = true;
                message.ReadOnUtc = DateTime.UtcNow;
                await UpdateEvaluationMessageAsync(message);
            }
        }

        /// <summary>
        /// Mark multiple messages as read
        /// </summary>
        /// <param name="messageIds">Message identifiers</param>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Task</returns>
        public virtual async Task MarkMultipleAsReadAsync(IList<int> messageIds, int customerId)
        {
            if (messageIds?.Any() != true || customerId <= 0)
                return;

            var messages = await _evaluationMessageRepository.Table
                .Where(m => messageIds.Contains(m.Id) && m.SupplierCustomerId == customerId && !m.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadOnUtc = DateTime.UtcNow;
            }

            await _evaluationMessageRepository.UpdateAsync(messages);
        }

        /// <summary>
        /// Get unread message count for customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Number of unread messages</returns>
        public virtual async Task<int> GetUnreadMessageCountAsync(int customerId)
        {
            if (customerId <= 0)
                return 0;

            var query = from m in _evaluationMessageRepository.Table
                        where m.SupplierCustomerId == customerId && !m.IsRead
                        select m;

            return await query.CountAsync();
        }

        /// <summary>
        /// Check if customer can send message for this bid
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>True if customer can send message</returns>
        public virtual async Task<bool> CanSendMessageAsync(int customerId, int bidSubmissionId)
        {
            if (customerId <= 0 || bidSubmissionId <= 0)
                return false;

            // TODO: Implement proper authorization logic based on your bid submission and evaluator assignment logic
            // This should check if the customer is either:
            // 1. An evaluator assigned to this bid submission's RFQ
            // 2. The supplier who submitted this bid

            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer == null)
                return false;

            // For now, allow registered customers - implement your specific logic here
            return await _customerService.IsRegisteredAsync(customer);
        }

        /// <summary>
        /// Insert evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        public virtual async Task InsertEvaluationMessageAsync(EvaluationMessage evaluationMessage)
        {
            await _evaluationMessageRepository.InsertAsync(evaluationMessage);
        }

        /// <summary>
        /// Update evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        public virtual async Task UpdateEvaluationMessageAsync(EvaluationMessage evaluationMessage)
        {
            await _evaluationMessageRepository.UpdateAsync(evaluationMessage);
        }

        /// <summary>
        /// Delete evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        public virtual async Task DeleteEvaluationMessageAsync(EvaluationMessage evaluationMessage)
        {
            await _evaluationMessageRepository.DeleteAsync(evaluationMessage);
        }

        /// <summary>
        /// Get messages requiring urgent response
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>List of urgent messages</returns>
        public virtual async Task<IList<EvaluationMessage>> GetUrgentMessagesAsync(int customerId)
        {
            if (customerId <= 0)
                return new List<EvaluationMessage>();

            var query = from m in _evaluationMessageRepository.Table
                        where m.SupplierCustomerId == customerId && m.IsUrgent && !m.IsRead
                        orderby m.CreatedOnUtc descending
                        select m;

            return await query.ToListAsync();
        }

        /// <summary>
        /// Get messages with approaching deadlines
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="hoursThreshold">Hours before deadline to consider as approaching</param>
        /// <returns>List of messages with approaching deadlines</returns>
        public virtual async Task<IList<EvaluationMessage>> GetMessagesWithApproachingDeadlinesAsync(int customerId, int hoursThreshold = 24)
        {
            if (customerId <= 0)
                return new List<EvaluationMessage>();

            var thresholdDate = DateTime.UtcNow.AddHours(hoursThreshold);

            var query = from m in _evaluationMessageRepository.Table
                        where m.SupplierCustomerId == customerId &&
                              m.ResponseDeadlineUtc.HasValue &&
                              m.ResponseDeadlineUtc.Value <= thresholdDate &&
                              m.ResponseDeadlineUtc.Value > DateTime.UtcNow &&
                              !m.IsRead
                        orderby m.ResponseDeadlineUtc
                        select m;

            return await query.ToListAsync();
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Generate reference number for message
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>Reference number</returns>
        protected virtual async Task<string> GenerateReferenceNumberAsync(int bidSubmissionId)
        {
            var count = await _evaluationMessageRepository.Table
                .Where(m => m.BidSubmissionId == bidSubmissionId)
                .CountAsync();

            return $"BID-{bidSubmissionId}-MSG-{(count + 1):D3}";
        }

        /// <summary>
        /// Send evaluation message notification
        /// </summary>
        /// <param name="message">Evaluation message</param>
        /// <param name="evaluator">Evaluator customer</param>
        /// <param name="supplier">Supplier customer</param>
        /// <returns>Task</returns>
        protected virtual async Task SendEvaluationMessageNotificationAsync(EvaluationMessage message, Customer evaluator, Customer supplier)
        {
            try
            {
                // Create message tokens for email template
                var messageTokens = new List<Token>
                {
                    new("EvaluationMessage.Subject", message.Subject),
                    new("EvaluationMessage.Body", message.MessageBody),
                    new("EvaluationMessage.Type", message.MessageType.ToString()),
                    new("EvaluationMessage.IsUrgent", message.IsUrgent.ToString()),
                    new("Evaluator.FullName", await _customerService.GetCustomerFullNameAsync(evaluator)),
                    new("Supplier.FullName", await _customerService.GetCustomerFullNameAsync(supplier)),
                    new("BidSubmission.Id", message.BidSubmissionId.ToString())
                };

                if (message.ResponseDeadlineUtc.HasValue)
                {
                    messageTokens.Add(new Token("EvaluationMessage.Deadline", message.ResponseDeadlineUtc.Value.ToString("yyyy-MM-dd HH:mm UTC")));
                }

                // Send notification (this would require adding the message template to NopCommerce)
                // For now, this is a placeholder - you would need to add the message template in the plugin installation
                // await _workflowMessageService.SendNotificationAsync("EvaluationMessage.Notification", messageTokens, supplier.Email, supplier.GetFullName());
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending evaluation message notification: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Send evaluation reply notification
        /// </summary>
        /// <param name="replyMessage">Reply message</param>
        /// <param name="supplier">Supplier customer</param>
        /// <param name="evaluator">Evaluator customer</param>
        /// <returns>Task</returns>
        protected virtual async Task SendEvaluationReplyNotificationAsync(EvaluationMessage replyMessage, Customer supplier, Customer evaluator)
        {
            try
            {
                var messageTokens = new List<Token>
                {
                    new("EvaluationReply.Subject", replyMessage.Subject),
                    new("EvaluationReply.Body", replyMessage.MessageBody),
                    new("Supplier.FullName", await _customerService.GetCustomerFullNameAsync(supplier)),
                    new("Evaluator.FullName", await _customerService.GetCustomerFullNameAsync(evaluator)),
                    new("BidSubmission.Id", replyMessage.BidSubmissionId.ToString())
                };

                // Send notification (placeholder)
                // await _workflowMessageService.SendNotificationAsync("EvaluationReply.Notification", messageTokens, evaluator.Email, evaluator.GetFullName());
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending evaluation reply notification: {ex.Message}", ex);
            }
        }

        #endregion
    }
}
