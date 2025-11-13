using System;
using Nop.Core;
using Nop.Core.Domain.Media;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents a document attached to an RFQ submission
    /// </summary>
    public class RFQSubmissionDocument : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the download identifier (references NopCommerce Download entity)
        /// </summary>
        public int DownloadId { get; set; }

        /// <summary>
        /// Gets or sets the document type (e.g., "Technical", "Financial", "Compliance")
        /// </summary>
        public string DocumentType { get; set; }

        /// <summary>
        /// Gets or sets the document category (e.g., "Required", "Optional", "Supporting")
        /// </summary>
        public string DocumentCategory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this document is required
        /// </summary>
        public bool IsRequired { get; set; }

        /// <summary>
        /// Gets or sets the display order for sorting documents
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets the document description provided by the supplier
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the upload date and time
        /// </summary>
        public DateTime UploadedOnUtc { get; set; }

        /// <summary>
        /// Navigation property to the parent RFQ submission
        /// </summary>
        public virtual RFQSubmission RFQSubmission { get; set; }

        /// <summary>
        /// Navigation property to the NopCommerce Download entity
        /// </summary>
        public virtual Download Download { get; set; }
    }
}
