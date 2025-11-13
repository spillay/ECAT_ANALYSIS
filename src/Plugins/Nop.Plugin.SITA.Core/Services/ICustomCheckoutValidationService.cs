using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Plugin.SITA.Core.Models;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Represents a service for custom checkout validation
    /// </summary>
    public partial interface ICustomCheckoutValidationService
    {
        /// <summary>
        /// Validates all checkout data including custom attributes and preferential goals
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <param name="form">The form collection from the request (optional)</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateAllCheckoutDataAsync(int customerId, int storeId, IFormCollection form = null);

        /// <summary>
        /// Validates preferential goals for the customer
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidatePreferentialGoalsAsync(int customerId, int storeId,string amt);

        /// <summary>
        /// Validates checkout attributes from the form collection
        /// </summary>
        /// <param name="form">The form collection containing checkout attribute values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateCheckoutAttributesAsync(IFormCollection form);

        /// <summary>
        /// Validates interactions between checkout attributes and preferential goals
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <param name="form">The form collection containing checkout attribute values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateAttributeInteractionsAsync(int customerId, int storeId, IFormCollection form);

        /// <summary>
        /// Validates date attributes with business rules
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing the date values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateDateAttributeAsync(int attributeId, IFormCollection form);

        /// <summary>
        /// Validates date ranges (e.g., start date <= end date)
        /// </summary>
        /// <param name="form">The form collection containing date values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateDateRangesAsync(IFormCollection form);

        /// <summary>
        /// Validates decimal/money input attributes
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing the decimal values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateDecimalAttributeAsync(int attributeId, IFormCollection form);

        /// <summary>
        /// <summary>
        /// Validates time input attributes
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing the time values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        Task<ValidationResult> ValidateTimeAttributeAsync(int attributeId, IFormCollection form);
    }
}