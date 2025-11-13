using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Web.Framework.Components;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Components
{
    public class SupplierPortalLinkViewComponent : NopViewComponent
    {
        private readonly ISupplierService _supplierService;

        public SupplierPortalLinkViewComponent(ISupplierService supplierService)
        {
            _supplierService = supplierService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var isSupplier = await _supplierService.IsCurrentUserSupplierAsync();
            if (!isSupplier)
                return Content("");
            return View();
        }
    }
}
