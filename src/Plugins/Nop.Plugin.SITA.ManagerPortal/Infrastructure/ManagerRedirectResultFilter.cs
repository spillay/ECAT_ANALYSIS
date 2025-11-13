using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core;
using Nop.Services.Customers;

namespace Nop.Plugin.SITA.ManagerPortal.Infrastructure
{
    /// <summary>
    /// Result filter to redirect managers to their dashboard after login
    /// </summary>
    public class ManagerRedirectResultFilter : IAsyncResultFilter
    {
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ManagerRedirectResultFilter(
            IWorkContext workContext,
            ICustomerService customerService,
            IHttpContextAccessor httpContextAccessor)
        {
            _workContext = workContext;
            _customerService = customerService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
        {
            // Check if this is a redirect to Homepage after login
            if (context.Result is RedirectToRouteResult redirectResult &&
                redirectResult.RouteName == "Homepage")
            {
                // Check if manager flag is set in session
                var httpContext = _httpContextAccessor.HttpContext;
                var redirectToManager = httpContext?.Session?.GetString("RedirectToManagerPortal");

                if (redirectToManager == "true")
                {
                    // Clear the flag
                    httpContext.Session.Remove("RedirectToManagerPortal");

                    // Redirect to manager portal instead
                    context.Result = new RedirectToRouteResult("ManagerPortal", null);
                }
            }

            await next();
        }
    }
}
