using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.BuyerManager.Services;
using Nop.Services.Customers;
using Nop.Services.Messages;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.BuyerManager.Controllers
{
	[AutoValidateAntiforgeryToken]
	public class BuyerManagerController : Controller
	{
		private readonly IBuyerManagerService _buyerManagerService;
		private readonly IWorkContext _workContext;
		private readonly ICustomerService _customerService;
		private readonly INotificationService _notificationService;

		public BuyerManagerController(IBuyerManagerService buyerManagerService,
			IWorkContext workContext,
			ICustomerService customerService,
			INotificationService notificationService)
		{
			_buyerManagerService = buyerManagerService;
			_workContext = workContext;
			_customerService = customerService;
			_notificationService = notificationService;
		}

		[HttpPost]
		public async Task<IActionResult> UpdateManager(int managerId)
		{
			var customer = await _workContext.GetCurrentCustomerAsync();
			await _buyerManagerService.UpdateManagerAsync(customer.Id, managerId);
			_notificationService.SuccessNotification("Manager updated successfully.");
			return RedirectToAction("Info", "Customer");
		}
	}
}
