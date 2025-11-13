using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Vendors;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.ECatalogue.Models;

namespace Nop.Plugin.SITA.ECatalogue.Services
{
    public class SupplierRotationInfo
    {
        public Customer Customer { get; set; }
        public int VendorId { get; set; }
        public string MaaaNumber { get; set; }
        public string LegalName { get; set; }
        public string Province { get; set; }
        public int AwardCount { get; set; }
        public DateTime LastAwardDate { get; set; }
        public bool IsEligible { get; set; }
        public bool IsAvailable { get; internal set; }
        public bool IsTaxCompliant { get; internal set; }
        public bool HasValidBEE { get; internal set; }
        public bool IsActive { get; internal set; }
    }


    public class RotationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string RfqNumber { get; set; }
        public int ProvinceId { get; set; }
        public int RequestedCount { get; set; }
        public int TotalEligible { get; set; }
        public int TotalSelected { get; set; }
        public List<SupplierSummary> SelectedSuppliers { get; set; } = new List<SupplierSummary>();
        public int TotalAvailable { get; internal set; }
    }

    public class SupplierRotationStats
    {
        public int ProvinceId { get; set; }
        public int TotalSuppliers { get; set; }
        public int EligibleSuppliers { get; set; }
        public int PreviouslyAwarded { get; set; }
        public int AvailableSuppliers { get; internal set; }
    }
    public class SupplierData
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
        /// Gets or sets the customer entity
        /// </summary>
        public Customer Customer { get; set; }

        /// <summary>
        /// Gets or sets the vendor entity
        /// </summary>
        public Vendor Vendor { get; set; }
    }
    public interface ISupplierRotationService
    {
        //Task<RotationResult> RotateSuppliersAsync(int provinceId, int requiredSuppliers, string rfqNumber = "RFQ-75");
        Task<SupplierRotationStats> GetSupplierRotationStatsAsync(int provinceId);
        Task<List<SupplierRotationInfo>> GetEligibleSuppliersForRotationAsync(int provinceId);
        //Task<int> GetEligibleSuppliersCountAsync(int provinceId);

        //Task<int> GetAvailableSuppliersCountAsync(int provinceId);

    }
}

