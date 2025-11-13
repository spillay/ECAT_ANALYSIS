using System;
using Nop.Core;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents an individual item within an RFQ submission
    /// </summary>
    public class RFQSubmissionItem : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ submission identifier
        /// </summary>
        public int RFQSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets the order item identifier (links to the original NopCommerce order item)
        /// </summary>
        public int RFQItemId { get; set; }

        /// <summary>
        /// Gets or sets the unit price offered by the supplier
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Gets or sets the quantity being bid on
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Gets or sets the line total (UnitPrice * Quantity)
        /// </summary>
        public decimal LineTotal { get; set; }

        /// <summary>
        /// Gets or sets the total price (alias for LineTotal for compatibility)
        /// </summary>
        public decimal TotalPrice
        {
            get => LineTotal;
        }

        /// <summary>
        /// Gets or sets the product SKU from the original RFQ
        /// </summary>
        public string ProductSku { get; set; }

        /// <summary>
        /// Gets or sets the product name from the original RFQ
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Gets or sets the supplier's internal part number
        /// </summary>
        public string SupplierPartNumber { get; set; }

        /// <summary>
        /// Gets or sets the technical specifications offered
        /// </summary>
        public string Specifications { get; set; }

        /// <summary>
        /// Gets or sets the delivery lead time in days
        /// </summary>
        public int LeadTimeDays { get; set; }

        /// <summary>
        /// Gets or sets item-specific notes from the supplier
        /// </summary>
        public string Notes { get; set; }

        /// <summary>
        /// Navigation property to the parent RFQ submission
        /// </summary>
        public virtual RFQSubmission RFQSubmission { get; set; }

		///<summary>
		/// 20251110: SITA Dev Team: This is to access the VatInd from the DB Entity
		/// </summary>
		public bool VatInd { get; set; }
	}
}
