using System.Threading.Tasks;
using Nop.Core.Domain.Customers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface IRFQCancellationEmailService
    {
        /// <summary>
        /// Send cancellation notification to all suppliers linked to an RFQ
        /// </summary>
        /// <param name="orderId">The OrderId of the RFQ (from SitaRFQ.OrderId)</param>
        /// <param name="cancellationReason">Reason for cancellation</param>
        /// <param name="pdfAttachment">PDF attachment bytes</param>
        /// <param name="fileName">Attachment file name</param>
        /// <param name="buyer">The buyer who cancelled the RFQ</param>
        Task SendCancellationNotificationToSuppliersAsync(int orderId, string cancellationReason, byte[] pdfAttachment = null, string fileName = null, Customer buyer = null);

        Task SendCancellationConfirmationToCustomerAsync(int customerId, string rfqNumber, string cancellationReason);
    }
}