using Nop.Core;
using System;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents a response to an RFQ question in any context
    /// </summary>
    public partial class RFQQuestionResponse : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ questionnaire ID
        /// </summary>
        public int RFQQuestionnaireId { get; set; }

        /// <summary>
        /// Gets or sets the RFQ question ID
        /// </summary>
        public int RFQQuestionId { get; set; }

        /// <summary>
        /// Gets or sets the context type (RFQSubmission, RFQPublication, VendorAssessment, etc.)
        /// </summary>
        public string ContextType { get; set; }

        /// <summary>
        /// Gets or sets the context ID (ID of the related entity)
        /// </summary>
        public int ContextId { get; set; }

        /// <summary>
        /// Gets or sets the response value (for text, multichoice, etc.)
        /// </summary>
        public string ResponseValue { get; set; }

        /// <summary>
        /// Gets or sets the response text for display purposes
        /// </summary>
        public string ResponseText { get; set; }

        /// <summary>
        /// Gets or sets the numeric value for numeric responses
        /// </summary>
        public decimal? NumericValue { get; set; }

        /// <summary>
        /// Gets or sets the date value for date responses
        /// </summary>
        public DateTime? DateValue { get; set; }

        /// <summary>
        /// Gets or sets the boolean value for yes/no responses
        /// </summary>
        public bool? BooleanValue { get; set; }

        /// <summary>
        /// Gets or sets the file download ID for file upload responses
        /// </summary>
        public int? FileDownloadId { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the response was submitted
        /// </summary>
        public DateTime RespondedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the customer ID who submitted the response
        /// </summary>
        public int RespondedByCustomerId { get; set; }

        /// <summary>
        /// Gets or sets additional notes for the response
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Navigation property to RFQ questionnaire
        /// </summary>
        public virtual RFQQuestionnaire RFQQuestionnaire { get; set; }

        /// <summary>
        /// Navigation property to RFQ question
        /// </summary>
        public virtual RFQQuestion RFQQuestion { get; set; }
    }
}
