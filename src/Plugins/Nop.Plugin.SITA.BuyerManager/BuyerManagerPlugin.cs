using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Plugins;
using Nop.Plugin.SITA.BuyerManager.Components;

namespace Nop.Plugin.SITA.BuyerManager
{
	/// <summary>
	/// BuyerManager plugin — adds manager/department selection to the registration form.
	/// </summary>
	public class BuyerManagerPlugin : BasePlugin
	{
		private readonly ISettingService _settingService;

		public BuyerManagerPlugin(ISettingService settingService)
		{
			_settingService = settingService;
		}

		public bool HideInWidgetList => false;

		/// <summary>
		/// Return the ViewComponent that renders the widget content.
		/// </summary>
		public Type GetWidgetViewComponent(string widgetZone)
		{
			
			return typeof(BuyerManagerRegistrationViewComponent);
		}

		/// <summary>
		/// Define the widget zones where this plugin should appear.
		/// </summary>
		/*public Task<IList<string>> GetWidgetZonesAsync()
		{
			// For the registration form
			return Task.FromResult<IList<string>>(new List<string>
			{
				"register_top" // or PublicWidgetZones.CustomerRegistrationForm
            });
		}*/

		public override async Task InstallAsync()
		{
			// If you want to save default settings later, example:
			// var settings = new BuyerManagerSettings { ManagerFieldEnabled = true };
			// await _settingService.SaveSettingAsync(settings);

			await base.InstallAsync();
		}

		public override async Task UninstallAsync()
		{
			// Clean up settings
			// await _settingService.DeleteSettingAsync<BuyerManagerSettings>();

			await base.UninstallAsync();
		}
	}
}
