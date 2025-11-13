using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a model for sending evaluation messages
    /// </summary>
    public partial record SendEvaluationMessageModel : BaseNopModel
    {
        public SendEvaluationMessageModel()
        {
            AvailableMessageTypes = new List<SelectListItem>();
        }

        /// <summary>
        /// Gets or sets the bid submission identifier
        /// </summary>
        public int BidSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the bid submission reference (for display)
        /// </summary>
        public string BidSubmissionReference { get; set; }

        /// <summary>
        /// Gets or sets the RFQ title (for context)
        /// </summary>
        public string RfqTitle { get; set; }

        /// <summary>
        /// Gets or sets the supplier name (for context)
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the recipient customer identifier
        /// </summary>
        public int SupplierCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the message subject
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.EvaluationPortal.Fields.MessageSubject")]
        [Required(ErrorMessage = "Subject is required")]
        [StringLength(200, ErrorMessage = "Subject cannot exceed 200 characters")]
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.EvaluationPortal.Fields.MessageBody")]
        [Required(ErrorMessage = "Message body is required")]
        [StringLength(4000, ErrorMessage = "Message cannot exceed 4000 characters")]
        public string MessageBody { get; set; }

        /// <summary>
        /// Gets or sets the message type
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.EvaluationPortal.Fields.MessageType")]
        [Required(ErrorMessage = "Message type is required")]
        public string MessageType { get; set; }

        /// <summary>
        /// Gets or sets available message types
        /// </summary>
        public IList<SelectListItem> AvailableMessageTypes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message is urgent
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.EvaluationPortal.Fields.IsUrgent")]
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Gets or sets the response deadline
        /// </summary>
        [NopResourceDisplayName("Plugins.SITA.EvaluationPortal.Fields.ResponseDeadline")]
        public DateTime? ResponseDeadline { get; set; }

        /// <summary>
        /// Gets or sets the parent message identifier (for replies)
        /// </summary>
        public int? ParentMessageId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a reply
        /// </summary>
        public bool IsReply => ParentMessageId.HasValue;
    }
}
