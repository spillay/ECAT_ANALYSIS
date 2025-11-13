using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.Core.Services;
using Nop.Services.Logging;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.SITA.Core.Controllers
{
    /// <summary>
    /// Custom shopping cart controller for enhanced checkout validation
    /// </summary>
    public class CustomShoppingCartController : BasePluginController
    {
        #region Fields

        private readonly ICustomCheckoutValidationService _customCheckoutValidationService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public CustomShoppingCartController(
            ICustomCheckoutValidationService customCheckoutValidationService,
            IWorkContext workContext,
            IStoreContext storeContext,
            ILogger logger)
        {
            _customCheckoutValidationService = customCheckoutValidationService;
            _workContext = workContext;
            _storeContext = storeContext;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validates all checkout data including preferential goals and custom attributes
        /// </summary>
        /// <param name="form">The form collection containing checkout data</param>
        /// <returns>JSON result indicating validation success or failure with error messages</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateAllCheckoutData(IFormCollection form)
        {
            try
            {
                var customer = await _workContext.GetCurrentCustomerAsync();
                var store = await _storeContext.GetCurrentStoreAsync();

                if (customer == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Customer session not found. Please refresh the page and try again."
                    });
                }

                var validationResult = await _customCheckoutValidationService.ValidateAllCheckoutDataAsync(
                    customer.Id, store.Id, form);

                if (!validationResult.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        errors = validationResult.Errors,
                        message = "Please correct the following errors before proceeding:"
                    });
                }

                return Json(new
                {
                    success = true,
                    message = "All validations passed successfully"
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateAllCheckoutData: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "An error occurred during validation. Please try again."
                });
            }
        }

        /// <summary>
        /// Validates checkout attributes only (real-time validation)
        /// </summary>
        /// <param name="form">The form collection containing checkout attribute values</param>
        /// <returns>JSON result indicating validation success or failure with error messages</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateCheckoutAttributes(IFormCollection form)
        {
            try
            {
                var validationResult = await _customCheckoutValidationService.ValidateCheckoutAttributesAsync(form);

                return Json(new
                {
                    success = validationResult.IsValid,
                    errors = validationResult.Errors,
                    message = validationResult.IsValid ? "Validation passed" : "Validation failed"
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateCheckoutAttributes: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "Validation error occurred"
                });
            }
        }

        /// <summary>
        /// Validates a specific date attribute
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing date values</param>
        /// <returns>JSON result indicating date validation status</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateDateAttribute(int attributeId, IFormCollection form)
        {
            try
            {
                var validationResult = await _customCheckoutValidationService.ValidateDateAttributeAsync(attributeId, form);

                return Json(new
                {
                    success = validationResult.IsValid,
                    errors = validationResult.Errors,
                    attributeId = attributeId
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateDateAttribute for attribute {attributeId}: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "Error validating date field",
                    attributeId = attributeId
                });
            }
        }

        /// <summary>
        /// Validates a specific decimal attribute
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing decimal values</param>
        /// <returns>JSON result indicating decimal validation status</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateDecimalAttribute(int attributeId, IFormCollection form)
        {
            try
            {
                var validationResult = await _customCheckoutValidationService.ValidateDecimalAttributeAsync(attributeId, form);

                return Json(new
                {
                    success = validationResult.IsValid,
                    errors = validationResult.Errors,
                    attributeId = attributeId
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateDecimalAttribute for attribute {attributeId}: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "Error validating decimal field",
                    attributeId = attributeId
                });
            }
        }
        /// <summary>
        /// Validates time input for a specific checkout attribute
        /// </summary>
        /// <param name="attributeId">The checkout attribute ID</param>
        /// <param name="form">The form data containing the time value</param>
        /// <returns>JSON result indicating validation success or failure with error messages</returns>
        [HttpPost]
        public virtual async Task<IActionResult> ValidateTimeAttribute(int attributeId, IFormCollection form)
        {
            try
            {
                var validationResult = await _customCheckoutValidationService.ValidateTimeAttributeAsync(attributeId, form);

                return Json(new
                {
                    success = validationResult.IsValid,
                    errors = validationResult.Errors,
                    attributeId = attributeId
                });
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateTimeAttribute for attribute {attributeId}: {ex.Message}", ex);
                return Json(new
                {
                    success = false,
                    message = "Error validating time field",
                    attributeId = attributeId
                });
            }
        }

        #endregion

    }
}