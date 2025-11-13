using Nop.Core;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ approval service interface
    /// </summary>
    public partial interface IRfqApprovalService
    {
        /// <summary>
        /// Submits an RFQ for manager approval
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="managerId">Manager customer identifier</param>
        /// <returns>Result with success status and error message if any</returns>
        Task<(bool Success, string ErrorMessage)> SubmitForApprovalAsync(int rfqId, int managerId);

        /// <summary>
        /// Approves an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="managerId">Manager customer identifier</param>
        /// <returns>Result with success status and error message if any</returns>
        Task<(bool Success, string ErrorMessage)> ApproveRfqAsync(int rfqId, int managerId);

        /// <summary>
        /// Rejects an RFQ
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="rejectionReason">Reason for rejection</param>
        /// <returns>Result with success status and error message if any</returns>
        Task<(bool Success, string ErrorMessage)> RejectRfqAsync(int rfqId, int managerId, string rejectionReason);

        /// <summary>
        /// Gets all pending approval RFQs for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetPendingApprovalsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets all approved RFQs for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetApprovedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets all rejected RFQs for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetRejectedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets all published RFQs for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetPublishedRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets all cancelled RFQs for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetCancelledRfqsForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Gets all RFQs under evaluation for a specific manager
        /// </summary>
        /// <param name="managerId">Manager customer identifier</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        Task<IPagedList<SitaRFQ>> GetRfqsUnderEvaluationForManagerAsync(int managerId, int pageIndex = 0, int pageSize = int.MaxValue);

        /// <summary>
        /// Validates if a buyer can submit an RFQ for approval
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <param name="buyerId">Buyer customer identifier</param>
        /// <returns>Result with validation status and error message if any</returns>
        Task<(bool IsValid, string ErrorMessage)> ValidateSubmitForApprovalAsync(int rfqId, int buyerId);

        /// <summary>
        /// Checks if a buyer has any pending or draft RFQs (one RFQ at a time rule)
        /// </summary>
        /// <param name="buyerId">Buyer customer identifier</param>
        /// <param name="excludeRfqId">RFQ ID to exclude from check (optional)</param>
        /// <returns>True if buyer has pending/draft RFQs</returns>
        Task<bool> HasPendingOrDraftRfqsAsync(int buyerId, int? excludeRfqId = null);

        /// <summary>
        /// Checks if an RFQ can be edited based on its approval status
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>True if RFQ can be edited</returns>
        Task<bool> CanEditRfqAsync(int rfqId);

        /// <summary>
        /// Marks an RFQ as edited after approval (requires re-approval)
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        Task MarkAsEditedAfterApprovalAsync(int rfqId);
    }
}
