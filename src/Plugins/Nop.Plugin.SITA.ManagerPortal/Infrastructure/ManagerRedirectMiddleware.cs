using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Services.Common;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.ManagerPortal.Infrastructure
{
    /// <summary>
    /// Middleware to redirect managers to their dashboard after login
    /// </summary>
    public class ManagerRedirectMiddleware
    {
        private readonly RequestDelegate _next;

        public ManagerRedirectMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, 
            IWorkContext workContext,
            ICustomerService customerService,
            IGenericAttributeService genericAttributeService)
        {
            // Only check on GET requests to avoid redirecting POST requests
            if (context.Request.Method == "GET" && !context.Response.HasStarted)
            {
                var customer = await workContext.GetCurrentCustomerAsync();
                
                if (customer != null && !await customerService.IsGuestAsync(customer))
                {
                    // Check if customer has redirect flag
                    var shouldRedirect = await genericAttributeService.GetAttributeAsync<bool>(customer, "RedirectToManagerPortal");
                    
                    if (shouldRedirect)
                    {
                        // Check if customer has Manager role
                        var customerRoles = await customerService.GetCustomerRolesAsync(customer);
                        var isManager = customerRoles.Any(role => role.Name.Equals("Managers", StringComparison.OrdinalIgnoreCase));
                        
                        if (isManager)
                        {
                            // Clear the flag and redirect to manager portal
                            await genericAttributeService.SaveAttributeAsync(customer, "RedirectToManagerPortal", false);
                            
                            // Only redirect if not already on manager portal
                            if (!context.Request.Path.StartsWithSegments("/ManagerPortal"))
                            {
                                context.Response.Redirect("/ManagerPortal");
                                return;
                            }
                        }
                    }
                }
            }

            await _next(context);
        }
    }
}