using Nop.Services.Plugins;
using Nop.Services.Cms;
using Nop.Plugin.Custom.ApiIntegration.Components;
using Nop.Services.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Nop.Plugin.Custom.ApiIntegration
{
    public class ApiIntegrationPlugin : BasePlugin, IWidgetPlugin
    {
        private readonly ISettingService _settingService;

        public ApiIntegrationPlugin(ISettingService settingService)
        {
            _settingService = settingService;
        }

        public bool HideInWidgetList => false;

        public Type GetWidgetViewComponent(string widgetZone)
        {
            return typeof(ApiIntegrationViewComponent);
        }

        public Task<IList<string>> GetWidgetZonesAsync()
        {
            return Task.FromResult<IList<string>>(new List<string> { "register_top" });
        }

        public override async Task InstallAsync()
        {

            // Set default upload URL
            var settings = new ApiIntegrationSettings
            {
                UploadUrl = "https://localhost:57025/en/vendor-award-letter/upload"
            };
            await _settingService.SaveSettingAsync(settings);

            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            // Remove settings on uninstall
            await _settingService.DeleteSettingAsync<ApiIntegrationSettings>();

            await base.UninstallAsync();
        }
    }
}
