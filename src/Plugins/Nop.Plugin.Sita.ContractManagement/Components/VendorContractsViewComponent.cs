using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Plugin.Sita.ContractManagement.Services;
using Nop.Plugin.Sita.ContractManagement.Models;
using Nop.Core;

namespace Nop.Plugin.Sita.ContractManagement.Components;

public class VendorContractsViewComponent : NopViewComponent
{
	private readonly IContractService _contractService;
	private readonly IWorkContext _workContext;

	public VendorContractsViewComponent(IContractService contractService, IWorkContext workContext)
	{
		_contractService = contractService;
		_workContext = workContext;
	}

	public async Task<IViewComponentResult> InvokeAsync()
	{
		var vendor = await _workContext.GetCurrentVendorAsync();
		if (vendor == null)
			return Content("");

		var list = new ContractListModel { VendorId = vendor.Id };
		var contracts = await _contractService.GetByVendorIdAsync(vendor.Id);
		foreach (var c in contracts)
		{
			var provinces = await _contractService.GetProvincesForContractAsync(c.Id);
			list.Contracts.Add(new ContractListModel.ContractRow
			{
				Id = c.Id,
				ContractNumber = c.ContractNumber,
				IsActive = c.IsActive,
				ProvincesCsv = string.Join(", ", provinces.Select(p => p.Name)),
				CreatedOnUtc = c.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
			});
		}
		return View(list);
		//return View("~/Plugins/Nop.Plugin.Sita.ContractManagement/Views/Shared/Components/VendorContracts/Default.cshtml", list);
	}
}
