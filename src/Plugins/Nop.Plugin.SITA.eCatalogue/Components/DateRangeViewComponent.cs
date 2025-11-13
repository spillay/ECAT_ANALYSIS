using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Web.Areas.Admin.Models.Shipping;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.ECatalogue.Components;
public  partial class DateRangeViewComponent : NopViewComponent
{
    public string SelectedOption { get; set; } = string.Empty;

    public async Task HandleSelectionChange(ChangeEventArgs e)
    {
        SelectedOption = e.Value?.ToString();
        await Task.Delay(500); // Simulate async work
        Console.WriteLine($"Selected: {SelectedOption}");
    }
    public async Task OnDropdownChange()
    {
        // Handle the change event
        Console.WriteLine("Dropdown value changed!");
    }
    public async Task<IViewComponentResult> InvokeAsync()
    {     
        var model = new DateRangeModel()
        {
            DateOfBirthDay = DateTime.Now.Day,
            DateOfBirthMonth = DateTime.Now.Month,
            DateOfBirthYear = DateTime.Now.Year
        };
        return View(model);
    }
}
