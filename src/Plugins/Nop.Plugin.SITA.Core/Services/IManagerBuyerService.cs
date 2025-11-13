using Nop.Core.Domain.Customers;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Manager-Buyer relationship service interface
    /// </summary>
    public partial interface IManagerBuyerService
    {
        /// <summary>
        /// Gets the manager ID for a buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer identifier</param>
        /// <returns>Manager customer identifier or null if not assigned</returns>
        Task<int?> GetManagerIdForBuyerAsync(int buyerId);

        /// <summary>
        /// Assigns a manager to a buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer identifier</param>
        /// <param name="managerId">Manager customer identifier</param>
        Task AssignManagerToBuyerAsync(int buyerId, int managerId);

        /// <summary>
        /// Removes manager assignment from a buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer identifier</param>
        Task RemoveManagerFromBuyerAsync(int buyerId);

        /// <summary>
        /// Gets all buyers assigned to a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <returns>List of buyer customers</returns>
        Task<IList<Customer>> GetBuyersForManagerAsync(int managerId);

        /// <summary>
        /// Checks if a customer is a manager
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>True if customer is a manager</returns>
        Task<bool> IsManagerAsync(int customerId);

        /// <summary>
        /// Checks if a customer is a buyer
        /// </summary>
        /// <param name="customerId">Customer identifier</param>
        /// <returns>True if customer is a buyer</returns>
        Task<bool> IsBuyerAsync(int customerId);

        /// <summary>
        /// Gets all managers in the system
        /// </summary>
        /// <returns>List of manager customers</returns>
        Task<IList<Customer>> GetAllManagersAsync();

        /// <summary>
        /// Gets managers in the same department as the buyer
        /// </summary>
        /// <param name="buyerId">Buyer customer identifier</param>
        /// <returns>List of manager customers in the same department</returns>
        Task<IList<Customer>> GetManagersInSameDepartmentAsync(int buyerId);
    }
}
