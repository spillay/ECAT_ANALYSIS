using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ service interface
    /// </summary>
    public partial interface IRfqService
    {
        /// <summary>
        /// Gets an RFQ by identifier
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>RFQ entity</returns>
        Task<SitaRFQ> GetRfqByIdAsync(int rfqId);

        /// <summary>
        /// Gets an RFQ by RFQ number
        /// </summary>
        /// <param name="rfqNumber">RFQ number</param>
        /// <returns>RFQ entity</returns>
        Task<SitaRFQ> GetRfqByNumberAsync(string rfqNumber);

        /// <summary>
        /// Gets an RFQ by order identifier
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>RFQ entity</returns>
        Task<SitaRFQ> GetRfqByOrderIdAsync(int orderId);

        /// <summary>
        /// Gets all RFQs
        /// </summary>
        /// <param name="status">RFQ status filter; null to load all records</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetAllRfqsAsync(RfqStatus? status = null, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Inserts an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        Task InsertRfqAsync(SitaRFQ rfq);

        /// <summary>
        /// Updates an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        Task UpdateRfqAsync(SitaRFQ rfq);

        /// <summary>
        /// Deletes an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        Task DeleteRfqAsync(SitaRFQ rfq);

        /// <summary>
        /// Creates an RFQ from an order
        /// </summary>
        /// <param name="order">Order entity</param>
        /// <returns>RFQ entity</returns>
        Task<SitaRFQ> CreateRfqFromOrderAsync(Order order);
    }
}
