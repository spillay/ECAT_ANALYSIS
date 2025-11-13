using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Data;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models.Disclosure;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// RFQQuestionnaire service implementation
    /// </summary>
    public partial class RFQQuestionnaireService : IRFQQuestionnaireService
    {
        #region Fields

        private readonly IRepository<RFQQuestionnaire> _questionnaireRepository;
        private readonly IRepository<RFQQuestion> _questionRepository;
        private readonly IRepository<RFQQuestionOption> _optionRepository;
        private readonly IRepository<RFQQuestionResponse> _responseRepository;
        private readonly IWorkContext _workContext;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public RFQQuestionnaireService(
            IRepository<RFQQuestionnaire> questionnaireRepository,
            IRepository<RFQQuestion> questionRepository,
            IRepository<RFQQuestionOption> optionRepository,
            IRepository<RFQQuestionResponse> responseRepository,
            IWorkContext workContext,
            ILogger logger)
        {
            _questionnaireRepository = questionnaireRepository;
            _questionRepository = questionRepository;
            _optionRepository = optionRepository;
            _responseRepository = responseRepository;
            _workContext = workContext;
            _logger = logger;
        }

        #endregion

        #region RFQQuestionnaire Management

        /// <summary>
        /// Gets a questionnaire by ID
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <returns>RFQQuestionnaire</returns>
        public virtual async Task<RFQQuestionnaire> GetRFQQuestionnaireByIdAsync(int questionnaireId)
        {
            return await _questionnaireRepository.GetByIdAsync(questionnaireId);
        }

        /// <summary>
        /// Gets questionnaires by type
        /// </summary>
        /// <param name="questionnaireType">RFQQuestionnaire type</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of questionnaires</returns>
        public async Task<IList<RFQQuestionnaire>> GetRFQQuestionnairesByTypeAsync(string questionnaireType, bool? isActive = true)
        {
            var query = _questionnaireRepository.Table;

            if (!string.IsNullOrEmpty(questionnaireType))
                query = query.Where(q => q.QuestionnaireType == questionnaireType);

            if (isActive.HasValue)
                query = query.Where(q => q.IsActive == isActive.Value);

            query = query.OrderBy(q => q.DisplayOrder).ThenBy(q => q.Name);

            return await query.ToListAsync();
        }

        /// <summary>
        /// Creates a new questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        public virtual async Task InsertRFQQuestionnaireAsync(RFQQuestionnaire questionnaire)
        {
            ArgumentNullException.ThrowIfNull(questionnaire);

            questionnaire.CreatedOnUtc = DateTime.UtcNow;
            questionnaire.UpdatedOnUtc = DateTime.UtcNow;

            if (questionnaire.CreatedByCustomerId == 0)
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                questionnaire.CreatedByCustomerId = currentCustomer?.Id ?? 0;
            }

            await _questionnaireRepository.InsertAsync(questionnaire);
        }

        /// <summary>
        /// Updates a questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        public virtual async Task UpdateRFQQuestionnaireAsync(RFQQuestionnaire questionnaire)
        {
            ArgumentNullException.ThrowIfNull(questionnaire);

            questionnaire.UpdatedOnUtc = DateTime.UtcNow;

            await _questionnaireRepository.UpdateAsync(questionnaire);
        }

        /// <summary>
        /// Deletes a questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        public virtual async Task DeleteRFQQuestionnaireAsync(RFQQuestionnaire questionnaire)
        {
            ArgumentNullException.ThrowIfNull(questionnaire);

            await _questionnaireRepository.DeleteAsync(questionnaire);
        }

        #endregion

        #region RFQQuestionnaire Questions

        /// <summary>
        /// Gets questions for a questionnaire
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="category">Optional category filter</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of questions</returns>
        public virtual async Task<IList<RFQQuestion>> GetRFQQuestionsAsync(int questionnaireId, string category = null, bool? isActive = true)
        {
            var query = _questionRepository.Table
                .Where(q => q.RFQQuestionnaireId == questionnaireId);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(q => q.Category == category);

            if (isActive.HasValue)
                query = query.Where(q => q.IsActive == isActive.Value);

            query = query.OrderBy(q => q.DisplayOrder).ThenBy(q => q.QuestionKey);

            var questions = await query.ToListAsync();

            // Load options for each question
            foreach (var question in questions)
            {
                question.Options = await _optionRepository.Table
                    .Where(o => o.RFQQuestionId == question.Id)
                    .OrderBy(o => o.DisplayOrder)
                    .ToListAsync();
            }

            return questions;
        }

        /// <summary>
        /// Gets a questionnaire question by ID
        /// </summary>
        /// <param name="questionId">Question ID</param>
        /// <returns>RFQQuestionnaire question</returns>
        public virtual async Task<RFQQuestion> GetRFQQuestionByIdAsync(int questionId)
        {
            return await _questionRepository.GetByIdAsync(questionId);
        }

        /// <summary>
        /// Gets a questionnaire question by key
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="questionKey">Question key</param>
        /// <returns>RFQQuestionnaire question</returns>
        public virtual async Task<RFQQuestion> GetRFQQuestionByKeyAsync(int questionnaireId, string questionKey)
        {
            if (string.IsNullOrEmpty(questionKey))
                return null;

            var query = _questionRepository.Table
                .Where(q => q.RFQQuestionnaireId == questionnaireId && q.QuestionKey == questionKey);

            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Creates a new questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        public virtual async Task InsertRFQQuestionAsync(RFQQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);

            await _questionRepository.InsertAsync(question);
        }

        /// <summary>
        /// Updates a questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        public virtual async Task UpdateRFQQuestionAsync(RFQQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);

            await _questionRepository.UpdateAsync(question);
        }

        /// <summary>
        /// Deletes a questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        public virtual async Task DeleteRFQQuestionAsync(RFQQuestion question)
        {
            ArgumentNullException.ThrowIfNull(question);

            await _questionRepository.DeleteAsync(question);
        }

        #endregion

        #region Question Options

        /// <summary>
        /// Gets options for a question
        /// </summary>
        /// <param name="questionId">Question ID</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of question options</returns>
        public virtual async Task<IList<RFQQuestionOption>> GetQuestionOptionsAsync(int questionId, bool? isActive = true)
        {
            var query = _optionRepository.Table.Where(o => o.RFQQuestionId == questionId);

            if (isActive.HasValue)
                query = query.Where(o => o.IsActive == isActive.Value);

            query = query.OrderBy(o => o.DisplayOrder).ThenBy(o => o.OptionText);

            return await query.ToListAsync();
        }

        /// <summary>
        /// Creates a new question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        public virtual async Task InsertQuestionOptionAsync(RFQQuestionOption option)
        {
            ArgumentNullException.ThrowIfNull(option);

            await _optionRepository.InsertAsync(option);
        }

        /// <summary>
        /// Updates a question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        public virtual async Task UpdateQuestionOptionAsync(RFQQuestionOption option)
        {
            ArgumentNullException.ThrowIfNull(option);

            await _optionRepository.UpdateAsync(option);
        }

        /// <summary>
        /// Deletes a question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        public virtual async Task DeleteQuestionOptionAsync(RFQQuestionOption option)
        {
            ArgumentNullException.ThrowIfNull(option);

            await _optionRepository.DeleteAsync(option);
        }

        #endregion

        #region Responses

        /// <summary>
        /// Gets responses for a specific context
        /// </summary>
        /// <param name="contextType">Context type (RFQSubmission, RFQPublication, etc.)</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionnaireId">Optional questionnaire ID filter</param>
        /// <returns>List of responses</returns>
        public virtual async Task<IList<RFQQuestionResponse>> GetResponsesAsync(string contextType, int contextId, int? questionnaireId = null)
        {
            var query = _responseRepository.Table
                .Where(r => r.ContextType == contextType && r.ContextId == contextId);

            if (questionnaireId.HasValue)
                query = query.Where(r => r.RFQQuestionnaireId == questionnaireId.Value);

            return await query.ToListAsync();
        }

        /// <summary>
        /// Gets a specific response
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionId">Question ID</param>
        /// <returns>Response</returns>
        public virtual async Task<RFQQuestionResponse> GetResponseAsync(string contextType, int contextId, int questionId)
        {
            var query = _responseRepository.Table
                .Where(r => r.ContextType == contextType &&
                           r.ContextId == contextId &&
                           r.RFQQuestionId == questionId);

            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Saves a response
        /// </summary>
        /// <param name="response">Response</param>
        /// <returns>Task</returns>
        public virtual async Task SaveResponseAsync(RFQQuestionResponse response)
        {
            ArgumentNullException.ThrowIfNull(response);

            response.RespondedOnUtc = DateTime.UtcNow;

            if (response.RespondedByCustomerId == 0)
            {
                var currentCustomer = await _workContext.GetCurrentCustomerAsync();
                response.RespondedByCustomerId = currentCustomer?.Id ?? 0;
            }

            // Check if response already exists
            var existingResponse = await GetResponseAsync(response.ContextType, response.ContextId, response.RFQQuestionId);
            var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

            if (existingResponse != null)
            {
                // Update existing response
                existingResponse.ResponseValue = response.ResponseValue;
                existingResponse.ResponseText = response.ResponseText;
                existingResponse.NumericValue = response.NumericValue;
                existingResponse.DateValue = response.DateValue;
                existingResponse.BooleanValue = response.BooleanValue;
                existingResponse.FileDownloadId = response.FileDownloadId;
                existingResponse.RespondedOnUtc = response.RespondedOnUtc;
                existingResponse.RespondedByCustomerId = response.RespondedByCustomerId;
                existingResponse.Notes = response.Notes;

                await _responseRepository.UpdateAsync(existingResponse);
            }
            else
            {
                // Insert new response
                await _responseRepository.InsertAsync(response);
            }
        }

        /// <summary>
        /// Saves multiple responses
        /// </summary>
        /// <param name="responses">List of responses</param>
        /// <returns>Task</returns>
        public virtual async Task SaveResponsesAsync(IList<RFQQuestionResponse> responses)
        {
            ArgumentNullException.ThrowIfNull(responses);

            foreach (var response in responses)
            {
                await SaveResponseAsync(response);
            }
        }

        /// <summary>
        /// Deletes responses for a context
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Task</returns>
        public virtual async Task DeleteResponsesAsync(string contextType, int contextId)
        {
            var responses = await GetResponsesAsync(contextType, contextId);

            foreach (var response in responses)
            {
                await _responseRepository.DeleteAsync(response);
            }
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets available question categories for a questionnaire type
        /// </summary>
        /// <param name="questionnaireType">RFQQuestionnaire type</param>
        /// <returns>List of categories</returns>
        public virtual async Task<IList<string>> GetQuestionCategoriesAsync(string questionnaireType)
        {
            var questionnaires = await GetRFQQuestionnairesByTypeAsync(questionnaireType, true);
            var questionnaireIds = questionnaires.Select(q => q.Id).ToList();

            if (!questionnaireIds.Any())
                return new List<string>();

            var categories = await _questionRepository.Table
                .Where(q => questionnaireIds.Contains(q.RFQQuestionnaireId) && !string.IsNullOrEmpty(q.Category))
                .Select(q => q.Category)
                .Distinct()
                .ToListAsync();

            return categories;
        }

        /// <summary>
        /// Validates responses for a questionnaire
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="responses">Responses to validate</param>
        /// <returns>Validation result</returns>
        public virtual async Task<DisclosureValidationResult> ValidateResponsesAsync(int questionnaireId, IDictionary<string, string> responses)
        {
            var result = new DisclosureValidationResult();
            var questions = await GetRFQQuestionsAsync(questionnaireId);

            foreach (var question in questions)
            {
                if (question.IsRequired)
                {
                    if (!responses.ContainsKey(question.QuestionKey) ||
                        string.IsNullOrWhiteSpace(responses[question.QuestionKey]))
                    {
                        result.Errors.Add(question.QuestionKey, $"{question.QuestionText} is required.");
                        continue;
                    }
                }

                if (responses.ContainsKey(question.QuestionKey))
                {
                    var responseValue = responses[question.QuestionKey];

                    // Validate based on question type
                    switch (question.QuestionType.ToLower())
                    {
                        case "numeric":
                            if (!decimal.TryParse(responseValue, out decimal numericValue))
                            {
                                result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must be a valid number.");
                            }
                            else
                            {
                                if (question.MinValue.HasValue && numericValue < question.MinValue.Value)
                                    result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must be at least {question.MinValue.Value}.");

                                if (question.MaxValue.HasValue && numericValue > question.MaxValue.Value)
                                    result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must not exceed {question.MaxValue.Value}.");
                            }
                            break;

                        case "text":
                        case "textarea":
                            if (question.MinLength.HasValue && responseValue.Length < question.MinLength.Value)
                                result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must be at least {question.MinLength.Value} characters long.");

                            if (question.MaxLength.HasValue && responseValue.Length > question.MaxLength.Value)
                                result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must not exceed {question.MaxLength.Value} characters.");
                            break;

                        case "date":
                            if (!DateTime.TryParse(responseValue, out _))
                                result.Errors.Add(question.QuestionKey, $"{question.QuestionText} must be a valid date.");
                            break;

                        case "multichoice":
                            var options = await GetQuestionOptionsAsync(question.Id);
                            var validOptions = options.Select(o => o.OptionValue).ToList();

                            if (question.AllowMultipleSelection)
                            {
                                var selectedOptions = responseValue.Split(',', StringSplitOptions.RemoveEmptyEntries);
                                foreach (var selectedOption in selectedOptions)
                                {
                                    if (!validOptions.Contains(selectedOption.Trim()))
                                        result.Errors.Add(question.QuestionKey, $"Invalid option selected for {question.QuestionText}.");
                                }
                            }
                            else
                            {
                                if (!validOptions.Contains(responseValue))
                                    result.Errors.Add(question.QuestionKey, $"Invalid option selected for {question.QuestionText}.");
                            }
                            break;
                    }
                }
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        /// <summary>
        /// Converts legacy disclosure responses to questionnaire format
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="responses">Legacy responses</param>
        /// <returns>Task</returns>
        public virtual async Task ConvertLegacyResponsesAsync(string contextType, int contextId, IDictionary<string, string> responses)
        {
            // This method would handle conversion from the old hardcoded format to the new questionnaire system
            // Implementation would depend on the specific migration needs
            await Task.CompletedTask;
        }

        /// <summary>
        /// Gets responses for a context as a dictionary for easy lookup
        /// </summary>
        /// <param name="contextType">Context type (RFQSubmission, RFQPublication, etc.)</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Dictionary with question ID as key and response as value</returns>
        public virtual async Task<Dictionary<int, string>> GetResponsesDictionaryAsync(string contextType, int contextId)
        {
            var responses = await GetResponsesAsync(contextType, contextId);
            return responses.ToDictionary(r => r.RFQQuestionId, r => r.ResponseValue ?? string.Empty);
        }

        /// <summary>
        /// Marks questionnaire as completed for a context
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <returns>True if successfully marked as complete, false otherwise</returns>
        public virtual async Task<bool> MarkQuestionnaireCompleteAsync(string contextType, int contextId, int questionnaireId)
        {
            try
            {
                // Check if all required questions are answered
                var isComplete = await IsQuestionnaireCompleteAsync(questionnaireId, contextType, contextId);
                if (!isComplete)
                {
                    await _logger.WarningAsync($"Cannot mark questionnaire {questionnaireId} as complete for {contextType}:{contextId} - not all required questions answered");
                    return false;
                }

                // Update context-specific completion tracking
                // For RFQSubmission context, this would be handled by the RFQService
                // For other contexts, implement specific logic here

                await _logger.InformationAsync($"Questionnaire {questionnaireId} marked as complete for {contextType}:{contextId}");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error marking questionnaire {questionnaireId} as complete for {contextType}:{contextId}", ex);
                return false;
            }
        }

        /// <summary>
        /// Gets questionnaire with responses for a specific context
        /// </summary>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Questionnaire with populated responses</returns>
        public virtual async Task<RFQQuestionnaire> GetQuestionnaireWithResponsesAsync(int questionnaireId, string contextType, int contextId)
        {
            var questionnaire = await GetRFQQuestionnaireByIdAsync(questionnaireId);
            if (questionnaire == null)
                return null;

            var responses = await GetResponsesDictionaryAsync(contextType, contextId);

            // Note: This returns the domain entity. For view models, a separate method would be needed.
            // The responses are not directly attached to the domain entity to maintain separation of concerns.

            return questionnaire;
        }

        /// <summary>
        /// Checks if all required questions in a questionnaire have been answered
        /// </summary>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>True if all required questions are answered, false otherwise</returns>
        public virtual async Task<bool> IsQuestionnaireCompleteAsync(int questionnaireId, string contextType, int contextId)
        {
            try
            {
                var questions = await GetRFQQuestionsAsync(questionnaireId, isActive: true);
                var requiredQuestions = questions.Where(q => q.IsRequired).ToList();

                if (!requiredQuestions.Any())
                    return true; // No required questions

                var responses = await GetResponsesDictionaryAsync(contextType, contextId);

                foreach (var question in requiredQuestions)
                {
                    if (!responses.TryGetValue(question.Id, out var response) || string.IsNullOrWhiteSpace(response))
                    {
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking questionnaire completion for {questionnaireId}", ex);
                return false;
            }
        }

        #endregion
    }
}
