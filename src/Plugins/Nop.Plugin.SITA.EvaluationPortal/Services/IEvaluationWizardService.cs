using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the evaluation wizard service interface
    /// </summary>
    public interface IEvaluationWizardService
    {
        /// <summary>
        /// Prepares the main evaluation wizard model
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="step">Current step (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the evaluation wizard model
        /// </returns>
        Task<EvaluationWizardModel> PrepareEvaluationWizardModelAsync(int rfqId, int step = 1);

        /// <summary>
        /// Prepares the administrative step model
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the administrative step model
        /// </returns>
        Task<AdministrativeStepModel> PrepareAdministrativeStepModelAsync(int rfqId);

        /// <summary>
        /// Prepares the technical step model
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the technical step model
        /// </returns>
        Task<TechnicalStepModel> PrepareTechnicalStepModelAsync(int rfqId);

        /// <summary>
        /// Prepares the special conditions step model
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the special conditions step model
        /// </returns>
        Task<SpecialConditionsStepModel> PrepareSpecialConditionsStepModelAsync(int rfqId);

        /// <summary>
        /// Prepares the pricing calculation step model
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the pricing calculation step model
        /// </returns>
        Task<PricingCalculationStepModel> PreparePricingCalculationStepModelAsync(int rfqId);

        /// <summary>
        /// Validates if a user can access a specific step
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="step">Step to validate (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step can be accessed; otherwise false
        /// </returns>
        Task<bool> ValidateStepAccessAsync(int rfqId, int step);

        /// <summary>
        /// Gets the next available step for navigation
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="currentStep">Current step</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the next step number, or null if no next step available
        /// </returns>
        Task<int?> GetNextStepAsync(int rfqId, int currentStep);

        /// <summary>
        /// Gets the previous available step for navigation
        /// </summary>
        /// <param name="currentStep">Current step</param>
        /// <returns>The previous step number, or null if no previous step available</returns>
        int? GetPreviousStep(int currentStep);

        Task<CsdValidationModel> ValidateCsdRequirementsAsync(RFQSubmission submission);

        Task<bool> EvaluateClausesForSubmissionAsync(int submissionId);

        Task SaveAdministrativeEvaluationResults(int rfqId, List<object> evaluationResults, int evaluatorId);

        /// <summary>
        /// Calculates pricing scores for qualified bids using the standard formula
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the calculation result with success status and message
        /// </returns>
        Task<(bool Success, string Message, int CalculatedBidsCount)> CalculatePricingScoresAsync(int rfqId);

        Task<(bool Success, string Message, List<PreferentialGoalModel> Goals)> GetPreferentialGoalsDataAsync(int bidId, int rfqId);
        Task<(bool Success, string Message)> SavePreferentialGoalsEvaluationAsync(int bidId, List<PreferentialGoalModel> evaluationData, int evaluatorId);

        Task<(bool Success, string Message)> MarkEvaluationAsCompleteAsync(int rfqId, int evaluatorId);
    }
}
