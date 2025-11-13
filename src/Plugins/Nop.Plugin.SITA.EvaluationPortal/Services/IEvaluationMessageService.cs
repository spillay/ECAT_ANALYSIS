using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents an evaluation message service
    /// </summary>
    public interface IEvaluationMessageService
    {
        /// <summary>
        /// Get messages for a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>List of evaluation messages</returns>
        Task<IList<EvaluationMessage>> GetMessagesForBidSubmissionAsync(int bidSubmissionId);

        /// <summary>
        /// Get conversation thread between evaluator and supplier
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="evaluatorId">Evaluator identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <returns>List of messages in conversation thread</returns>
        Task<IList<EvaluationMessage>> GetMessageThreadAsync(int bidSubmissionId, int evaluatorId, int supplierId);

        /// <summary>
        /// Get messages for a specific customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="isInbox">True for inbox (received messages), false for sent messages</param>
        /// <returns>List of evaluation messages</returns>
        Task<IList<EvaluationMessage>> GetMessagesForCustomerAsync(int customerId, bool isInbox = true);

        /// <summary>
        /// Get evaluation message by identifier
        /// </summary>
        /// <param name="messageId">Message identifier</param>
        /// <returns>Evaluation message</returns>
        Task<EvaluationMessage> GetMessageByIdAsync(int messageId);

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
        Task<bool> SendEvaluatorMessageAsync(int bidSubmissionId, int evaluatorId, int supplierId,
            string subject, string messageBody, EvaluationMessageType messageType, bool isUrgent = false,
            DateTime? responseDeadline = null);

        /// <summary>
        /// Send reply from supplier to evaluator
        /// </summary>
        /// <param name="parentMessageId">Parent message identifier</param>
        /// <param name="supplierId">Supplier identifier</param>
        /// <param name="messageBody">Reply message body</param>
        /// <returns>True if reply sent successfully</returns>
        Task<bool> SendSupplierReplyAsync(int parentMessageId, int supplierId, string messageBody);

        /// <summary>
        /// Mark message as read
        /// </summary>
        /// <param name="messageId">Message identifier</param>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Task</returns>
        Task MarkAsReadAsync(int messageId, int customerId);

        /// <summary>
        /// Mark multiple messages as read
        /// </summary>
        /// <param name="messageIds">Message identifiers</param>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Task</returns>
        Task MarkMultipleAsReadAsync(IList<int> messageIds, int customerId);

        /// <summary>
        /// Get unread message count for customer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>Number of unread messages</returns>
        Task<int> GetUnreadMessageCountAsync(int customerId);

        /// <summary>
        /// Check if customer can send message for this bid
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>True if customer can send message</returns>
        Task<bool> CanSendMessageAsync(int customerId, int bidSubmissionId);

        /// <summary>
        /// Insert evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        Task InsertEvaluationMessageAsync(EvaluationMessage evaluationMessage);

        /// <summary>
        /// Update evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        Task UpdateEvaluationMessageAsync(EvaluationMessage evaluationMessage);

        /// <summary>
        /// Delete evaluation message
        /// </summary>
        /// <param name="evaluationMessage">Evaluation message</param>
        /// <returns>Task</returns>
        Task DeleteEvaluationMessageAsync(EvaluationMessage evaluationMessage);

        /// <summary>
        /// Get messages requiring urgent response
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>List of urgent messages</returns>
        Task<IList<EvaluationMessage>> GetUrgentMessagesAsync(int customerId);

        /// <summary>
        /// Get messages with approaching deadlines
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="hoursThreshold">Hours before deadline to consider as approaching</param>
        /// <returns>List of messages with approaching deadlines</returns>
        Task<IList<EvaluationMessage>> GetMessagesWithApproachingDeadlinesAsync(int customerId, int hoursThreshold = 24);
    }
}
