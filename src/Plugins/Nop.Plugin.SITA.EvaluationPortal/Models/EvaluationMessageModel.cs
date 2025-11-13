using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents an evaluation message model
    /// </summary>
    public partial record EvaluationMessageModel : BaseNopEntityModel
    {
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
        /// Gets or sets the sender customer identifier
        /// </summary>
        public int EvaluatorCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the sender name
        /// </summary>
        public string FromCustomerName { get; set; }

        /// <summary>
        /// Gets or sets the recipient customer identifier
        /// </summary>
        public int SupplierCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the recipient name
        /// </summary>
        public string ToCustomerName { get; set; }

        /// <summary>
        /// Gets or sets the message subject
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body
        /// </summary>
        public string MessageBody { get; set; }

        /// <summary>
        /// Gets or sets the message type
        /// </summary>
        public string MessageType { get; set; }

        /// <summary>
        /// Gets or sets the message type display name
        /// </summary>
        public string MessageTypeDisplayName { get; set; }

        /// <summary>
        /// Gets or sets the message creation date
        /// </summary>
        public DateTime CreatedOn { get; set; }

        /// <summary>
        /// Gets or sets the message read date
        /// </summary>
        public DateTime? ReadOn { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message has been read
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message is from an evaluator
        /// </summary>
        public bool IsFromEvaluator { get; set; }

        /// <summary>
        /// Gets or sets the reference number
        /// </summary>
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message is urgent
        /// </summary>
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Gets or sets the response deadline
        /// </summary>
        public DateTime? ResponseDeadline { get; set; }

        /// <summary>
        /// Gets or sets the parent message identifier
        /// </summary>
        public int? ParentMessageId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a reply
        /// </summary>
        public bool IsReply => ParentMessageId.HasValue;

        /// <summary>
        /// Gets or sets a value indicating whether the message has an approaching deadline
        /// </summary>
        public bool HasApproachingDeadline { get; set; }
    }
}
