using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.SITA.ECatalogue.Components;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Web.Factories;
using Nop.Web.Models.ShoppingCart;
using Nop.Web.Controllers;

namespace Nop.Plugin.SITA.ECatalogue.Controllers;
public class RFQUpdateController : BasePublicController
{

    private readonly ICustomerService _customerService;
    private readonly IWorkContext _workContext;
    private readonly IStoreContext _storeContext;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IShoppingCartModelFactory _shoppingCartModelFactory;
    public RFQUpdateController(ICustomerService customerService,
        IWorkContext workContext,
        IStoreContext storeContext,
        IShoppingCartService shoppingCartService,
        IShoppingCartModelFactory shoppingCartModelFactory)
    {
        _customerService = customerService;
        _workContext = workContext;
        _storeContext = storeContext;
        _shoppingCartService = shoppingCartService;
        _shoppingCartModelFactory = shoppingCartModelFactory;
    }

    private async Task<RFQCartModel> PrepareRFQCartModelAsync()
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var cart = await _shoppingCartService.GetShoppingCartAsync(await _workContext.GetCurrentCustomerAsync(), ShoppingCartType.ShoppingCart, store.Id);
        var model = new ShoppingCartModel();
        model = await _shoppingCartModelFactory.PrepareShoppingCartModelAsync(model, cart);
        var rfqModel = new RFQCartModel
        {
            ShoppingCartModel = model
        };
        return rfqModel;
    }
    [HttpGet]
    public IActionResult ReloadViewComponent(string name,string data)
    {
        switch (name)
        {
            case "DateRange":
                return ViewComponent(typeof(DateRangeViewComponent));
            case "Budget":
                return ViewComponent(typeof(BudgetViewComponent), new Event() { Data = data });
            case "Rotation":
                return ViewComponent(typeof(SupplierRotationViewComponent), new Event() { Data = data });
            case "SPSelect":
                return ViewComponent(typeof(SPSelectViewComponent), new Event() { Data = data });
            case "SPText":
                return ViewComponent(typeof(SPTextViewComponent), new Event() { Data = data });
            case "SPMultiLine":
                return ViewComponent(typeof(SPMultiLineViewComponent), new Event() { Data = data });
            case "PreferentialGoals":
                var preferentialModel = new PreferentialGoalsModel();
                preferentialModel.Event = new Event() { Data = data };
                return ViewComponent(typeof(PreferentialGoalsViewComponent), preferentialModel);
            default:
                return Content("No View Component Found");
        }
    }
}
