using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.SupplierPortal.Components
{
    [ViewComponent(Name = "SupplierRotation")]
    public class SupplierRotationViewComponent : NopViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync(string controlId)
        {
            var model = new SupplierRotationModel
            {
                ControlId = controlId
            };

            return View("~/Plugins/SITA.SupplierPortal/Views/Shared/Components/SupplierRotation/Default.cshtml", model);
        }
    }

    public class SupplierRotationModel
    {
        public string ControlId { get; set; }
    }
}