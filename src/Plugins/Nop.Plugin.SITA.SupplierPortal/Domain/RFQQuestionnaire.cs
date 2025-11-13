using Nop.Core;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents an RFQ questionnaire definition that can be reused across different contexts
    /// </summary>
    public partial class RFQQuestionnaire : BaseEntity
    {
        /// <summary>
        /// Gets or sets the questionnaire name
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire type (RFQDisclosure, VendorAssessment, RFQPublication, etc.)
        /// </summary>
        public string QuestionnaireType { get; set; }

        /// <summary>
        /// Gets or sets the questionnaire version
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the questionnaire is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the questionnaire was created
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the questionnaire was last updated
        /// </summary>
        public DateTime UpdatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the customer ID who created the questionnaire
        /// </summary>
        public int CreatedByCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the instructions for completing the questionnaire
        /// </summary>
        public string Instructions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a template questionnaire
        /// </summary>
        public bool IsTemplate { get; set; }

        /// <summary>
        /// Gets or sets the category tags (JSON array)
        /// </summary>
        public string CategoryTags { get; set; }

        /// <summary>
        /// Navigation property to questions
        /// </summary>
        public virtual ICollection<RFQQuestion> Questions { get; set; }

        /// <summary>
        /// Navigation property to responses
        /// </summary>
        public virtual ICollection<RFQQuestionResponse> Responses { get; set; }
    }
}
