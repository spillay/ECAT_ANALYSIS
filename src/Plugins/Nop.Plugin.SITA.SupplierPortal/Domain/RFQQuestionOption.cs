using Nop.Core;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents an option for a multiple choice question
    /// </summary>
    public partial class RFQQuestionOption : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ question ID
        /// </summary>
        public int RFQQuestionId { get; set; }

        /// <summary>
        /// Gets or sets the option value
        /// </summary>
        public string OptionValue { get; set; }

        /// <summary>
        /// Gets or sets the option display text
        /// </summary>
        public string OptionText { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the option is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the trigger action (JSON for conditional actions)
        /// </summary>
        public string TriggerAction { get; set; }

        /// <summary>
        /// Navigation property to RFQ question
        /// </summary>
        public virtual RFQQuestion RFQQuestion { get; set; }
    }
}
