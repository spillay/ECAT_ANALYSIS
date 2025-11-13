using Nop.Core.Domain.Customers;
using Nop.Plugin.Sita.ContractManagement.Infrastructure;
using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Services.Security;
using Nop.Web.Framework.Infrastructure; // widget zones
using Nop.Web.Framework.Menu;
using Nop.Data;
using Nop.Core;

namespace Nop.Plugin.Sita.ContractManagement
{
	public class ContractManagementPlugin : BasePlugin, IAdminMenuPlugin, IWidgetPlugin
	{
		private readonly IPermissionService _permissionService;

		private readonly INopDataProvider _dataProvider;

		public ContractManagementPlugin(IPermissionService permissionService, INopDataProvider dataProvider)
		{
			_permissionService = permissionService;
			_dataProvider = dataProvider;
		}

		#region Plugin Installation

		public override async Task InstallAsync()
		{
			// run migrations automatically if needed
			await base.InstallAsync();
		}

		public override async Task UninstallAsync()
		{
			await base.UninstallAsync();
		}

		#endregion

		#region Admin Menu

		public async Task ManageSiteMapAsync(AdminMenuItem rootNode)
		{
			if (!await _permissionService.AuthorizeAsync(Permissions.ManageVendorContracts))
				return;

			var vendorsNode = rootNode.ChildNodes.FirstOrDefault(x => x.SystemName == "Vendors");
			var node = new AdminMenuItem
			{
				SystemName = "Sita.ContractManagement",
				Title = "Contract management",
				Visible = true,
				Url = "/Admin/ContractAdmin/List?vendorId=0",
				IconClass = "far fa-file-alt"
			};

			if (vendorsNode != null)
				vendorsNode.ChildNodes.Add(node);
			else
				rootNode.ChildNodes.Add(node);
		}

		#endregion

		#region Widget Plugin

		// Zones where the widget should be displayed
		public Task<IList<string>> GetWidgetZonesAsync()
		{
			var zones = new List<string>
			{
				AdminWidgetZones.VendorDetailsBlock,        // Admin vendor detail page
                PublicWidgetZones.AccountNavigationAfter    // Public vendor account page (optional)
            };

			return Task.FromResult<IList<string>>(zones);
		}

		// Determine the view component to use for each zone
		public Type GetWidgetViewComponent(string widgetZone)
		{
			return widgetZone.StartsWith("admin", StringComparison.OrdinalIgnoreCase)
				? typeof(Components.AdminVendorContractsViewComponent)
				: typeof(Components.VendorContractsViewComponent);
		}

		// Optional: override component name (can return null)
		public Task<string> GetWidgetViewComponentNameAsync(string widgetZone)
		{
			return Task.FromResult<string>(null);
		}

		// Hide from widget list if needed
		public bool HideInWidgetList => false;

		#endregion
	}
}
