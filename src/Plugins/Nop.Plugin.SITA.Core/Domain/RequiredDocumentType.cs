using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;

namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents a required document type for preferential goals
    /// </summary>
    [Table("RequiredDocumentType")]
    public partial class RequiredDocumentType : BaseEntity
    {
        /// <summary>
        /// Gets or sets the unique key identifier for the document type
        /// This is used as the value in checkboxes and API calls
        /// </summary>
        public string DocumentKey { get; set; }

        /// <summary>
        /// Gets or sets the display name of the document type
        /// This is what users see in the UI
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the description of the document type
        /// Optional field for additional context
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets whether this document type is active/available for selection
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets whether this is a system-defined document type (cannot be deleted)
        /// </summary>
        public bool IsSystemDefined { get; set; }

        /// <summary>
        /// Gets or sets the display order for sorting
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the category of the document (e.g., "Identity", "Business", "Compliance")
        /// Optional field for grouping documents
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets whether this is a commonly required document
        /// Can be used for UI hints or default selections
        /// </summary>
        public bool IsCommonlyRequired { get; set; }

        /// <summary>
        /// Gets or sets when this document type was created
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets when this document type was last updated
        /// </summary>
        public DateTime UpdatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the customer ID who created this document type (for custom documents)
        /// Null for system-defined documents
        /// </summary>
        public int? CreatedByCustomerId { get; set; }
    }
}
