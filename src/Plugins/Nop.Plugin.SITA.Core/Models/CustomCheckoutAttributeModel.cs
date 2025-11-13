using System.Collections.Generic;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.Core.Models
{
    /// <summary>
    /// Represents a custom checkout attribute model with enhanced capabilities
    /// </summary>
    public partial record CustomCheckoutAttributeModel : BaseNopModel
    {
        #region Ctor

        public CustomCheckoutAttributeModel()
        {
            CustomData = new Dictionary<string, object>();
            ValidationRules = new Dictionary<string, object>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the checkout attribute identifier
        /// </summary>
        public int AttributeId { get; set; }

        /// <summary>
        /// Gets or sets the custom checkout attribute type
        /// </summary>
        public CustomCheckoutAttributeType CustomType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this attribute is mandatory
        /// </summary>
        public bool IsMandatory { get; set; }

        /// <summary>
        /// Gets or sets the validation rules for this attribute
        /// </summary>
        public Dictionary<string, object> ValidationRules { get; set; }

        /// <summary>
        /// Gets or sets custom data associated with this attribute
        /// </summary>
        public Dictionary<string, object> CustomData { get; set; }

        /// <summary>
        /// Gets or sets the current value of the attribute
        /// </summary>
        public string CurrentValue { get; set; }

        /// <summary>
        /// Gets or sets the display name for the attribute
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the placeholder text for input fields
        /// </summary>
        public string PlaceholderText { get; set; }

        /// <summary>
        /// Gets or sets the help text for the attribute
        /// </summary>
        public string HelpText { get; set; }

        #endregion
    }

    /// <summary>
    /// Custom checkout attribute types for enhanced rendering
    /// </summary>
    public enum CustomCheckoutAttributeType
    {
        /// <summary>
        /// Standard checkout attribute (use default rendering)
        /// </summary>
        Standard = 0,

        /// <summary>
        /// Display user profile information
        /// </summary>
        UserProfile = 100,

        /// <summary>
        /// Preferential goals widget integration
        /// </summary>
        PreferentialGoals = 101,

        /// <summary>
        /// Enhanced decimal input with currency formatting
        /// </summary>
        DecimalInput = 102,

        /// <summary>
        /// Enhanced date picker with business rule validation
        /// </summary>
        DatePicker = 103,

        /// <summary>
        /// Cross-field validation (e.g., date ranges)
        /// </summary>
        CrossFieldValidation = 104
    }
}