using Nop.Core;

namespace Nop.Plugin.SITA.EvaluationPortal.Domain
{
    /// <summary>
    /// Represents an evaluation-specific message between evaluator and supplier
    /// </summary>
    public partial class EvaluationMessage : BaseEntity
    {
        /// <summary>
        /// Gets or sets the bid submission identifier
        /// </summary>
        public int BidSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the sender customer identifier (evaluator)
        /// </summary>
        public int EvaluatorCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the recipient customer identifier (supplier)
        /// </summary>
        public int SupplierCustomerId { get; set; }

        /// <summary>
        /// Gets or sets the message subject
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the message body
        /// </summary>
        public string MessageBody { get; set; }

        /// <summary>
        /// Gets or sets the message creation date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the message read date
        /// </summary>
        public DateTime? ReadOnUtc { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message has been read
        /// </summary>
        public bool IsRead { get; set; }

        /// <summary>
        /// Gets or sets the message type identifier
        /// </summary>
        public int MessageType { get; set; }

        /// <summary>
        /// Gets or sets the message type enum
        /// </summary>
        public EvaluationMessageType MessageTypeEnum
        {
            get => (EvaluationMessageType)MessageType;
            set => MessageType = (int)value;
        }

        /// <summary>
        /// Gets or sets the parent message identifier for threading
        /// </summary>
        public int? ParentMessageId { get; set; }

        /// <summary>
        /// Gets or sets the reference number for tracking
        /// </summary>
        // public string ReferenceNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the message is urgent
        /// </summary>
        public bool IsUrgent { get; set; }

        /// <summary>
        /// Gets or sets the message deadline (if applicable)
        /// </summary>
        public DateTime? ResponseDeadlineUtc { get; set; }
    }
}
