using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface IRfqCancellationPdfService
    {
        Task<byte[]> GenerateCancellationPdfAsync(SitaRFQ rfq, string cancellationReason, Customer customer, string companyName);
    }
}