using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Vendors;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.CSD
{
    public interface ISupplierEvaluationService
    {
        /// <summary>
        /// Gets the total number of eligible suppliers in a specific province
        /// </summary>
        /// <param name="provinceId">The province ID to filter suppliers by</param>
        /// <returns>Total count of eligible suppliers</returns>
        Task<int> GetTotalEligibleSuppliersByProvinceAsync(int provinceId);

        /// <summary>
        /// Gets detailed evaluation results for a specific supplier by MAAA number
        /// </summary>
        /// <param name="maaaNumber">The MAAA number of the supplier</param>
        /// <returns>Detailed evaluation result including CSD data and eligibility status</returns>
        Task<SupplierEvaluationResult> GetSupplierEvaluationDetailsAsync(string maaaNumber);

        /// <summary>
        /// Gets a list of all eligible suppliers in a specific province with summary information
        /// </summary>
        /// <param name="provinceId">The province ID to filter suppliers by</param>
        /// <returns>List of eligible suppliers with summary details</returns>
        Task<List<SupplierSummary>> GetEligibleSuppliersByProvinceAsync(int provinceId);

        /// <summary>
        /// Checks if a specific supplier is eligible based on CSD evaluation and province
        /// </summary>
        /// <param name="maaaNumber">The MAAA number of the supplier</param>
        /// <param name="provinceId">The province ID to check against</param>
        /// <returns>True if the supplier is eligible, false otherwise</returns>
        Task<bool> IsSupplierEligibleAsync(string maaaNumber, int provinceId);

        /// <summary>
        /// Gets the count of suppliers who have been previously awarded contracts in a specific province
        /// </summary>
        /// <param name="provinceId">The province ID to filter suppliers by</param>
        /// <returns>Count of previously awarded suppliers</returns>
        Task<int> GetPreviouslyAwardedSuppliersCountAsync(int provinceId);

        /// <summary>
        /// Gets suppliers prioritized by award history, performance, and recent activity
        /// </summary>
        /// <param name="provinceId">The province ID to filter suppliers by</param>
        /// <param name="take">Number of suppliers to return (0 for all)</param>
        /// <returns>List of prioritized suppliers</returns>
        Task<List<Customer>> GetPrioritizedSuppliersByAwardsAsync(int provinceId = 0, int take = 0);

        /// <summary>
        /// Gets a balanced mix of previously awarded and new suppliers for rotation
        /// </summary>
        /// <param name="provinceId">The province ID to filter suppliers by</param>
        /// <param name="count">Total number of suppliers to select</param>
        /// <returns>Balanced list of suppliers for rotation</returns>
        Task<List<Customer>> GetSuppliersForRotationAsync(int provinceId, int count);

        /// <summary>
        /// Gets suppliers with MAAA numbers in a specific province
        /// </summary>
        /// <param name="provinceId">The province ID</param>
        /// <returns>List of suppliers with MAAA numbers</returns>
        Task<List<SupplierData>> GetSuppliersWithMaaaInProvinceAsync(int provinceId);

        /// <summary>
        /// Gets the count of suppliers with MAAA numbers in a specific province
        /// </summary>
        /// <param name="provinceId">The province ID</param>
        /// <returns>Count of suppliers with MAAA numbers</returns>
        Task<int> GetSuppliersWithMaaaCountAsync(int provinceId);
    }

    /// <summary>
    /// Represents the detailed evaluation result for a supplier
    /// </summary>
    public class SupplierEvaluationResult
    {
        /// <summary>
        /// Gets or sets whether the supplier is eligible
        /// </summary>
        public bool IsEligible { get; set; }

        /// <summary>
        /// Gets or sets the reason for eligibility or ineligibility
        /// </summary>
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the detailed CSD evaluation results
        /// </summary>
        public CsdSupplierEvaluationResult CsDetails { get; set; }

        /// <summary>
        /// Gets or sets the customer entity associated with the supplier
        /// </summary>
        public Customer Customer { get; set; }

        /// <summary>
        /// Gets or sets the vendor entity associated with the supplier
        /// </summary>
        public Vendor Vendor { get; set; }
    }

    /// <summary>
    /// Represents a summary of an eligible supplier
    /// </summary>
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
    }

    /// <summary>
    /// Represents supplier data with MAAA number information
    /// </summary>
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
}