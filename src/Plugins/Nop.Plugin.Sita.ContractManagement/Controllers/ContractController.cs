using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Sita.ContractManagement.Models;
using Nop.Plugin.Sita.ContractManagement.Services;
using Nop.Web.Controllers;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Services.Directory;

namespace Nop.Plugin.Sita.ContractManagement.Controllers
{
	[AutoValidateAntiforgeryToken]
	public class ContractController : BasePublicController
	{
		private readonly IWorkContext _workContext;
		private readonly IContractService _contractService;
		private readonly IStateProvinceService _provinceService;

		public ContractController(
			IWorkContext workContext,
			IContractService contractService,
			IStateProvinceService provinceService)
		{
			_workContext = workContext;
			_contractService = contractService;
			_provinceService = provinceService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var customer = await _workContext.GetCurrentCustomerAsync();
			if (customer == null || customer.VendorId != -1)
				return Challenge();

			var vendor = await _workContext.GetCurrentVendorAsync();
			if (vendor == null)
				return Forbid();

			var model = new ContractListModel { VendorId = vendor.Id };
			var contracts = await _contractService.GetByVendorIdAsync(vendor.Id);

			foreach (var c in contracts)
			{
				var provinces = await _contractService.GetProvincesForContractAsync(c.Id);
				model.Contracts.Add(new ContractListModel.ContractRow
				{
					Id = c.Id,
					ContractNumber = c.ContractNumber,
					IsActive = c.IsActive,
					ProvincesCsv = string.Join(", ", provinces.Select(p => p.Name)),
					CreatedOnUtc = c.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
				});
			}

			return View(model);
		}
	}
}
