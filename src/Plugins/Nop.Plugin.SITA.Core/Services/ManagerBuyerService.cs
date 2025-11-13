using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Services.Customers;
using Nop.Services.Common;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// Manager-Buyer relationship service implementation
    /// </summary>
    public partial class ManagerBuyerService : IManagerBuyerService
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;

        #endregion

        #region Ctor

        public ManagerBuyerService(
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService)
        {
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the manager ID for a buyer
        /// </summary>
        public virtual async Task<int?> GetManagerIdForBuyerAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return null;

            var managerId = await _genericAttributeService.GetAttributeAsync<int?>(buyer, SitaCustomerAttributeNames.ManagerId);
            return managerId;
        }

        /// <summary>
        /// Assigns a manager to a buyer
        /// </summary>
        public virtual async Task AssignManagerToBuyerAsync(int buyerId, int managerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                throw new ArgumentException($"Buyer with ID {buyerId} not found");

            var manager = await _customerService.GetCustomerByIdAsync(managerId);
            if (manager == null)
                throw new ArgumentException($"Manager with ID {managerId} not found");

            // Verify manager has the Manager role
            if (!await IsManagerAsync(managerId))
                throw new ArgumentException($"Customer with ID {managerId} is not a manager");

            await _genericAttributeService.SaveAttributeAsync(buyer, SitaCustomerAttributeNames.ManagerId, managerId);
        }

        /// <summary>
        /// Removes manager assignment from a buyer
        /// </summary>
        public virtual async Task RemoveManagerFromBuyerAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return;

            await _genericAttributeService.SaveAttributeAsync<int?>(buyer, SitaCustomerAttributeNames.ManagerId, null);
        }

        /// <summary>
        /// Gets all buyers assigned to a specific manager
        /// </summary>
        public virtual async Task<IList<Customer>> GetBuyersForManagerAsync(int managerId)
        {
            var allCustomers = await _customerService.GetAllCustomersAsync();
            var buyers = new List<Customer>();

            foreach (var customer in allCustomers)
            {
                var customerManagerId = await _genericAttributeService.GetAttributeAsync<int?>(customer, SitaCustomerAttributeNames.ManagerId);
                if (customerManagerId.HasValue && customerManagerId.Value == managerId)
                {
                    buyers.Add(customer);
                }
            }

            return buyers;
        }

        /// <summary>
        /// Checks if a customer is a manager
        /// </summary>
        public virtual async Task<bool> IsManagerAsync(int customerId)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return false;

            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
            // Check for both "Managers" and "BuyerManager" system names
            return customerRoles.Any(r => 
                r.SystemName == "Managers" || r.Name == "Managers" ||
                r.SystemName == "BuyerManager" || r.Name == "BuyerManager");
        }

        /// <summary>
        /// Checks if a customer is a buyer
        /// </summary>
        public virtual async Task<bool> IsBuyerAsync(int customerId)
        {
            var customer = await _customerService.GetCustomerByIdAsync(customerId);
            if (customer == null)
                return false;

            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
            return customerRoles.Any(r => r.SystemName == "Buyers" || r.Name == "Buyers");
        }

        /// <summary>
        /// Gets all managers in the system
        /// </summary>
        public virtual async Task<IList<Customer>> GetAllManagersAsync()
        {
            // Check for both "Managers" and "BuyerManager" roles
            var managerRole = (await _customerService.GetAllCustomerRolesAsync())
                .FirstOrDefault(r => 
                    r.SystemName == "Managers" || r.Name == "Managers" ||
                    r.SystemName == "BuyerManager" || r.Name == "BuyerManager");

            if (managerRole == null)
                return new List<Customer>();

            var managers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { managerRole.Id });
            return managers.ToList();
        }

        /// <summary>
        /// Gets managers in the same department as the buyer
        /// </summary>
        public virtual async Task<IList<Customer>> GetManagersInSameDepartmentAsync(int buyerId)
        {
            var buyer = await _customerService.GetCustomerByIdAsync(buyerId);
            if (buyer == null)
                return new List<Customer>();

            var buyerDepartment = await _genericAttributeService.GetAttributeAsync<string>(buyer, SitaCustomerAttributeNames.Department);
            if (string.IsNullOrWhiteSpace(buyerDepartment))
            {
                // If buyer has no department, return all managers
                return await GetAllManagersAsync();
            }

            var allManagers = await GetAllManagersAsync();
            var managersInSameDepartment = new List<Customer>();

            foreach (var manager in allManagers)
            {
                var managerDepartment = await _genericAttributeService.GetAttributeAsync<string>(manager, SitaCustomerAttributeNames.Department);
                if (!string.IsNullOrWhiteSpace(managerDepartment) && 
                    managerDepartment.Equals(buyerDepartment, StringComparison.OrdinalIgnoreCase))
                {
                    managersInSameDepartment.Add(manager);
                }
            }

            return managersInSameDepartment;
        }

        #endregion
    }
}
