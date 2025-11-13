using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Plugin.SITA.ECatalogue.Services;
using Nop.Services.Customers;
using Nop.Services.Orders;
using Nop.Web.Factories;
using Nop.Web.Framework.Components;
using Nop.Web.Models.ShoppingCart;

namespace Nop.Plugin.SITA.ECatalogue.Components
{
    public partial class PreferentialGoalsViewComponent : NopViewComponent
    {
        private readonly IPreferentialGoalsService _preferentialGoalsService;
        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;
        private readonly IStoreContext _storeContext;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IShoppingCartModelFactory _shoppingCartModelFactory;
        private readonly ICheckOutService _checkOutService;
        public PreferentialGoalsViewComponent(ICustomerService customerService,
            IWorkContext workContext,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            IShoppingCartModelFactory shoppingCartModelFactory,
            IPreferentialGoalsService preferentialGoalsService,
            ICheckOutService checkOutService
            )
        {
            _customerService = customerService;
            _workContext = workContext;
            _storeContext = storeContext;
            _shoppingCartService = shoppingCartService;
            _shoppingCartModelFactory = shoppingCartModelFactory;
            _preferentialGoalsService = preferentialGoalsService;
            _checkOutService = checkOutService;
        }


        private async Task<RFQCartModel> PrepareRFQCartModelAsync()
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var cart = await _shoppingCartService.GetShoppingCartAsync(await _workContext.GetCurrentCustomerAsync(), ShoppingCartType.ShoppingCart, store.Id);
            var model = new ShoppingCartModel();
            model = await _shoppingCartModelFactory.PrepareShoppingCartModelAsync(model, cart);
            var rfqModel = await _checkOutService.PrepareRFQCartModelAsync(); // Fix: Await the Task to get RFQCartModel
            rfqModel.ShoppingCartModel = model;
            return rfqModel;
        }

        #region Methods

        public async Task<IViewComponentResult> InvokeAsync(PreferentialGoalsModel data)
        {
            var eventData = "";
            if (data != null)

            {
                eventData = data.Event.Data;
            }
            var model = await PrepareRFQCartModelAsync();
            data = new PreferentialGoalsModel
            {
                Event = new Event
                {
                    Admin = "[]",
                    AttributeDBName = "PreferentialGoals",
                    Type = "PreferentialGoals",
                    Data = eventData,
                    AttributeValues = model.ShoppingCartModel.CheckoutAttributes.Where(c => c.Name == "Preferential Goals").FirstOrDefault()?.Values ?? new List<ShoppingCartModel.CheckoutAttributeValueModel>(),
                    Attribute = model.ShoppingCartModel.CheckoutAttributes.Where(c => c.Name == "Preferential Goals").FirstOrDefault()
                },
                Goals = await _preferentialGoalsService.GetGoalDisplayNamesAsync(),
                DocumentNames = await _preferentialGoalsService.GetDocumentDisplayNamesAsync()
            };
            if (model.SitaRFQPreferentialGoals == null || !model.SitaRFQPreferentialGoals.Any())
            {
                return View(data); // Return empty view if there are no preferential goals
            }
            else
            {
                model.SitaRFQPreferentialGoals.ForEach(r =>
                {
                    var row = new PGRowModel
                    {
                        Goal = r.PreferentialGoal,
                        Points = r.Points,
                        Percentage = int.TryParse(r.Percentage, out int perc) ? perc : 0,
                        DocumentNames = r.RequiredDocuments?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).ToList() ?? new List<string>(),
                    };
                    data.Rows.Add(row);
                });
                return View(data);
            }

        }

        #endregion
    }
}
