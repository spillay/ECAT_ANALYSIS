using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.SupplierPortal.Models;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Represents the preferential goal cache service interface
    /// </summary>
    public interface IPreferentialGoalCacheService
    {
        /// <summary>
        /// Gets preferential goals for an RFQ with caching
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of preferential goals
        /// </returns>
        Task<IList<SitaRFQPreferentialGoals>> GetPreferentialGoalsByRfqIdAsync(int rfqId);

        /// <summary>
        /// Gets preferential goals for an Order (OrderId) with caching
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of preferential goals
        /// </returns>
        Task<IList<SitaRFQPreferentialGoals>> GetPreferentialGoalsByOrderIdAsync(int orderId);

        /// <summary>
        /// Gets enriched preferential goal responses for a submission
        /// </summary>
        /// <param name="submissionId">RFQ submission identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the list of enriched preferential goal responses
        /// </returns>
        Task<IList<PreferentialGoalResponseModel>> GetEnrichedPreferentialGoalResponsesAsync(int submissionId);

        /// <summary>
        /// Gets all preferential goals metadata with caching
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// The task result contains the dictionary of preferential goals indexed by ID
        /// </returns>
        Task<IDictionary<int, SitaRFQPreferentialGoals>> GetAllPreferentialGoalsAsync();

        /// <summary>
        /// Clears preferential goals cache for a specific RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        Task ClearRfqPreferentialGoalsCacheAsync(int rfqId);

        /// <summary>
        /// Clears preferential goals cache for a specific Order
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        Task ClearOrderPreferentialGoalsCacheAsync(int orderId);

        /// <summary>
        /// Clears all preferential goals cache
        /// </summary>
        /// <returns>
        /// A task that represents the asynchronous operation
        /// </returns>
        Task ClearAllPreferentialGoalsCacheAsync();
    }
}
