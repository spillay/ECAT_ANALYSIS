using Microsoft.AspNetCore.Mvc;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using Nop.Plugin.Custom.ApiIntegration.Models;
using Nop.Plugin.Custom.ApiIntegration;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.ApiIntegration.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class ConfigurationController : BasePluginController
    {
        private readonly ISettingService _settingService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;

        public ConfigurationController(
            ISettingService settingService,
            INotificationService notificationService,
            IPermissionService permissionService)
        {
            _settingService = settingService;
            _notificationService = notificationService;
            _permissionService = permissionService;
        }

        public async Task<IActionResult> Configure()
        {
            if (!await _permissionService.AuthorizeAsync("ManageApiIntegration"))
                return AccessDeniedView();

            // Load current settings
            var settings = await _settingService.LoadSettingAsync<ApiIntegrationSettings>();

            var model = new ConfigurationModel
            {
                UploadUrl = settings.UploadUrl
            };

            return View("~/Plugins/Custom.ApiIntegration/Views/Configure.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Configure(ConfigurationModel model)
        {
            if (!await _permissionService.AuthorizeAsync("ManageApiIntegration"))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return await Configure();

            // Save settings
            var settings = await _settingService.LoadSettingAsync<ApiIntegrationSettings>();
            settings.UploadUrl = model.UploadUrl;
            await _settingService.SaveSettingAsync(settings);

            _notificationService.SuccessNotification("Settings updated successfully.");

            return await Configure();
        }
    }
}
