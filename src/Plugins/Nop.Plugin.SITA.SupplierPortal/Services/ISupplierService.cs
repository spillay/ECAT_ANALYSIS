using Nop.Core.Domain.Customers;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    public interface ISupplierService
    {
        Task<bool> IsCurrentUserSupplierAsync();
        Task<bool> IsCustomerSupplierAsync(Customer customer);
        Task<Customer> GetCurrentSupplierAsync();
    }
}
