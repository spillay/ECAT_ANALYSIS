using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Sita.ContractManagement.Infrastructure;
using Nop.Plugin.Sita.ContractManagement.Models;
using Nop.Plugin.Sita.ContractManagement.Services;
using Nop.Plugin.Sita.ContractManagement.Domain;
using Nop.Services.Security;
using Nop.Web.Areas.Admin.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Services.Messages;
using Nop.Services.Directory;

namespace Nop.Plugin.Sita.ContractManagement.Controllers
{
	[Area(AreaNames.ADMIN)]
	[AuthorizeAdmin]
	public class ContractAdminController : BaseAdminController
	{
		private readonly IContractService _contractService;
		private readonly IStateProvinceService _provinceService;
		private readonly IPermissionService _permissionService;
		private readonly INotificationService _notificationService;

		public ContractAdminController(
			IContractService contractService,
			IStateProvinceService provinceService,
			IPermissionService permissionService,
			INotificationService notificationService)
		{
			_contractService = contractService;
			_provinceService = provinceService;
			_permissionService = permissionService;
			_notificationService = notificationService;
		}

		private async Task PrepareProvincesAsync(ContractModel model)
		{
			model.AvailableProvinces = (await _provinceService.GetStateProvincesAsync(showHidden: false))
				.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
				{
					Text = p.Name,
					Value = p.Id.ToString()
				})
				.ToList();
		}

		[HttpGet]
		public async Task<IActionResult> List(int vendorId)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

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
		}

		[HttpGet]
		public async Task<IActionResult> Create(int vendorId)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			var model = new ContractModel { VendorId = vendorId, IsActive = true };
			await PrepareProvincesAsync(model);
			return View(model);
		}

		[HttpPost, ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(ContractModel model)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			if (!ModelState.IsValid)
			{
				await PrepareProvincesAsync(model);
				return View(model);
			}

			var entity = new SitaSupplierContract
			{
				VendorId = model.VendorId,
				ContractNumber = model.ContractNumber,
				IsActive = model.IsActive
			};

			await _contractService.InsertAsync(entity, model.SelectedProvinceIds);
			_notificationService.SuccessNotification("Contract created");

			return RedirectToAction(nameof(List), new { vendorId = model.VendorId });
		}

		[HttpGet]
		public async Task<IActionResult> Edit(int id)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			var entity = await _contractService.GetByIdAsync(id);
			if (entity == null)
				return RedirectToAction(nameof(List));

			var model = new ContractModel
			{
				Id = entity.Id,
				VendorId = entity.VendorId,
				ContractNumber = entity.ContractNumber,
				IsActive = entity.IsActive
			};

			var provinces = await _contractService.GetProvincesForContractAsync(entity.Id);
			model.SelectedProvinceIds = provinces.Select(p => p.Id).ToList();
			await PrepareProvincesAsync(model);

			return View(model);
		}

		[HttpPost, ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(ContractModel model)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			var entity = await _contractService.GetByIdAsync(model.Id);
			if (entity == null)
				return RedirectToAction(nameof(List));

			if (!ModelState.IsValid)
			{
				await PrepareProvincesAsync(model);
				return View(model);
			}

			entity.ContractNumber = model.ContractNumber;
			entity.IsActive = model.IsActive;
			await _contractService.UpdateAsync(entity, model.SelectedProvinceIds);

			_notificationService.SuccessNotification("Contract updated");
			return RedirectToAction(nameof(List), new { vendorId = entity.VendorId });
		}

		[HttpPost]
		public async Task<IActionResult> ToggleActive(int id)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			var entity = await _contractService.GetByIdAsync(id);
			if (entity == null) return NoContent();

			entity.IsActive = !entity.IsActive;
			await _contractService.UpdateAsync(entity);

			return Json(new { success = true, isActive = entity.IsActive });
		}

		[HttpPost]
		public async Task<IActionResult> Delete(int id)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return AccessDeniedView();

			var entity = await _contractService.GetByIdAsync(id);
			if (entity != null)
				await _contractService.DeleteAsync(entity);

			_notificationService.SuccessNotification("Contract deleted");
			return RedirectToAction(nameof(List), new { vendorId = entity?.VendorId ?? 0 });
		}
	}
}
