using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.CustomerManagement.Models;

namespace Nop.Plugin.SITA.CustomerManagement.Services
{
	public interface ICustomerApiService
	{
		Task<Customer> RegisterCustomerAsync(ExternalCustomerRegisterModel model);
		Task<Customer?> GetCustomerByEmailAsync(string email);
		Task<Customer?> LoginCustomerAsync(string email);
	}
}
