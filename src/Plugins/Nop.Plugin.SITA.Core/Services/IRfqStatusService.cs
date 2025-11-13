using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ status service interface for managing status transitions
    /// </summary>
    public partial interface IRfqStatusService
    {
        /// <summary>
        /// Checks if status change is allowed
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="targetStatus">Target status</param>
        /// <param name="pluginSource">Plugin source requesting the change</param>
        /// <returns>True if status change is allowed</returns>
        Task<bool> CanChangeStatusAsync(int rfqId, RfqStatus targetStatus, string pluginSource);

        /// <summary>
        /// Changes RFQ status
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="newStatus">New status</param>
        /// <param name="changedBy">User who changed the status</param>
        /// <param name="pluginSource">Plugin source making the change</param>
        Task ChangeStatusAsync(int rfqId, RfqStatus newStatus, string changedBy, string pluginSource);

        /// <summary>
        /// Gets allowed status transitions from current status
        /// </summary>
        /// <param name="currentStatus">Current status</param>
        /// <param name="pluginSource">Plugin source requesting transitions</param>
        /// <returns>List of allowed target statuses</returns>
        Task<IList<RfqStatus>> GetAllowedStatusTransitionsAsync(RfqStatus currentStatus, string pluginSource);
    }
}
