using Nop.Core;
using Nop.Services.Plugins;

namespace Nop.Plugin.SITA.CustomerManagement
{
	public class CustomerManagementPlugin : BasePlugin
	{
		public override string GetConfigurationPageUrl()
		{
			return string.Empty;
		}

		public override async Task InstallAsync()
		{
			await base.InstallAsync();
		}

		public override async Task UninstallAsync()
		{
			await base.UninstallAsync();
		}
	}
}
