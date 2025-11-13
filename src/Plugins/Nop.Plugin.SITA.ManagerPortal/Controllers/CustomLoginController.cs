using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Web.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.SITA.ManagerPortal.Controllers
{
    /// <summary>
    /// Custom login controller to handle manager redirects
    /// </summary>
    [HttpsRequirement]
    public class CustomLoginController : BasePublicController  
    {
        private readonly ICustomerService _customerService;
        private readonly IGenericAttributeService _genericAttributeService;
        private readonly IWorkContext _workContext;

        public CustomLoginController(
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService,
            IWorkContext workContext)
        {
            _customerService = customerService;
            _genericAttributeService = genericAttributeService;
            _workContext = workContext;
        }

        /// <summary>
        /// Check if manager should be redirected to dashboard after login
        /// </summary>
        /// <returns>Redirect result if manager, otherwise null</returns>
        public async Task<IActionResult> CheckManagerRedirect()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            
            if (customer == null || await _customerService.IsGuestAsync(customer))
                return null;

            // Check if customer has redirect flag
            var shouldRedirect = await _genericAttributeService.GetAttributeAsync<bool>(customer, "RedirectToManagerPortal");
            
            if (!shouldRedirect)
                return null;

            // Check if customer has Manager role
            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
            var isManager = customerRoles.Any(role => role.Name.Equals("Managers", StringComparison.OrdinalIgnoreCase));
            
            if (isManager)
            {
                // Clear the flag and redirect to manager portal
                await _genericAttributeService.SaveAttributeAsync(customer, "RedirectToManagerPortal", false);
                return RedirectToRoute("ManagerPortal");
            }

            return null;
        }
    }
}