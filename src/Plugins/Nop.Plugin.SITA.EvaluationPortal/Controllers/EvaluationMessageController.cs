using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Core;
using Nop.Plugin.SITA.EvaluationPortal.Domain;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Logging;
using Nop.Services.Messages;
using Nop.Services.Security;
using Microsoft.AspNetCore.Authorization;

namespace Nop.Plugin.SITA.EvaluationPortal.Controllers
{
    [Authorize]
    public class EvaluationMessageController : Controller
    {
        #region Fields

        private readonly IEvaluationMessageService _evaluationMessageService;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IPermissionService _permissionService;
        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public EvaluationMessageController(
            IEvaluationMessageService evaluationMessageService,
            IWorkContext workContext,
            ICustomerService customerService,
            IPermissionService permissionService,
            ILocalizationService localizationService,
            INotificationService notificationService,
            ILogger logger)
        {
            _evaluationMessageService = evaluationMessageService;
            _workContext = workContext;
            _customerService = customerService;
            _permissionService = permissionService;
            _localizationService = localizationService;
            _notificationService = notificationService;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get messages for a specific bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>JSON result with messages</returns>
        [HttpGet]
        public async Task<IActionResult> GetMessages(int bidSubmissionId)
        {
            if (bidSubmissionId <= 0)
                return Json(new { success = false, message = "Invalid bid submission ID" });

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "You must be logged in to view messages" });

            if (!await _evaluationMessageService.CanSendMessageAsync(customer.Id, bidSubmissionId))
                return Json(new { success = false, message = "You are not authorized to view these messages" });

            try
            {
                var messages = await _evaluationMessageService.GetMessagesForBidSubmissionAsync(bidSubmissionId);

                var messageModels = new List<EvaluationMessageModel>();
                foreach (var message in messages)
                {
                    // Only show messages involving the current customer
                    if (message.EvaluatorCustomerId != customer.Id && message.SupplierCustomerId != customer.Id)
                        continue;

                    var fromCustomer = await _customerService.GetCustomerByIdAsync(message.EvaluatorCustomerId);
                    var toCustomer = await _customerService.GetCustomerByIdAsync(message.SupplierCustomerId);

                    // todo: add later: IsFromEvaluator
                    messageModels.Add(new EvaluationMessageModel
                    {
                        Id = message.Id,
                        BidSubmissionId = message.BidSubmissionId,
                        Subject = message.Subject,
                        MessageBody = message.MessageBody,
                        CreatedOn = message.CreatedOnUtc,
                        ReadOn = message.ReadOnUtc,
                        IsRead = message.IsRead,
                        MessageType = message.MessageType.ToString(),
                        MessageTypeDisplayName = await GetMessageTypeDisplayNameAsync((EvaluationMessageType)message.MessageType),
                        IsUrgent = message.IsUrgent,
                        ResponseDeadline = message.ResponseDeadlineUtc,
                        ParentMessageId = message.ParentMessageId,
                        EvaluatorCustomerId = message.EvaluatorCustomerId,
                        FromCustomerName = await _customerService.GetCustomerFullNameAsync(fromCustomer),
                        SupplierCustomerId = message.SupplierCustomerId,
                        ToCustomerName = await _customerService.GetCustomerFullNameAsync(toCustomer),
                        HasApproachingDeadline = message.ResponseDeadlineUtc.HasValue &&
                                                message.ResponseDeadlineUtc.Value <= DateTime.UtcNow.AddHours(24) &&
                                                message.ResponseDeadlineUtc.Value > DateTime.UtcNow
                    });
                }

                return Json(new { success = true, messages = messageModels });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error retrieving messages for bid submission {bidSubmissionId}: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while retrieving messages" });
            }
        }

