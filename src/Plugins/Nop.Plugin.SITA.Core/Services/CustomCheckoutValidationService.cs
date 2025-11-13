using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Nop.Core;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Models;
using Nop.Services.Attributes;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Represents a service for custom checkout validation
    /// </summary>
    public partial class CustomCheckoutValidationService : ICustomCheckoutValidationService
    {
        #region Fields

        private readonly IAttributeService<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly ICustomerService _customerService;
        private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalRepository;
        protected readonly IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeParser;

        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public CustomCheckoutValidationService(
   IAttributeService<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeService,
       IGenericAttributeService genericAttributeService,
       IWorkContext workContext,
  IStoreContext storeContext,
   ICustomerService customerService,
            IRepository<SitaRFQPreferentialGoals> preferentialGoalRepository,
        IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeParser,
            ILogger logger)
        {
            _checkoutAttributeService = checkoutAttributeService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
            _storeContext = storeContext;
            _customerService = customerService;
            _preferentialGoalRepository = preferentialGoalRepository;
            _checkoutAttributeParser = checkoutAttributeParser;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validates all checkout data including custom attributes and preferential goals
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <param name="form">The form collection from the request (optional)</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateAllCheckoutDataAsync(int customerId, int storeId, IFormCollection form = null)
        {
            var validationResults = new List<ValidationResult>();

            try
            {
                // 1. Validate preferential goals (from existing system)
                validationResults.Add(await ValidatePreferentialGoalsAsync(customerId, storeId, form["ApprovedBudget"]));

                // 2. Validate checkout attributes (including custom date and decimal logic)
                if (form != null)
                    validationResults.Add(await ValidateCheckoutAttributesAsync(form));

                // 3. Validate interactions between attributes and preferential goals
                validationResults.Add(await ValidateAttributeInteractionsAsync(customerId, storeId, form));

                // Combine all validation results
                var combinedResult = new ValidationResult { IsValid = true };

                foreach (var result in validationResults)
                {
                    if (!result.IsValid)
                    {
                        combinedResult.IsValid = false;
                        combinedResult.AddErrors(result.Errors);
                        // Merge field errors
                        foreach (var fieldError in result.FieldErrors)
                        {
                            combinedResult.AddFieldError(fieldError.Key, fieldError.Value);
                        }
                    }
                }

                return combinedResult;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateAllCheckoutDataAsync for customer {customerId}: {ex.Message}", ex);
                var errorResult = new ValidationResult();
                errorResult.AddError("An error occurred during validation. Please try again.");
                return errorResult;
            }
        }

        /// <summary>
        /// Validates preferential goals for the customer
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidatePreferentialGoalsAsync(int customerId, int storeId, string amt)
        {
            var result = new ValidationResult();

            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                if (customer == null)
                {
                    await _logger.WarningAsync($"Customer {customerId} not found for preferential goals validation");
                    result.AddError("Customer not found");
                    result.AddFieldError("PreferentialGoals", "Customer session not found");
                    return result;
                }

                // Check if customer has any draft preferential goals using direct repository access
                var draftGoals = await _preferentialGoalRepository.Table
                    .Where(pg => pg.CreatedByCustomerId == customer.Id && pg.IsDraft)
                 .ToListAsync();

                if (!draftGoals.Any())
                {
                    await _logger.WarningAsync($"No draft preferential goals found for customer {customer.Id}");
                    result.AddError("Preferential goals are required. Please configure your preferential goals before proceeding.");
                    result.AddFieldError("PreferentialGoals", "Please configure your preferential goals before proceeding");
                    return result;
                }

                //SP Check
                var point = 20;
                if (!string.IsNullOrEmpty(amt))
                {
                    var cleanAmt = amt.Replace("R", "").Replace(",", "").Trim();
                    if (decimal.TryParse(cleanAmt, out decimal number))
                    {
                        if (number >= 50000000)
                        {
                            point = 10;
                        }
                    }
                }

                // Validate total points equal exactly 20 or 10
                var totalPoints = draftGoals.Sum(pg => pg.Points);
                if (totalPoints != point)
                {
                    await _logger.WarningAsync($"Preferential goals validation failed for customer {customer.Id}. Total points: {totalPoints}, Required: {point}");
                    result.AddError($"Preferential goals must total exactly {point} points. Current total: {totalPoints} points. Please adjust your preferential goals.");
                    result.AddFieldError("PreferentialGoals", $"Total must equal {point} points (currently {totalPoints} points)");
                    return result;
                }

                // If we get here, validation passed
                await _logger.InformationAsync($"Preferential goals validation successful for customer {customer.Id}. Total points: {totalPoints}");
                result.MarkAsValid();
                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating preferential goals for customer {customerId}: {ex.Message}", ex);
                result.AddError("An error occurred while validating preferential goals. Please try again or contact support.");
                result.AddFieldError("PreferentialGoals", "Validation error occurred");
                return result;
            }
        }

        /// <summary>
        /// Validates checkout attributes from the form collection
        /// </summary>
        /// <param name="form">The form collection containing checkout attribute values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateCheckoutAttributesAsync(IFormCollection form)
        {
            var result = new ValidationResult();

            if (form == null)
            {
                result.MarkAsValid();
                return result;
            }

            try
            {
                var store = await _storeContext.GetCurrentStoreAsync();
                var checkoutAttributes = await _checkoutAttributeService.GetAllAttributesAsync();

                foreach (var attribute in checkoutAttributes)
                {
                    // Skip validation for optional "Supplier Options" field
                    if (attribute.Name?.Contains("Supplier Option", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        continue;
                    }

                    // Validate based on attribute control type
                    switch (attribute.AttributeControlType)
                    {
                        case AttributeControlType.Datepicker:
                            var dateValidation = await ValidateDateAttributeAsync(attribute.Id, form);
                            if (!dateValidation.IsValid)
                            {
                                result.AddErrors(dateValidation.Errors);
                                foreach (var fieldError in dateValidation.FieldErrors)
                                {
                                    result.AddFieldError(fieldError.Key, fieldError.Value);
                                }
                            }
                            break;

                        case AttributeControlType.TextBox:
                            // Check if this is a decimal/money field
                            if (IsTimeField(attribute))
                            {
                                var timeValidation = await ValidateTimeAttributeAsync(attribute.Id, form);
                                if (!timeValidation.IsValid)
                                {
                                    result.AddErrors(timeValidation.Errors);
                                    foreach (var fieldError in timeValidation.FieldErrors)
                                    {
                                        result.AddFieldError(fieldError.Key, fieldError.Value);
                                    }
                                }
                            }
                            else if (IsDecimalField(attribute))
                            {
                                var decimalValidation = await ValidateDecimalAttributeAsync(attribute.Id, form);
                                if (!decimalValidation.IsValid)
                                {
                                    result.AddErrors(decimalValidation.Errors);
                                    foreach (var fieldError in decimalValidation.FieldErrors)
                                    {
                                        result.AddFieldError(fieldError.Key, fieldError.Value);
                                    }
                                }
                            }
                            else
                            {
                                var textBoxStandardValidation = await ValidateAttributeAsync(attribute, form);
                                if (!textBoxStandardValidation.IsValid)
                                {
                                    result.AddErrors(textBoxStandardValidation.Errors);
                                    foreach (var fieldError in textBoxStandardValidation.FieldErrors)
                                    {
                                        result.AddFieldError(fieldError.Key, fieldError.Value);
                                    }
                                }
                            }
                            break;
                        default:
                            // For other types, use standard validation
                            var standardValidation = await ValidateAttributeAsync(attribute, form);
                            if (!standardValidation.IsValid)
                            {
                                result.AddErrors(standardValidation.Errors);
                                foreach (var fieldError in standardValidation.FieldErrors)
                                {
                                    result.AddFieldError(fieldError.Key, fieldError.Value);
                                }
                            }
                            break;
                    }
                }

                // Cross-attribute validations (e.g., date ranges)
                var dateRangeValidation = await ValidateDateRangesAsync(form);
                if (!dateRangeValidation.IsValid)
                {
                    result.AddErrors(dateRangeValidation.Errors);
                    foreach (var fieldError in dateRangeValidation.FieldErrors)
                    {
                        result.AddFieldError(fieldError.Key, fieldError.Value);
                    }
                }

                if (result.Errors.Count == 0)
                    result.MarkAsValid();

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating checkout attributes: {ex.Message}", ex);
                result.AddError("Error validating checkout attributes");
                return result;
            }
        }

        public virtual async Task<ValidationResult> ValidateAttributeAsync(CheckoutAttribute attribute, IFormCollection form)
        {
            var result = new ValidationResult();

            try
            {
                var controlId = $"checkout_attribute_{attribute.Id}";
                var fieldName = GetFieldNameForAttribute(attribute);
                var value = form[controlId].ToString();

                if (attribute.IsRequired && string.IsNullOrEmpty(value))
                {
                    result.AddError($"{attribute.Name} is required");
                    result.AddFieldError(fieldName, "This field is required");
                }
                if (attribute.ValidationMinLength.HasValue && value.Length < attribute.ValidationMinLength.Value)
                {
                    result.AddError($"{attribute.Name} must be at least {attribute.ValidationMinLength.Value} characters long");
                    result.AddFieldError(fieldName, $"Minimum {attribute.ValidationMinLength.Value} characters required");
                }
                if (attribute.ValidationMaxLength.HasValue && value.Length > attribute.ValidationMaxLength.Value)
                {
                    result.AddError($"{attribute.Name} must be at most {attribute.ValidationMaxLength.Value} characters long");
                    result.AddFieldError(fieldName, $"Maximum {attribute.ValidationMaxLength.Value} characters allowed");
                }

                if (result.Errors.Count == 0)
                    result.MarkAsValid();

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating attribute {attribute.Id}: {ex.Message}", ex);
                result.AddError("Error validating attribute");
                return result;
            }
        }

        /// <summary>
        /// Validates interactions between checkout attributes and preferential goals
        /// </summary>
        /// <param name="customerId">The customer identifier</param>
        /// <param name="storeId">The store identifier</param>
        /// <param name="form">The form collection containing checkout attribute values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateAttributeInteractionsAsync(int customerId, int storeId, IFormCollection form)
        {
            var result = new ValidationResult();

            try
            {
                // TODO: Implement business rules for attribute interactions
                result.MarkAsValid();
                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating attribute interactions: {ex.Message}", ex);
                result.AddError("Error validating checkout requirements");
                return result;
            }
        }

        /// <summary>
        /// Validates date attributes with business rules
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing the date values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateDateAttributeAsync(int attributeId, IFormCollection form)
        {
            var result = new ValidationResult();
            var store = await _storeContext.GetCurrentStoreAsync();
            var customer = await _workContext.GetCurrentCustomerAsync();

            try
            {
                var attribute = await _checkoutAttributeService.GetAttributeByIdAsync(attributeId);
                if (attribute == null)
                {
                    result.MarkAsValid();
                    return result;
                }

                var fieldName = GetFieldNameForAttribute(attribute);

                if (attribute.Name == "Briefing Session Date")
                {
                    var attributeXml = await _genericAttributeService.GetAttributeAsync<string>(customer, NopCustomerDefaults.CheckoutAttributes, store.Id);
                    var conditionMet = await _checkoutAttributeParser.IsConditionMetAsync(attribute.ConditionAttributeXml, attributeXml);
                    if (conditionMet != true)
                    {
                        result.MarkAsValid();
                        return result;
                    }
                }

                var dayKey = $"checkout_attribute_{attributeId}_day";
                var monthKey = $"checkout_attribute_{attributeId}_month";
                var yearKey = $"checkout_attribute_{attributeId}_year";

                if (form.ContainsKey(dayKey) && form.ContainsKey(monthKey) && form.ContainsKey(yearKey))
                {
                    if (int.TryParse(form[dayKey], out int day) &&
                int.TryParse(form[monthKey], out int month) &&
               int.TryParse(form[yearKey], out int year))
                    {
                        try
                        {
                            var selectedDate = new DateTime(year, month, day);

                            // Business rule: Date cannot be more than 2 years in the future
                            var maxDate = DateTime.Today.AddYears(2);
                            if (selectedDate > maxDate)
                            {
                                result.AddError($"{attribute.Name} cannot be more than 2 years in the future");
                                result.AddFieldError(fieldName, "Date cannot be more than 2 years in the future");
                            }
                        }
                        catch
                        {
                            result.AddError($"{attribute.Name} contains an invalid date");
                            result.AddFieldError(fieldName, "Invalid date");
                        }
                    }
                }
                else if (attribute.IsRequired)
                {
                    result.AddError($"{attribute.Name} is required");
                    result.AddFieldError(fieldName, "This field is required");
                }

                if (result.Errors.Count == 0)
                    result.MarkAsValid();

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating date attribute {attributeId}: {ex.Message}", ex);
                result.AddError("Error validating date field");
                return result;
            }
        }

        /// <summary>
        /// Validates date ranges (e.g., start date <= end date)
        /// </summary>
        /// <param name="form">The form collection containing date values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateDateRangesAsync(IFormCollection form)
        {
            var result = new ValidationResult();

            try
            {
                // TODO: Implement specific date range validation based on your business requirements
                result.MarkAsValid();
                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating date ranges: {ex.Message}", ex);
                result.AddError("Error validating date ranges");
                return result;
            }
        }

        /// <summary>
        /// Validates decimal/money input attributes
        /// </summary>
        /// <param name="attributeId">The checkout attribute identifier</param>
        /// <param name="form">The form collection containing the decimal values</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the validation result</returns>
        public virtual async Task<ValidationResult> ValidateDecimalAttributeAsync(int attributeId, IFormCollection form)
        {
            var result = new ValidationResult();

            try
            {
                var attribute = await _checkoutAttributeService.GetAttributeByIdAsync(attributeId);
                if (attribute == null)
                {
                    result.MarkAsValid();
                    return result;
                }

                var controlId = $"checkout_attribute_{attributeId}";
                var fieldName = GetFieldNameForAttribute(attribute);
                var value = form[controlId].ToString();

                if (!string.IsNullOrEmpty(value))
                {
                    // Remove formatting characters
                    var cleanValue = value.Replace("R", "").Replace(",", "").Trim();

                    if (decimal.TryParse(cleanValue, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal decimalValue))
                    {
                        // Business rule: Must be positive
                        if (decimalValue < 0)
                        {
                            result.AddError($"{attribute.Name} must be a positive amount");
                            result.AddFieldError(fieldName, "Must be a positive amount");
                        }
                    }
                }
                else if (attribute.IsRequired)
                {
                    result.AddError($"{attribute.Name} is required");
                    result.AddFieldError(fieldName, "This field is required");
                }

                if (result.Errors.Count == 0)
                    result.MarkAsValid();

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error validating decimal attribute {attributeId}: {ex.Message}", ex);
                result.AddError("Error validating amount field");
                return result;
            }
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Determines if a checkout attribute is a decimal/money field
        /// </summary>
        /// <param name="attribute">The checkout attribute</param>
        /// <returns>True if the attribute is a decimal field</returns>
        private static bool IsDecimalField(CheckoutAttribute attribute)
        {
            if (attribute == null)
                return false;

            // Check name patterns
            var name = attribute.Name?.ToLowerInvariant() ?? string.Empty;
            var textPrompt = attribute.TextPrompt?.ToLowerInvariant() ?? string.Empty;

            return name.Contains("amount") ||
          name.Contains("budget") ||
  name.Contains("cost") ||
             name.Contains("price") ||
         textPrompt.Contains("amount") ||
     textPrompt.Contains("budget") ||
       textPrompt.Contains("decimal") ||
        textPrompt.Contains("money");
        }

        /// <summary>
        /// Validates time input attributes
        /// </summary>
        public virtual async Task<ValidationResult> ValidateTimeAttributeAsync(int attributeId, IFormCollection form)
        {
            var result = new ValidationResult();

            try
            {
                var attribute = await _checkoutAttributeService.GetAttributeByIdAsync(attributeId);
                if (attribute == null)
                {
                    result.AddError($"Checkout attribute with ID {attributeId} not found");
                    return result;
                }

                var controlId = $"checkout_attribute_{attributeId}";
                var fieldName = GetFieldNameForAttribute(attribute);
                var value = form[controlId].ToString().Trim();

                if (!string.IsNullOrEmpty(value))
                {
                    if (IsValidTimeFormat(value))
                    {
                        if (IsBusinessHoursRequired(attribute) && !IsWithinBusinessHours(value))
                        {
                            result.AddError($"{attribute.Name}: Time must be within business hours (9:00 AM - 5:00 PM)");
                            result.AddFieldError(fieldName, "Time must be within business hours (9:00 AM - 5:00 PM)");
                        }
                    }
                    else
                    {
                        result.AddError($"{attribute.Name}: Invalid time format. Please use format like '2:30 PM' or '14:30'");
                        result.AddFieldError(fieldName, "Invalid time format");
                    }
                }
                else if (attribute.IsRequired)
                {
                    result.AddError($"{attribute.Name} is required");
                    result.AddFieldError(fieldName, "This field is required");
                }

                if (result.Errors.Count == 0)
                    result.MarkAsValid();

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error in ValidateTimeAttribute for attribute {attributeId}: {ex.Message}", ex);
                result.AddError("Error validating time field");
                return result;
            }
        }

        private static bool IsTimeField(CheckoutAttribute attribute)
        {
            if (attribute == null)
                return false;

            var name = attribute.Name?.ToLowerInvariant() ?? string.Empty;
            var textPrompt = attribute.TextPrompt?.ToLowerInvariant() ?? string.Empty;

            return name.Contains("time") ||
                  name.Contains("hour") ||
             textPrompt.Contains("time") ||
                    textPrompt.Contains("hour");
        }

        private static bool IsValidTimeFormat(string timeValue)
        {
            if (string.IsNullOrEmpty(timeValue))
                return false;

            var timePatterns = new[]
            {
         @"^(1[0-2]|0?[1-9]):([0-5][0-9])\s*(AM|PM)$",
        @"^([01]?[0-9]|2[0-3]):([0-5][0-9])$"
            };

            return timePatterns.Any(pattern =>
                 System.Text.RegularExpressions.Regex.IsMatch(timeValue, pattern,
           System.Text.RegularExpressions.RegexOptions.IgnoreCase));
        }

        private static bool IsBusinessHoursRequired(CheckoutAttribute attribute)
        {
            var textPrompt = attribute.TextPrompt?.ToLowerInvariant() ?? string.Empty;
            var name = attribute.Name?.ToLowerInvariant() ?? string.Empty;

            return textPrompt.Contains("business") || textPrompt.Contains("office") ||
       name.Contains("business") || name.Contains("office");
        }

        private static bool IsWithinBusinessHours(string timeValue)
        {
            if (!TryParseTimeToHour(timeValue, out var hour))
                return false;

            return hour >= 9 && hour < 17;
        }

        private static bool TryParseTimeToHour(string timeValue, out int hour)
        {
            hour = 0;

            if (string.IsNullOrEmpty(timeValue))
                return false;

            // Try 12-hour format first
            var match12Hour = System.Text.RegularExpressions.Regex.Match(timeValue,
             @"^(1[0-2]|0?[1-9]):([0-5][0-9])\s*(AM|PM)$",
  System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (match12Hour.Success)
            {
                var parsedHour = int.Parse(match12Hour.Groups[1].Value);
                var ampm = match12Hour.Groups[3].Value.ToUpperInvariant();

                if (ampm == "PM" && parsedHour != 12)
                    hour = parsedHour + 12;
                else if (ampm == "AM" && parsedHour == 12)
                    hour = 0;
                else
                    hour = parsedHour;

                return true;
            }

            var match24Hour = System.Text.RegularExpressions.Regex.Match(timeValue,
               @"^([01]?[0-9]|2[0-3]):([0-5][0-9])$");

            if (match24Hour.Success)
            {
                hour = int.Parse(match24Hour.Groups[1].Value);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets a friendly field name for an attribute for use in validation errors
        /// </summary>
        private static string GetFieldNameForAttribute(CheckoutAttribute attribute)
        {
            if (attribute == null)
                return "Unknown";

            // Map common attribute names to friendly field names
            var name = attribute.Name ?? string.Empty;

            if (name.Contains("Validity", StringComparison.OrdinalIgnoreCase))
                return "ValidPeriod";
            if (name.Contains("Province", StringComparison.OrdinalIgnoreCase))
                return "SupplierProvince";
            if (name.Contains("Description", StringComparison.OrdinalIgnoreCase))
                return "RFQDescription";
            if (name.Contains("Budget", StringComparison.OrdinalIgnoreCase))
                return "ApprovedBudget";
            if (name.Contains("Briefing", StringComparison.OrdinalIgnoreCase))
                return "BriefingSession";
            if (name.Contains("Publication", StringComparison.OrdinalIgnoreCase))
                return "PublicationDate";
            if (name.Contains("Closing", StringComparison.OrdinalIgnoreCase))
                return "ClosingDate";

            // Default to attribute name
            return name.Replace(" ", "");
        }

        #endregion
    }
}