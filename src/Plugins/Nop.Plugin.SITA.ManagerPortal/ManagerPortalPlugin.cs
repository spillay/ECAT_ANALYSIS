using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Services.Localization;
using Nop.Services.Plugins;

namespace Nop.Plugin.SITA.ManagerPortal
{
    /// <summary>
    /// Manager Portal plugin for RFQ approval workflow
    /// </summary>
    public class ManagerPortalPlugin : BasePlugin
    {
        private readonly ILocalizationService _localizationService;
        private readonly IWebHelper _webHelper;

        public ManagerPortalPlugin(
            ILocalizationService localizationService,
            IWebHelper webHelper)
        {
            _localizationService = localizationService;
            _webHelper = webHelper;
        }

        /// <summary>
        /// Install the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {
            // Install localization resources
            await _localizationService.AddOrUpdateLocaleResourceAsync(new Dictionary<string, string>
            {
                ["SITA.ManagerPortal.Dashboard.Title"] = "Manager Portal - RFQ Approval Dashboard",
                ["SITA.ManagerPortal.Navigation.ManagerPortal"] = "Manager Portal",
                ["SITA.ManagerPortal.Navigation.PendingCount"] = "Pending"
            });

            await base.InstallAsync();
        }

        /// <summary>
        /// Uninstall the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task UninstallAsync()
        {
            // Delete localization resources
            await _localizationService.DeleteLocaleResourcesAsync("SITA.ManagerPortal");

            await base.UninstallAsync();
        }
    }
}
