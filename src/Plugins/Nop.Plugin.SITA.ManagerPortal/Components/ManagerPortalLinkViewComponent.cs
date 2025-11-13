using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.ManagerPortal.Components
{
    public class ManagerPortalLinkViewComponent : NopViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}