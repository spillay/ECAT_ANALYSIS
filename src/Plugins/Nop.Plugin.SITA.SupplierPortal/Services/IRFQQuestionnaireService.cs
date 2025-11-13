using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models.Disclosure;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// RFQQuestionnaire service interface
    /// </summary>
    public partial interface IRFQQuestionnaireService
    {
        #region RFQQuestionnaire Management

        /// <summary>
        /// Gets a questionnaire by ID
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <returns>RFQQuestionnaire</returns>
        Task<RFQQuestionnaire> GetRFQQuestionnaireByIdAsync(int questionnaireId);

        /// <summary>
        /// Gets questionnaires by type
        /// </summary>
        /// <param name="questionnaireType">RFQQuestionnaire type</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of questionnaires</returns>
        Task<IList<RFQQuestionnaire>> GetRFQQuestionnairesByTypeAsync(string questionnaireType, bool? isActive = true);

        /// <summary>
        /// Creates a new questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        Task InsertRFQQuestionnaireAsync(RFQQuestionnaire questionnaire);

        /// <summary>
        /// Updates a questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        Task UpdateRFQQuestionnaireAsync(RFQQuestionnaire questionnaire);

        /// <summary>
        /// Deletes a questionnaire
        /// </summary>
        /// <param name="questionnaire">RFQQuestionnaire</param>
        /// <returns>Task</returns>
        Task DeleteRFQQuestionnaireAsync(RFQQuestionnaire questionnaire);

        #endregion

        #region RFQQuestionnaire Questions

        /// <summary>
        /// Gets questions for a questionnaire
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="category">Optional category filter</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of questions</returns>
        Task<IList<RFQQuestion>> GetRFQQuestionsAsync(int questionnaireId, string category = null, bool? isActive = true);

        /// <summary>
        /// Gets a questionnaire question by ID
        /// </summary>
        /// <param name="questionId">Question ID</param>
        /// <returns>RFQQuestionnaire question</returns>
        Task<RFQQuestion> GetRFQQuestionByIdAsync(int questionId);

        /// <summary>
        /// Gets a questionnaire question by key
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="questionKey">Question key</param>
        /// <returns>RFQQuestionnaire question</returns>
        Task<RFQQuestion> GetRFQQuestionByKeyAsync(int questionnaireId, string questionKey);

        /// <summary>
        /// Creates a new questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        Task InsertRFQQuestionAsync(RFQQuestion question);

        /// <summary>
        /// Updates a questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        Task UpdateRFQQuestionAsync(RFQQuestion question);

        /// <summary>
        /// Deletes a questionnaire question
        /// </summary>
        /// <param name="question">RFQQuestionnaire question</param>
        /// <returns>Task</returns>
        Task DeleteRFQQuestionAsync(RFQQuestion question);

        #endregion

        #region Question Options

        /// <summary>
        /// Gets options for a question
        /// </summary>
        /// <param name="questionId">Question ID</param>
        /// <param name="isActive">Filter by active status</param>
        /// <returns>List of question options</returns>
        Task<IList<RFQQuestionOption>> GetQuestionOptionsAsync(int questionId, bool? isActive = true);

        /// <summary>
        /// Creates a new question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        Task InsertQuestionOptionAsync(RFQQuestionOption option);

        /// <summary>
        /// Updates a question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        Task UpdateQuestionOptionAsync(RFQQuestionOption option);

        /// <summary>
        /// Deletes a question option
        /// </summary>
        /// <param name="option">Question option</param>
        /// <returns>Task</returns>
        Task DeleteQuestionOptionAsync(RFQQuestionOption option);

        #endregion

        #region Responses

        /// <summary>
        /// Gets responses for a specific context
        /// </summary>
        /// <param name="contextType">Context type (RFQSubmission, RFQPublication, etc.)</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionnaireId">Optional questionnaire ID filter</param>
        /// <returns>List of responses</returns>
        Task<IList<RFQQuestionResponse>> GetResponsesAsync(string contextType, int contextId, int? questionnaireId = null);

        /// <summary>
        /// Gets a specific response
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionId">Question ID</param>
        /// <returns>Response</returns>
        Task<RFQQuestionResponse> GetResponseAsync(string contextType, int contextId, int questionId);

        /// <summary>
        /// Saves a response
        /// </summary>
        /// <param name="response">Response</param>
        /// <returns>Task</returns>
        Task SaveResponseAsync(RFQQuestionResponse response);

        /// <summary>
        /// Saves multiple responses
        /// </summary>
        /// <param name="responses">List of responses</param>
        /// <returns>Task</returns>
        Task SaveResponsesAsync(IList<RFQQuestionResponse> responses);

        /// <summary>
        /// Deletes responses for a context
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Task</returns>
        Task DeleteResponsesAsync(string contextType, int contextId);

        #endregion

        #region Helper Methods

        /// <summary>
        /// Gets available question categories for a questionnaire type
        /// </summary>
        /// <param name="questionnaireType">RFQQuestionnaire type</param>
        /// <returns>List of categories</returns>
        Task<IList<string>> GetQuestionCategoriesAsync(string questionnaireType);

        /// <summary>
        /// Validates responses for a questionnaire
        /// </summary>
        /// <param name="questionnaireId">RFQQuestionnaire ID</param>
        /// <param name="responses">Responses to validate</param>
        /// <returns>Validation result</returns>
        Task<DisclosureValidationResult> ValidateResponsesAsync(int questionnaireId, IDictionary<string, string> responses);

        /// <summary>
        /// Converts legacy disclosure responses to questionnaire format
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="responses">Legacy responses</param>
        /// <returns>Task</returns>
        Task ConvertLegacyResponsesAsync(string contextType, int contextId, IDictionary<string, string> responses);

        /// <summary>
        /// Gets responses for a context as a dictionary for easy lookup
        /// </summary>
        /// <param name="contextType">Context type (RFQSubmission, RFQPublication, etc.)</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Dictionary with question ID as key and response as value</returns>
        Task<Dictionary<int, string>> GetResponsesDictionaryAsync(string contextType, int contextId);

        /// <summary>
        /// Marks questionnaire as completed for a context
        /// </summary>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <returns>True if successfully marked as complete, false otherwise</returns>
        Task<bool> MarkQuestionnaireCompleteAsync(string contextType, int contextId, int questionnaireId);

        /// <summary>
        /// Gets questionnaire with responses for a specific context
        /// </summary>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>Questionnaire with populated responses</returns>
        Task<RFQQuestionnaire> GetQuestionnaireWithResponsesAsync(int questionnaireId, string contextType, int contextId);

        /// <summary>
        /// Checks if all required questions in a questionnaire have been answered
        /// </summary>
        /// <param name="questionnaireId">Questionnaire ID</param>
        /// <param name="contextType">Context type</param>
        /// <param name="contextId">Context ID</param>
        /// <returns>True if all required questions are answered, false otherwise</returns>
        Task<bool> IsQuestionnaireCompleteAsync(int questionnaireId, string contextType, int contextId);

        #endregion
    }
}
