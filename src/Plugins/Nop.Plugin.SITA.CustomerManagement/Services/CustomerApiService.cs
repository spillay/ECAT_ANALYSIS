using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.CustomerManagement.Models;
using Nop.Services.Common;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.CustomerManagement.Services
{
	public class CustomerApiService : ICustomerApiService
	{
		private readonly ICustomerService _customerService;
		private readonly IGenericAttributeService _genericAttributeService;

		public CustomerApiService(
			ICustomerService customerService,
			IGenericAttributeService genericAttributeService)
		{
			_customerService = customerService;
			_genericAttributeService = genericAttributeService;
		}

		public async Task<Customer> RegisterCustomerAsync(ExternalCustomerRegisterModel model)
		{
			var existingCustomer = await _customerService.GetCustomerByEmailAsync(model.Email);
			if (existingCustomer != null)
				return existingCustomer;

			var customer = new Customer
			{
				CustomerGuid = Guid.NewGuid(),
				Email = model.Email,
				Username = model.Email,
				CountryId = model.CountryId,
				StateProvinceId = model.StateProvinceId,
				VatNumberStatusId = 0,
				IsTaxExempt = false,
				AffiliateId = 0,
				VendorId = 0,
				HasShoppingCartItems = false,
				RequireReLogin = false,
				FailedLoginAttempts = 0,
				Active = true,
				Deleted = false,
				IsSystemAccount = false,
				CreatedOnUtc = DateTime.UtcNow,
				LastActivityDateUtc = DateTime.UtcNow,
				RegisteredInStoreId = 0,
				MustChangePassword = false,
				FirstName = model.FirstName,
				LastName = model.LastName,
				IdNumber = model.IdNumber,
				CorporateId = model.ExternalUserId
			};

			await _customerService.InsertCustomerAsync(customer);

			await _genericAttributeService.SaveAttributeAsync(customer, CustomerAttributeKeys.FirstName, model.FirstName);
			await _genericAttributeService.SaveAttributeAsync(customer, CustomerAttributeKeys.LastName, model.LastName);
			await _genericAttributeService.SaveAttributeAsync(customer, CustomerAttributeKeys.ExternalUserId, model.ExternalUserId);
			await _genericAttributeService.SaveAttributeAsync(customer, CustomerAttributeKeys.Role, model.Role);

			var customerPassword = new CustomerPassword
			{
				CustomerId = customer.Id,
				PasswordFormat = PasswordFormat.Clear, 
				Password = "ITSM_USER",
				CreatedOnUtc = DateTime.UtcNow
			};
			await _customerService.InsertCustomerPasswordAsync(customerPassword);

			var registeredRole = await _customerService.GetCustomerRoleBySystemNameAsync(NopCustomerDefaults.RegisteredRoleName);
			if (registeredRole == null)
				throw new NopException("'Registered' role could not be loaded");

			await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping
			{
				CustomerId = customer.Id,
				CustomerRoleId = registeredRole.Id
			});

			var buyersRole = await _customerService.GetCustomerRoleBySystemNameAsync("Buyers");
			if (buyersRole != null)
			{
				await _customerService.AddCustomerRoleMappingAsync(new CustomerCustomerRoleMapping
				{
					CustomerId = customer.Id,
					CustomerRoleId = buyersRole.Id
				});
			}

			return customer;
		}

		public async Task<Customer?> GetCustomerByEmailAsync(string email)
		{
			if (string.IsNullOrEmpty(email))
				return null;

			return await _customerService.GetCustomerByEmailAsync(email);
		}

		public async Task<Customer?> LoginCustomerAsync(string id)
		{
			var customer = await _customerService.GetCustomerByEmployeeNumberAsync(id);
			if (customer == null || !customer.Active || customer.Deleted)
				return null;

			customer.LastLoginDateUtc = DateTime.UtcNow;
			await _customerService.UpdateCustomerAsync(customer);

			return customer;
		}
	}
}
