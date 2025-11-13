using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Custom.GetOtp.Models;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.Custom.GetOtp.Components
{
    public class GetOtpViewComponent : NopViewComponent
    {
        public IViewComponentResult Invoke(string widgetZone, object additionalData)
        {
            var model = new GetOtpModel();
            return View("~/Plugins/Custom.GetOtp/Views/_GetOtp.cshtml", model);
        }
    }
}