using Nop.Core;
using Nop.Services.Plugins;
using Nop.Web.Framework.Menu;
using System.Linq;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ProductCascade
{
	public class ProductCascadePlugin : BasePlugin, IAdminMenuPlugin
	{
		private readonly IWebHelper _webHelper;

		public ProductCascadePlugin(IWebHelper webHelper)
		{
			_webHelper = webHelper;
		}

		#region Plugin Installation

		public override async Task InstallAsync()
		{
			await base.InstallAsync();
		}

		public override async Task UninstallAsync()
		{
			await base.UninstallAsync();
		}

		#endregion


		public override string GetConfigurationPageUrl()
		{
			return $"{_webHelper.GetStoreLocation()}Admin/Cascade/Index";
		}
		public Task ManageSiteMapAsync(AdminMenuItem rootMenuItem)
		{
			var menuItem = new AdminMenuItem
			{
				SystemName = "SITA.ProductCascade",
				Title = "Product Cascade",
				Visible = true,
				Url = $"{_webHelper.GetStoreLocation()}Admin/Cascade/Index"
			};

			var pluginMenu = rootMenuItem.ChildNodes.FirstOrDefault(x => x.SystemName == "Third party plugins");
			if (pluginMenu != null)
				pluginMenu.ChildNodes.Add(menuItem);
			else
				rootMenuItem.ChildNodes.Add(menuItem);

			return Task.CompletedTask;
		}
	}
}
