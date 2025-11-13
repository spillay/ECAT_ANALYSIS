using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Services.Customers;
using Nop.Services.Logging;
using Nop.Web.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Controllers
{
    /// <summary>
    /// Controller for RFQ questionnaire operations
    /// </summary>
    [HttpsRequirement]
    [AutoValidateAntiforgeryToken]
    public class RFQQuestionnaireController : BasePublicController
    {
        #region Fields

        private readonly IRFQQuestionnaireService _rfqQuestionnaireService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public RFQQuestionnaireController(
            IRFQQuestionnaireService rfqQuestionnaireService,
            ICustomerService customerService,
            IWorkContext workContext,
            ILogger logger)
        {
            _rfqQuestionnaireService = rfqQuestionnaireService;
            _customerService = customerService;
            _workContext = workContext;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves a single questionnaire response in real-time
        /// </summary>
        /// <param name="request">Response data</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        public async Task<IActionResult> SaveResponse([FromBody] SaveRFQQuestionnaireResponseRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate request
                if (request == null)
                {
                    await _logger.ErrorAsync("SaveResponse: Request is null");
                    return Json(new { success = false, message = "Request is null" });
                }

                await _logger.InformationAsync($"SaveResponse received: QuestionId={request.QuestionId}, ContextType='{request.ContextType}', ContextId={request.ContextId}, ResponseValue='{request.ResponseValue}'");

                if (string.IsNullOrEmpty(request.ContextType))
                {
                    await _logger.ErrorAsync("SaveResponse: ContextType is required");
                    return Json(new { success = false, message = "ContextType is required" });
                }

                if (request.ContextId <= 0)
                {
                    await _logger.ErrorAsync($"SaveResponse: ContextId must be greater than 0, received: {request.ContextId}");
                    return Json(new { success = false, message = "ContextId must be greater than 0 - ensure RFQ submission is created first" });
                }

                if (request.QuestionId <= 0)
                {
                    await _logger.ErrorAsync($"SaveResponse: QuestionId must be greater than 0, received: {request.QuestionId}");
                    return Json(new { success = false, message = "QuestionId must be greater than 0" });
                }

                // Get the question to obtain the questionnaire ID
                var question = await _rfqQuestionnaireService.GetRFQQuestionByIdAsync(request.QuestionId);
                if (question == null)
                {
                    await _logger.ErrorAsync($"SaveResponse: Question with ID {request.QuestionId} not found");
                    return Json(new { success = false, message = "Question not found" });
                }

                // Create response entity
                var questionResponse = new RFQQuestionResponse
                {
                    RFQQuestionnaireId = question.RFQQuestionnaireId,
                    RFQQuestionId = request.QuestionId,
                    ContextType = request.ContextType,
                    ContextId = request.ContextId,
                    ResponseValue = request.ResponseValue ?? string.Empty,
                    RespondedOnUtc = DateTime.UtcNow,
                    RespondedByCustomerId = customer.Id
                };

                await _rfqQuestionnaireService.SaveResponseAsync(questionResponse);

                await _logger.InformationAsync($"RFQ questionnaire response saved for question {request.QuestionId}, context {request.ContextType}:{request.ContextId}");

                return Json(new
                {
                    success = true,
                    message = "Response saved successfully",
                    timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving RFQ questionnaire response: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to save response" });
            }
        }

        /// <summary>
        /// Saves multiple questionnaire responses at once
        /// </summary>
        /// <param name="request">Multiple response data</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        public async Task<IActionResult> SaveMultipleResponses([FromBody] SaveMultipleRFQResponsesRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate request
                if (request == null || string.IsNullOrEmpty(request.ContextType) ||
                    request.ContextId <= 0 || request.Responses == null || !request.Responses.Any())
                {
                    return Json(new { success = false, message = "Invalid request data" });
                }

                var responses = new List<RFQQuestionResponse>();

                // Get all questions to obtain their questionnaire IDs
                foreach (var response in request.Responses)
                {
                    var question = await _rfqQuestionnaireService.GetRFQQuestionByIdAsync(response.QuestionId);
                    if (question == null)
                    {
                        await _logger.ErrorAsync($"SaveMultipleResponses: Question with ID {response.QuestionId} not found");
                        return Json(new { success = false, message = $"Question with ID {response.QuestionId} not found" });
                    }

                    responses.Add(new RFQQuestionResponse
                    {
                        RFQQuestionnaireId = question.RFQQuestionnaireId,
                        RFQQuestionId = response.QuestionId,
                        ContextType = request.ContextType,
                        ContextId = request.ContextId,
                        ResponseValue = response.ResponseValue ?? string.Empty,
                        RespondedOnUtc = DateTime.UtcNow,
                        RespondedByCustomerId = customer.Id
                    });
                }

                await _rfqQuestionnaireService.SaveResponsesAsync(responses);

                await _logger.InformationAsync($"Multiple RFQ questionnaire responses saved for context {request.ContextType}:{request.ContextId}");

                return Json(new
                {
                    success = true,
                    message = $"{responses.Count} responses saved successfully",
                    count = responses.Count,
                    timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error saving multiple RFQ questionnaire responses: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to save responses" });
            }
        }

        /// <summary>
        /// Gets responses for a specific context
        /// </summary>
        /// <param name="contextType">Context type (e.g., "RFQSubmission")</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>JSON result with responses</returns>
        [HttpGet]
        public async Task<IActionResult> GetResponses(string contextType, int contextId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate parameters
                if (string.IsNullOrEmpty(contextType) || contextId <= 0)
                {
                    return Json(new { success = false, message = "Invalid parameters" });
                }

                var responses = await _rfqQuestionnaireService.GetResponsesDictionaryAsync(contextType, contextId);

                return Json(new
                {
                    success = true,
                    responses = responses,
                    count = responses.Count
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting RFQ questionnaire responses for {contextType}:{contextId}: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to retrieve responses" });
            }
        }

        /// <summary>
        /// Validates questionnaire responses for completeness and correctness
        /// </summary>
        /// <param name="request">Validation request</param>
        /// <returns>JSON result with validation status</returns>
        [HttpPost]
        public async Task<IActionResult> ValidateQuestionnaire([FromBody] ValidateRFQQuestionnaireRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate request
                if (request == null)
                {
                    return Json(new { success = false, message = "Request is null" });
                }

                if (request.QuestionnaireId <= 0)
                {
                    return Json(new { success = false, message = "QuestionnaireId must be greater than 0" });
                }

                if (string.IsNullOrEmpty(request.ContextType))
                {
                    return Json(new { success = false, message = "ContextType is required" });
                }

                if (request.ContextId <= 0)
                {
                    return Json(new { success = false, message = "ContextId must be greater than 0" });
                }

                // Check if questionnaire is complete
                var isComplete = await _rfqQuestionnaireService.IsQuestionnaireCompleteAsync(
                    request.QuestionnaireId, request.ContextType, request.ContextId);

                var errors = new List<string>();

                if (!isComplete)
                {
                    // Get specific validation errors
                    var questions = await _rfqQuestionnaireService.GetRFQQuestionsAsync(request.QuestionnaireId, isActive: true);
                    var responses = await _rfqQuestionnaireService.GetResponsesDictionaryAsync(request.ContextType, request.ContextId);

                    foreach (var question in questions.Where(q => q.IsRequired))
                    {
                        if (!responses.TryGetValue(question.Id, out var response) || string.IsNullOrWhiteSpace(response))
                        {
                            errors.Add($"Question '{question.QuestionText}' is required");
                        }
                    }
                }

                return Json(new
                {
                    success = isComplete,
                    isComplete = isComplete,
                    errors = errors,
                    errorCount = errors.Count
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating RFQ questionnaire: {ex.Message}", ex);
                return Json(new { success = false, message = "Validation failed" });
            }
        }

        /// <summary>
        /// Marks a questionnaire as completed for a context
        /// </summary>
        /// <param name="request">Completion request</param>
        /// <returns>JSON result</returns>
        [HttpPost]
        public async Task<IActionResult> CompleteQuestionnaire([FromBody] CompleteRFQQuestionnaireRequest request)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate request
                if (request == null || request.QuestionnaireId <= 0 ||
                    string.IsNullOrEmpty(request.ContextType) || request.ContextId <= 0)
                {
                    return Json(new { success = false, message = "Invalid request data" });
                }

                // First validate that all required questions are answered
                var isComplete = await _rfqQuestionnaireService.IsQuestionnaireCompleteAsync(
                    request.QuestionnaireId, request.ContextType, request.ContextId);

                if (!isComplete)
                {
                    return Json(new { success = false, message = "Cannot complete questionnaire - not all required questions are answered" });
                }

                // Mark as complete
                var marked = await _rfqQuestionnaireService.MarkQuestionnaireCompleteAsync(
                    request.ContextType, request.ContextId, request.QuestionnaireId);

                if (marked)
                {
                    await _logger.InformationAsync($"RFQ questionnaire {request.QuestionnaireId} marked as complete for {request.ContextType}:{request.ContextId}");

                    return Json(new
                    {
                        success = true,
                        message = "Questionnaire completed successfully",
                        completedAt = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to mark questionnaire as complete" });
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error completing RFQ questionnaire: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to complete questionnaire" });
            }
        }

        /// <summary>
        /// Gets questionnaire with responses for display
        /// </summary>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>JSON result with questionnaire and responses</returns>
        [HttpGet]
        public async Task<IActionResult> GetQuestionnaireWithResponses(int questionnaireId, string contextType, int contextId)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                if (!await _customerService.IsRegisteredAsync(customer))
                {
                    return Json(new { success = false, message = "Unauthorized access" });
                }

                // Validate parameters
                if (questionnaireId <= 0 || string.IsNullOrEmpty(contextType) || contextId <= 0)
                {
                    return Json(new { success = false, message = "Invalid parameters" });
                }

                var questionnaire = await _rfqQuestionnaireService.GetQuestionnaireWithResponsesAsync(
                    questionnaireId, contextType, contextId);

                if (questionnaire == null)
                {
                    return Json(new { success = false, message = "Questionnaire not found" });
                }

                var responses = await _rfqQuestionnaireService.GetResponsesDictionaryAsync(contextType, contextId);
                var isComplete = await _rfqQuestionnaireService.IsQuestionnaireCompleteAsync(
                    questionnaireId, contextType, contextId);

                return Json(new
                {
                    success = true,
                    questionnaire = new
                    {
                        id = questionnaire.Id,
                        name = questionnaire.Name,
                        questionnaireType = questionnaire.QuestionnaireType,
                        isActive = questionnaire.IsActive
                    },
                    responses = responses,
                    isComplete = isComplete,
                    responseCount = responses.Count
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting questionnaire with responses: {ex.Message}", ex);
                return Json(new { success = false, message = "Failed to retrieve questionnaire" });
            }
        }

        #endregion
    }

    #region Request Models

    /// <summary>
    /// Request model for saving a single RFQ questionnaire response
    /// </summary>
    public class SaveRFQQuestionnaireResponseRequest
    {
        public int QuestionId { get; set; }
        public string ContextType { get; set; }
        public int ContextId { get; set; }
        public string ResponseValue { get; set; }
    }

    /// <summary>
    /// Request model for saving multiple RFQ questionnaire responses
    /// </summary>
    public class SaveMultipleRFQResponsesRequest
    {
        public string ContextType { get; set; }
        public int ContextId { get; set; }
        public List<RFQQuestionnaireResponseItem> Responses { get; set; } = new List<RFQQuestionnaireResponseItem>();
    }

    /// <summary>
    /// Individual response item
    /// </summary>
    public class RFQQuestionnaireResponseItem
    {
        public int QuestionId { get; set; }
        public string ResponseValue { get; set; }
    }

    /// <summary>
    /// Request model for validating RFQ questionnaire
    /// </summary>
    public class ValidateRFQQuestionnaireRequest
    {
        public int QuestionnaireId { get; set; }
        public string ContextType { get; set; }
        public int ContextId { get; set; }
    }

    /// <summary>
    /// Request model for completing RFQ questionnaire
    /// </summary>
    public class CompleteRFQQuestionnaireRequest
    {
        public int QuestionnaireId { get; set; }
        public string ContextType { get; set; }
        public int ContextId { get; set; }
    }

    #endregion
}
