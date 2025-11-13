using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Models.EvaluationSteps;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    /// <summary>
    /// Represents the evaluation step completion service interface
    /// </summary>
    public interface IEvaluationStepCompletionService
    {
        /// <summary>
        /// Determines if the Administrative Responsiveness step is complete for the RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step is complete; otherwise false
        /// </returns>
        Task<bool> IsAdministrativeStepCompleteAsync(int rfqId);

        /// <summary>
        /// Determines if the Technical Mandatory Responsiveness step is complete for the RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step is complete; otherwise false
        /// </returns>
        Task<bool> IsTechnicalStepCompleteAsync(int rfqId);

        /// <summary>
        /// Determines if the Special Conditions Verification step is complete for the RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step is complete; otherwise false
        /// </returns>
        Task<bool> IsSpecialConditionsStepCompleteAsync(int rfqId);

        /// <summary>
        /// Determines if the Pricing Calculation step is complete for the RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step is complete; otherwise false
        /// </returns>
        Task<bool> IsPricingCalculationStepCompleteAsync(int rfqId);

        /// <summary>
        /// Gets the current step that should be displayed based on completion status
        /// Ensures sequential progression and proper disqualification handling
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the step number (1-4) that should be displayed
        /// </returns>
        Task<int> GetCurrentStepAsync(int rfqId);

        /// <summary>
        /// Gets all step completion statuses for the RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains a tuple with all step completion statuses
        /// </returns>
        Task<(bool administrative, bool technical, bool specialConditions, bool pricing)> GetAllStepCompletionStatusAsync(int rfqId);

        /// <summary>
        /// Determines if a specific step can be accessed based on sequential completion rules
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="stepNumber">Step number to check (1-4)</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains true if step can be accessed; otherwise false
        /// </returns>
        Task<bool> CanAccessStepAsync(int rfqId, int stepNumber);
    }
}
