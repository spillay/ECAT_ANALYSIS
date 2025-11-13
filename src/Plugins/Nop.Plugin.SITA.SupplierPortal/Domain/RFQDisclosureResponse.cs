using System;
using Nop.Core;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents a supplier's response to a disclosure question
    /// </summary>
    public class RFQDisclosureResponse : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the question key/identifier for dynamic form management
        /// </summary>
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or sets the question text displayed to the supplier
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the supplier's response value
        /// </summary>
        public string ResponseValue { get; set; }

        /// <summary>
        /// Gets or sets the response type (e.g., "Boolean", "Text", "MultiChoice", "Number")
        /// </summary>
        public string ResponseType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this question is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order for sorting questions
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Navigation property to the parent RFQ submission
        /// </summary>
        public virtual RFQSubmission RFQSubmission { get; set; }
    }
}
