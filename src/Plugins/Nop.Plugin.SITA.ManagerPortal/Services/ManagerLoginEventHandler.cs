using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Events;
using Nop.Services.Authentication;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Events;

namespace Nop.Plugin.SITA.ManagerPortal.Services
{
    /// <summary>
    /// Event handler for manager login redirects
    /// </summary>
    public class ManagerLoginEventHandler : IConsumer<CustomerLoggedinEvent>
    {
        private readonly ICustomerService _customerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ManagerLoginEventHandler(
            ICustomerService customerService,
            IHttpContextAccessor httpContextAccessor)
        {
            _customerService = customerService;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Handle the customer logged in event
        /// </summary>
        /// <param name="eventMessage">Event message</param>
        /// <returns>A task that represents the asynchronous operation</returns>
        public async Task HandleEventAsync(CustomerLoggedinEvent eventMessage)
        {
            // Check if the logged in customer is a manager
            var customer = eventMessage.Customer;
            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);
            
            // Check if customer has Manager role
            var isManager = customerRoles.Any(role => role.Name.Equals("Managers", StringComparison.OrdinalIgnoreCase));
            
            if (isManager)
            {
                // Set a session flag to redirect to manager portal dashboard
                var httpContext = _httpContextAccessor.HttpContext;
                if (httpContext?.Session != null)
                {
                    httpContext.Session.SetString("RedirectToManagerPortal", "true");
                }
            }
        }
    }
}