using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.ManagerPortal.Models;
using Nop.Services.Customers;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.ManagerPortal.Components
{
    /// <summary>
    /// Manager selection component for buyer registration and profile updates
    /// </summary>
    public partial class ManagerSelectionViewComponent : NopViewComponent
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly IManagerBuyerService _managerBuyerService;

        #endregion

        #region Ctor

        public ManagerSelectionViewComponent(
            ICustomerService customerService,
            IWorkContext workContext,
            IManagerBuyerService managerBuyerService)
        {
            _customerService = customerService;
            _workContext = workContext;
            _managerBuyerService = managerBuyerService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Invoke the manager selection component
        /// </summary>
        /// <param name="customerId">Customer identifier (for profile updates)</param>
        /// <param name="isRegistration">Whether this is for registration or profile update</param>
        /// <returns>View component result</returns>
        public async Task<IViewComponentResult> InvokeAsync(int? customerId = null, bool isRegistration = false)
        {
            var model = new ManagerSelectionModel
            {
                IsRegistration = isRegistration
            };

            if (customerId.HasValue)
            {
                var customer = await _customerService.GetCustomerByIdAsync(customerId.Value);
                if (customer != null)
                {
                    // Get current manager if assigned
                    var currentManagerId = await _managerBuyerService.GetManagerIdForBuyerAsync(customerId.Value);
                    model.SelectedManagerId = currentManagerId;
                    
                    // Get managers in same department
                    var managersInDepartment = await _managerBuyerService.GetManagersInSameDepartmentAsync(customerId.Value);
                    model.AvailableManagers = managersInDepartment.Select(m => new ManagerOption
                    {
                        Id = m.Id,
                        Name = _customerService.GetCustomerFullNameAsync(m).Result,
                        Email = m.Email,
                        Department = _customerService.GetCustomerFullNameAsync(m).Result // This would be replaced with actual department logic
                    }).ToList();
                }
            }
            else
            {
                // For registration, show all managers
                var allManagers = await _managerBuyerService.GetAllManagersAsync();
                model.AvailableManagers = allManagers.Select(m => new ManagerOption
                {
                    Id = m.Id,
                    Name = _customerService.GetCustomerFullNameAsync(m).Result,
                    Email = m.Email,
                    Department = m.Company ?? "Not Specified"
                }).ToList();
            }

            return View("~/Plugins/SITA.ManagerPortal/Views/Components/ManagerSelection/Default.cshtml", model);
        }

        #endregion
    }
}