        /// <summary>
        /// Get conversation view for a bid submission
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>View with conversation</returns>
        [HttpGet]
        public async Task<IActionResult> Conversation(int bidSubmissionId)
        {
            if (bidSubmissionId <= 0)
                return NotFound();

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Challenge();

            if (!await _evaluationMessageService.CanSendMessageAsync(customer.Id, bidSubmissionId))
                return Forbid();

            try
            {
                var messages = await _evaluationMessageService.GetMessagesForBidSubmissionAsync(bidSubmissionId);

                // Filter messages involving the current customer
                var customerMessages = messages.Where(m =>
                    m.EvaluatorCustomerId == customer.Id || m.SupplierCustomerId == customer.Id).ToList();

                var messageModels = new List<EvaluationMessageModel>();
                foreach (var message in customerMessages)
                {
                    var fromCustomer = await _customerService.GetCustomerByIdAsync(message.EvaluatorCustomerId);
                    var toCustomer = await _customerService.GetCustomerByIdAsync(message.SupplierCustomerId);

                    messageModels.Add(new EvaluationMessageModel
                    {
                        Id = message.Id,
                        BidSubmissionId = message.BidSubmissionId,
                        Subject = message.Subject,
                        MessageBody = message.MessageBody,
                        CreatedOn = message.CreatedOnUtc,
                        ReadOn = message.ReadOnUtc,
                        IsRead = message.IsRead,
                        MessageType = message.MessageType.ToString(),
                        MessageTypeDisplayName = await GetMessageTypeDisplayNameAsync((EvaluationMessageType)message.MessageType),
                        IsUrgent = message.IsUrgent,
                        ResponseDeadline = message.ResponseDeadlineUtc,
                        ParentMessageId = message.ParentMessageId,
                        EvaluatorCustomerId = message.EvaluatorCustomerId,
                        FromCustomerName = await _customerService.GetCustomerFullNameAsync(fromCustomer),
                        SupplierCustomerId = message.SupplierCustomerId,
                        ToCustomerName = await _customerService.GetCustomerFullNameAsync(toCustomer),
                        HasApproachingDeadline = message.ResponseDeadlineUtc.HasValue &&
                                                message.ResponseDeadlineUtc.Value <= DateTime.UtcNow.AddHours(24) &&
                                                message.ResponseDeadlineUtc.Value > DateTime.UtcNow
                    });

                    // Mark as read if recipient is current customer
                    if (message.SupplierCustomerId == customer.Id && !message.IsRead)
                    {
                        await _evaluationMessageService.MarkAsReadAsync(message.Id, customer.Id);
                    }
                }

                var model = new EvaluationMessagesModel
                {
                    BidSubmissionId = bidSubmissionId,
                    Messages = messageModels.OrderBy(m => m.CreatedOn).ToList(),
                    TotalMessages = messageModels.Count,
                    UnreadMessages = messageModels.Count(m => !m.IsRead && m.SupplierCustomerId == customer.Id),
                    CanSendMessages = true, // Already verified authorization
                    CurrentCustomerId = customer.Id,
                    IsEvaluator = await IsEvaluatorAsync(customer.Id, bidSubmissionId)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading conversation for bid submission {bidSubmissionId}: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while loading the conversation");
                return RedirectToAction("Index", "EvaluationPortal");
            }
        }

        /// <summary>
        /// Show send message form
        /// </summary>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <param name="parentMessageId">Parent message identifier (for replies)</param>
        /// <returns>View with send message form</returns>
        [HttpGet]
        public async Task<IActionResult> SendMessage(int bidSubmissionId, int? parentMessageId = null)
        {
            if (bidSubmissionId <= 0)
                return NotFound();

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Challenge();

            if (!await _evaluationMessageService.CanSendMessageAsync(customer.Id, bidSubmissionId))
                return Forbid();

            try
            {
                var model = new SendEvaluationMessageModel
                {
                    BidSubmissionId = bidSubmissionId,
                    ParentMessageId = parentMessageId,
                    AvailableMessageTypes = await GetAvailableMessageTypesAsync()
                };

                // If this is a reply, populate subject and context
                if (parentMessageId.HasValue)
                {
                    var parentMessage = await _evaluationMessageService.GetMessageByIdAsync(parentMessageId.Value);
                    if (parentMessage != null)
                    {
                        model.Subject = parentMessage.Subject.StartsWith("Re: ") ?
                            parentMessage.Subject : $"Re: {parentMessage.Subject}";
                        model.MessageType = parentMessage.MessageType.ToString();
                        model.SupplierCustomerId = parentMessage.EvaluatorCustomerId;
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error loading send message form: {ex.Message}", ex);
                _notificationService.ErrorNotification("An error occurred while loading the message form");
                return RedirectToAction("Conversation", new { bidSubmissionId });
            }
        }

        /// <summary>
        /// Send evaluation message
        /// </summary>
        /// <param name="model">Send message model</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        public async Task<IActionResult> SendMessage(SendEvaluationMessageModel model)
        {
            if (model.BidSubmissionId <= 0)
                return Json(new { success = false, message = "Invalid bid submission ID" });

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "You must be logged in to send messages" });

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage).ToList();
                return Json(new { success = false, message = "Invalid data", errors });
            }

