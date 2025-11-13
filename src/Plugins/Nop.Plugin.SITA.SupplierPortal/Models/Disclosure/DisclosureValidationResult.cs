using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Models.Disclosure
{
    /// <summary>
    /// Represents a disclosure validation result
    /// </summary>
    public partial class DisclosureValidationResult
    {
        public DisclosureValidationResult()
        {
            Errors = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets a value indicating whether the validation is successful
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets or sets the validation errors
        /// </summary>
        public IDictionary<string, string> Errors { get; set; }

        /// <summary>
        /// Gets or sets additional validation messages
        /// </summary>
        public IList<string> Messages { get; set; } = new List<string>();
    }
}
