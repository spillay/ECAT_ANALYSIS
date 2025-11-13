using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Plugin.Sita.ContractManagement.Services;
using Nop.Plugin.Sita.ContractManagement.Models;

namespace Nop.Plugin.Sita.ContractManagement.Components;

public class AdminVendorContractsViewComponent : NopViewComponent
{
	private readonly IContractService _contractService;

	public AdminVendorContractsViewComponent(IContractService contractService) => _contractService = contractService;

	public async Task<IViewComponentResult> InvokeAsync(int vendorId)
	{
		var list = new ContractListModel { VendorId = vendorId };
		var contracts = await _contractService.GetByVendorIdAsync(vendorId);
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
		//return View("~/Plugins/Nop.Plugin.Sita.ContractManagement/Views/Shared/Components/AdminVendorContracts/Default.cshtml", list);
	}
}
