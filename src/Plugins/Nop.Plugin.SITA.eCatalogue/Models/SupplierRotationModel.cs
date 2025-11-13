using System.Collections.Generic;
using Nop.Plugin.SITA.ECatalogue.Services;

namespace Nop.Plugin.SITA.ECatalogue.Models
{
    public class SupplierRotationModel
    {
        public int ProvinceId { get; set; }
        public int TotalSuppliers { get; set; }
        public int EligibleSuppliers { get; set; }
        public int PreviouslyAwarded { get; set; }
        public List<SupplierSummary> EligibleSupplierList { get; set; } = new List<SupplierSummary>();
        public List<ProvinceModel> AvailableProvinces { get; set; } = new List<ProvinceModel>();
        public string SelectedRfqNumber { get; set; }
        public int RequiredSuppliers { get; set; }
    }

    public class ProvinceModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class SupplierSummary
    {
        /// <summary>
        /// Gets or sets the customer ID
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Gets or sets the vendor ID
        /// </summary>
        public int VendorId { get; set; }

        /// <summary>
        /// Gets or sets the MAAA number
        /// </summary>
        public string MaaaNumber { get; set; }

        /// <summary>
        /// Gets or sets the legal name of the supplier
        /// </summary>
        public string LegalName { get; set; }

        /// <summary>
        /// Gets or sets the province where the supplier is located
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier is tax compliant
        /// </summary>
        public bool IsTaxCompliant { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier has a valid BEE certificate
        /// </summary>
        public bool HasValidBEE { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier is active
        /// </summary>
        public bool IsActive { get; set; }
        public bool IsEligible { get; set; }
        public int AwardCount { get; set; }
        public bool IsAvailable { get; internal set; }
    }
}