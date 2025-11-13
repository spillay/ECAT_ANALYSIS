using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;

namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents RFQ preferential goals entity
    /// </summary>
    [Table("SitaRFQPreferentialGoals")]
    public partial class SitaRFQPreferentialGoals : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RfqId { get; set; }

        /// <summary>
        /// Gets or sets the Preferential Goal identifier
        /// </summary>
        public string PreferentialGoal { get; set; }

        /// <summary>
        /// Gets or sets the Preferential Goal percentage
        /// </summary>
        public string Percentage { get; set; }

        /// <summary>
        /// Gets or sets the Preferential Goal points
        /// </summary>
        public int Points { get; set; }

        /// <summary>
        /// Navigation property to the associated RFQ
        /// </summary>
        [ForeignKey("RfqId")]
        public virtual SitaRFQ Rfq { get; set; }

        public int OrderId { get; set; } // Maps to NopCommerce Order.Id

        /// <summary>
        /// Indicates whether this row is a draft (not yet linked to an Order)
        /// </summary>
        public bool IsDraft { get; set; }

        /// <summary> 
        /// Optional draft grouping key to correlate multiple rows created during a session
        /// </summary>
        public Guid? DraftKey { get; set; }

        /// <summary>
        /// Customer who created the draft (nullable for anonymous)
        /// </summary>
        public int? CreatedByCustomerId { get; set; }

        /// <summary>
        /// When the draft row was created
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// The list of required documents for this preferential goal
        /// Stored as a comma-separated string
        /// </summary>
        public string RequiredDocuments { get; set; }
    }
}