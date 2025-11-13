using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Custom.ApiIntegration.Models;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Custom.ApiIntegration.Components
{
    public class ApiIntegrationViewComponent : NopViewComponent
    {
        public IViewComponentResult Invoke(string widgetZone, object additionalData)
        {
            var model = new ApiIntegrationModel();
            return View("~/Plugins/Custom.ApiIntegration/Views/_AuthInfo.cshtml", model);
        }
    }
}