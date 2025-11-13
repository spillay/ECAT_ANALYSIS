using Nop.Services.Plugins;
using Nop.Services.Configuration;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.RFB2009
{
	public class RFB2009Plugin : BasePlugin
	{
		private readonly ISettingService _settingService;

		public RFB2009Plugin(ISettingService settingService)
		{
			_settingService = settingService;
		}

		public override string GetConfigurationPageUrl()
		{
			return "/Admin/RFB2009/Configure";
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
