using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Plugin.Custom.GetOtp.Components;

namespace Nop.Plugin.Custom.GetOtp
{
public class GetOtpPlugin : BasePlugin, IWidgetPlugin
{
        public bool HideInWidgetList => false;

        public Type GetWidgetViewComponent(string widgetZone)
        {
            return typeof(GetOtpViewComponent);
        }

        public Task<IList<string>> GetWidgetZonesAsync()
        {
            return Task.FromResult<IList<string>>(new List<string> { "register_bottom" });
        }

        public override async Task InstallAsync()
        {
            // Logic during installation goes here...
            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            // Logic during uninstallation goes here...
            await base.UninstallAsync();
        }
    }
}
