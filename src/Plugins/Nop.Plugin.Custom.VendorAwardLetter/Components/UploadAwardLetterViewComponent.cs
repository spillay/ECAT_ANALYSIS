using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;
using Nop.Plugin.Custom.VendorAwardLetter.Models;

namespace Nop.Plugin.Custom.VendorAwardLetter.Components
{
    public class UploadAwardLetterViewComponent: NopViewComponent
    {
        public IViewComponentResult Invoke(string widgetZone, object additionalData)
        {
            var model = new VendorAwardLetterRecord();
            return View("~/Plugins/Nop.Plugin.Custom.VendorAwardLetter/Views/UploadAwardLetter.cshtml", model);
        }
    }
}

