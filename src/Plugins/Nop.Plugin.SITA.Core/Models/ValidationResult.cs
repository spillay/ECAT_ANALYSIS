using System.Collections.Generic;

namespace Nop.Plugin.SITA.Core.Models
{
    /// <summary>
    /// Represents the result of a validation operation
    /// </summary>
    public partial class ValidationResult
    {
        #region Ctor

        public ValidationResult()
        {
            Errors = new List<string>();
            FieldErrors = new Dictionary<string, string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether the validation passed
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets or sets the list of validation error messages
        /// </summary>
        public IList<string> Errors { get; set; }

        /// <summary>
        /// Gets or sets field-specific validation errors (fieldName => errorMessage)
        /// </summary>
        public Dictionary<string, string> FieldErrors { get; set; }

        /// <summary>
        /// Gets or sets additional context data for the validation
        /// </summary>
        public Dictionary<string, object> Context { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Adds an error message to the validation result
        /// </summary>
        /// <param name="errorMessage">The error message to add</param>
        public void AddError(string errorMessage)
        {
            IsValid = false;
            Errors.Add(errorMessage);
        }

        /// <summary>
        /// Adds multiple error messages to the validation result
        /// </summary>
        /// <param name="errorMessages">The error messages to add</param>
        public void AddErrors(IEnumerable<string> errorMessages)
        {
            foreach (var error in errorMessages)
            {
                AddError(error);
            }
        }

        /// <summary>
        /// Adds a field-specific error message
        /// </summary>
        /// <param name="fieldName">The name of the field that has an error</param>
        /// <param name="errorMessage">The error message for the field</param>
        public void AddFieldError(string fieldName, string errorMessage)
        {
            IsValid = false;
            if (!FieldErrors.ContainsKey(fieldName))
            {
                FieldErrors[fieldName] = errorMessage;
            }
        }

        /// <summary>
        /// Marks the validation as successful
        /// </summary>
        public void MarkAsValid()
        {
            IsValid = true;
        }

        #endregion
    }
}