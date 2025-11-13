using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.ManagerPortal.Models;
using Nop.Services.Customers;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;
using System.Linq;

namespace Nop.Plugin.SITA.ManagerPortal.Components
{
    [ViewComponent(Name = "ManagerPortalNavigation")]
    public class ManagerPortalNavigationViewComponent : NopViewComponent
    {
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly IManagerBuyerService _managerBuyerService;
        private readonly IRfqService _rfqService;

        public ManagerPortalNavigationViewComponent(
            IWorkContext workContext,
            ICustomerService customerService,
            IManagerBuyerService managerBuyerService,
            IRfqService rfqService)
        {
            _workContext = workContext;
            _customerService = customerService;
            _managerBuyerService = managerBuyerService;
            _rfqService = rfqService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            
            if (customer == null || await _customerService.IsGuestAsync(customer))
            {
                return Content(string.Empty);
            }

            // Check if user is a manager
            var isManager = await _managerBuyerService.IsManagerAsync(customer.Id);
            if (!isManager)
            {
                return Content(string.Empty);
            }

            // Get pending count
            var allRfqs = await _rfqService.GetAllRfqsAsync();
            var pendingCount = allRfqs.Count(r => r.SubmittedToManagerId == customer.Id && r.Status == RfqStatus.PendingApproval);

            ViewBag.PendingCount = pendingCount;

            // Use the theme-specific view
            return View("~/Themes/eCatalogue/Views/Shared/Components/ManagerPortalLink/Default.cshtml");
        }
    }

    public class ManagerPortalNavigationModel
    {
        public int PendingCount { get; set; }
    }
}
