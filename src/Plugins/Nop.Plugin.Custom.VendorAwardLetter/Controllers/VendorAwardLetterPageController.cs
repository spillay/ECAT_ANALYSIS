using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Custom.VendorAwardLetter.Controllers
{
    public class VendorAwardLetterPageController : BasePluginController
    {
        public IActionResult UploadPage()
        {
            return View("~/Plugins/Custom.VendorAwardLetter/Views/UploadAwardLetter.cshtml");
        }
    }
}
