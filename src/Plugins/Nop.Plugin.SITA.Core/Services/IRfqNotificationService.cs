using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ notification service interface
    /// </summary>
    public partial interface IRfqNotificationService
    {
        /// <summary>
        /// Sends RFQ approval request email to manager
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        /// <param name="manager">Manager customer</param>
        Task SendApprovalRequestEmailAsync(SitaRFQ rfq, Customer manager);

        /// <summary>
        /// Sends RFQ approval email to buyer
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        /// <param name="buyer">Buyer customer</param>
        Task SendApprovalEmailAsync(SitaRFQ rfq, Customer buyer);

        /// <summary>
        /// Sends RFQ rejection email to buyer
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        /// <param name="buyer">Buyer customer</param>
        /// <param name="rejectionReason">Reason for rejection</param>
        Task SendRejectionEmailAsync(SitaRFQ rfq, Customer buyer, string rejectionReason);
    }
}
