using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Web.Areas.Admin.Models.Shipping;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.ECatalogue.Components;
public  partial class SPSelectViewComponent : NopViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(Event data)
    {
        if (data == null)
            data = new Event() { Data = "Budget View Component Data init" };
        return View(data);
    }
}
