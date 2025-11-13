using Nop.Core;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents a question within an RFQ questionnaire
    /// </summary>
    public partial class RFQQuestion : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ questionnaire ID
        /// </summary>
        public int RFQQuestionnaireId { get; set; }

        /// <summary>
        /// Gets or sets the unique question key
        /// </summary>
        public string QuestionKey { get; set; }

        /// <summary>
        /// Gets or sets the question text
        /// </summary>
        public string QuestionText { get; set; }

        /// <summary>
        /// Gets or sets the question type (Text, YesNo, MultiChoice, Numeric, Date, TextArea, File)
        /// </summary>
        public string QuestionType { get; set; }

        /// <summary>
        /// Gets or sets the question category
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the question is active
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets the help text for the question
        /// </summary>
        public string HelpText { get; set; }

        /// <summary>
        /// Gets or sets the validation rules (JSON)
        /// </summary>
        public string ValidationRules { get; set; }

        /// <summary>
        /// Gets or sets the conditional logic (JSON)
        /// </summary>
        public string ConditionalLogic { get; set; }

        /// <summary>
        /// Gets or sets the minimum length for text responses
        /// </summary>
        public int? MinLength { get; set; }

        /// <summary>
        /// Gets or sets the maximum length for text responses
        /// </summary>
        public int? MaxLength { get; set; }

        /// <summary>
        /// Gets or sets the minimum value for numeric responses
        /// </summary>
        public decimal? MinValue { get; set; }

        /// <summary>
        /// Gets or sets the maximum value for numeric responses
        /// </summary>
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether multiple selection is allowed
        /// </summary>
        public bool AllowMultipleSelection { get; set; }

        /// <summary>
        /// Gets or sets the accepted file types for file upload questions
        /// </summary>
        public string AcceptedFileTypes { get; set; }

        /// <summary>
        /// Gets or sets the maximum file size in KB
        /// </summary>
        public int? MaxFileSize { get; set; }

        /// <summary>
        /// Navigation property to RFQ questionnaire
        /// </summary>
        public virtual RFQQuestionnaire RFQQuestionnaire { get; set; }

        /// <summary>
        /// Navigation property to question options
        /// </summary>
        public virtual ICollection<RFQQuestionOption> Options { get; set; }

        /// <summary>
        /// Navigation property to question responses
        /// </summary>
        public virtual ICollection<RFQQuestionResponse> Responses { get; set; }
    }
}
