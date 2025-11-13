using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Customers;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    public class SupplierService : ISupplierService
    {
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;

        public SupplierService(
            IWorkContext workContext,
            ICustomerService customerService)
        {
            _workContext = workContext;
            _customerService = customerService;
        }

        public async Task<bool> IsCurrentUserSupplierAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            return await IsCustomerSupplierAsync(customer);
        }

        public async Task<bool> IsCustomerSupplierAsync(Customer customer)
        {
            if (customer == null)
                return false;

            // Use the system name directly as required by IsInCustomerRoleAsync
            return await _customerService.IsInCustomerRoleAsync(customer, "Suppliers");
        }

        public async Task<Customer> GetCurrentSupplierAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (await IsCustomerSupplierAsync(customer))
                return customer;
            return null;
        }
    }
}
