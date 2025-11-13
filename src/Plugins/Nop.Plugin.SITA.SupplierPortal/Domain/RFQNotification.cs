using Nop.Core;
using System;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents an RFQ notification
    /// </summary>
    public class RFQNotification : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ identifier (maps to OrderId)
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the supplier identifier (maps to CustomerId with role Suppliers)
        /// </summary>
        public int SupplierId { get; set; }

        /// <summary>
        /// Gets or sets the notification type (e.g., RFQ Sent, Submission Reminder, etc.)
        /// </summary>
        public string NotificationType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the notification has been acknowledged
        /// </summary>
        public bool IsAcknowledged { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the notification was acknowledged
        /// </summary>
        public DateTime? AcknowledgedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the date and time of entity creation
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }
    }
}
