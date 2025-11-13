using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.Core.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Supplier rotation service interface
    /// </summary>
    public interface ISupplierRotationService
    {
        /// <summary>
        /// Gets suppliers for an RFQ based on business rules:
        /// - Budget <= 1M: Use rotation 
        /// - Budget > 1M: All suppliers in province
        /// - Buyer can override default behavior
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        /// <returns>List of customers (suppliers) to send RFQ notifications to</returns>
        Task<IList<Customer>> GetSuppliersForRFQAsync(SitaRFQ rfq);

        /// <summary>
        /// Gets all active suppliers in a specific province through their contracts
        /// </summary>
        /// <param name="provinceId">Province identifier</param>
        /// <returns>List of suppliers with active contracts in the province</returns>
        Task<IList<Customer>> GetSuppliersInProvinceAsync(int provinceId);

        /// <summary>
        /// Applies rotation logic to select a subset of suppliers
        /// Ensures fair distribution and avoids consecutive selections
        /// </summary>
        /// <param name="suppliers">Available suppliers pool</param>
        /// <param name="provinceId">Province identifier for rotation tracking</param>
        /// <param name="count">Number of suppliers to select</param>
        /// <returns>Selected suppliers for rotation</returns>
        Task<IList<Customer>> ApplyRotationLogicAsync(IList<Customer> suppliers, int provinceId, int count);

        /// <summary>
        /// Updates rotation state after supplier selection
        /// </summary>
        /// <param name="provinceId">Province identifier</param>
        /// <param name="selectedSupplierIds">IDs of selected suppliers</param>
        /// <returns>Task representing the asynchronous operation</returns>
        Task UpdateRotationStateAsync(int provinceId, IList<int> selectedSupplierIds);

        /// <summary>
        /// Gets the current rotation state for a province
        /// Creates new state if none exists
        /// </summary>
        /// <param name="provinceId">Province identifier</param>
        /// <returns>Supplier rotation state</returns>
        Task<Domain.SupplierRotationState> GetOrCreateRotationStateAsync(int provinceId);
    }
}