            try
            {
                var isEvaluator = await IsEvaluatorAsync(customer.Id, model.BidSubmissionId);
                bool result;

                if (model.IsReply && model.ParentMessageId.HasValue)
                {
                    // This is a reply
                    result = await _evaluationMessageService.SendSupplierReplyAsync(
                        model.ParentMessageId.Value,
                        customer.Id,
                        model.MessageBody);
                }
                else if (isEvaluator)
                {
                    // Evaluator sending new message
                    if (!Enum.TryParse<EvaluationMessageType>(model.MessageType, out var messageType))
                    {
                        return Json(new { success = false, message = "Invalid message type" });
                    }

                    result = await _evaluationMessageService.SendEvaluatorMessageAsync(
                        model.BidSubmissionId,
                        customer.Id,
                        model.SupplierCustomerId,
                        model.Subject,
                        model.MessageBody,
                        messageType,
                        model.IsUrgent,
                        model.ResponseDeadline);
                }
                else
                {
                    return Json(new { success = false, message = "Only evaluators can initiate new conversations" });
                }

                if (result)
                {
                    return Json(new { success = true, message = "Message sent successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to send message. Please try again." });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error sending message: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred while sending the message" });
            }
        }

        /// <summary>
        /// Mark message as read
        /// </summary>
        /// <param name="messageId">Message identifier</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int messageId)
        {
            if (messageId <= 0)
                return Json(new { success = false, message = "Invalid message ID" });

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { success = false, message = "You must be logged in" });

            try
            {
                await _evaluationMessageService.MarkAsReadAsync(messageId, customer.Id);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error marking message as read: {ex.Message}", ex);
                return Json(new { success = false, message = "An error occurred" });
            }
        }

        /// <summary>
        /// Get unread message count
        /// </summary>
        /// <returns>JSON result with unread count</returns>
        [HttpGet]
        public async Task<IActionResult> GetUnreadCount()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (!await _customerService.IsRegisteredAsync(customer))
                return Json(new { count = 0 });

            try
            {
                var count = await _evaluationMessageService.GetUnreadMessageCountAsync(customer.Id);
                return Json(new { count });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting unread message count: {ex.Message}", ex);
                return Json(new { count = 0 });
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Get available message types as select list items
        /// </summary>
        /// <returns>List of select list items</returns>
        protected virtual async Task<IList<SelectListItem>> GetAvailableMessageTypesAsync()
        {
            var messageTypes = new List<SelectListItem>();

            foreach (EvaluationMessageType messageType in Enum.GetValues<EvaluationMessageType>())
            {
                messageTypes.Add(new SelectListItem
                {
                    Value = messageType.ToString(),
                    Text = await GetMessageTypeDisplayNameAsync(messageType)
                });
            }

            return messageTypes;
        }

        /// <summary>
        /// Get display name for message type
        /// </summary>
        /// <param name="messageType">Message type</param>
        /// <returns>Display name</returns>
        protected virtual async Task<string> GetMessageTypeDisplayNameAsync(EvaluationMessageType messageType)
        {
            // Use localization service to get proper display names
            var resourceKey = $"Plugins.SITA.EvaluationPortal.MessageType.{messageType}";
            var displayName = await _localizationService.GetResourceAsync(resourceKey);

            // Fallback to enum name if resource not found
            return !string.IsNullOrEmpty(displayName) && displayName != resourceKey
                ? displayName
                : messageType.ToString();
        }

        /// <summary>
        /// Check if customer is an evaluator for the given bid submission
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <param name="bidSubmissionId">Bid submission identifier</param>
        /// <returns>True if customer is evaluator</returns>
        protected virtual async Task<bool> IsEvaluatorAsync(int customerId, int bidSubmissionId)
        {
            // TODO: Implement proper evaluator check based on your business logic
            // This should verify if the customer is assigned as an evaluator for the RFQ
            // that contains this bid submission

            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return false;

            // For now, check if customer has evaluator role
            // Replace this with your specific logic
            return await _customerService.IsInCustomerRoleAsync(customer, "Evaluator");
        }

        #endregion
    }
}
