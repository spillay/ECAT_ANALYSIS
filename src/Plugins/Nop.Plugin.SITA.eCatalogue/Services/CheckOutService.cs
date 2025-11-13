using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Services.Attributes;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Orders;
using Nop.Web.Factories;
using Nop.Web.Models.ShoppingCart;

namespace Nop.Plugin.SITA.ECatalogue.Services;
public class CheckOutService : ICheckOutService
{
    protected readonly IAttributeService<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeService;
    private readonly IWorkContext _workContext;
    private readonly ICustomerService _customerService;
    private readonly IStoreContext _storeContext;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IShoppingCartModelFactory _shoppingCartModelFactory;
    //rfq save
    private readonly IRfqService _rfqService;
    private readonly IStateProvinceService _stateProvinceService;
    private readonly IRepository<SitaRFQ> _rfqRepository;
    private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalsRepo;
    private readonly IPreferentialGoalsService _preferentialGoalsService;


    public CheckOutService(
            IAttributeService<CheckoutAttribute, 
            CheckoutAttributeValue> checkoutAttributeService,
            IWorkContext workContext,
            ICustomerService customerService,
            IStoreContext storeContext,
            IShoppingCartService shoppingCartService,
            IShoppingCartModelFactory shoppingCartModelFactory,
            IStateProvinceService stateProvinceService,
            IRfqService rfqService,
            IRepository<SitaRFQ> rfqRepository,
            IRepository<SitaRFQPreferentialGoals> preferentialGoalsRepo,
            IPreferentialGoalsService preferentialGoalsService
        ) { 
        _checkoutAttributeService = checkoutAttributeService;
        _workContext = workContext;
        _customerService = customerService;
        _storeContext = storeContext;
        _shoppingCartService = shoppingCartService;
        _shoppingCartModelFactory = shoppingCartModelFactory;
        _stateProvinceService = stateProvinceService;
        _rfqService = rfqService;
        _rfqRepository = rfqRepository;
        _preferentialGoalsRepo = preferentialGoalsRepo;
        _preferentialGoalsService = preferentialGoalsService;
    }
  
    public async Task<IList<CheckoutAttribute>> GetAllCheckoutAttributesAsync()
    {
        return await _checkoutAttributeService.GetAllAttributesAsync();
    }
    public async Task<IList<CheckoutAttributeValue>> GetCheckoutAttributeByIdAsync(int attributeId)
    {
        return await _checkoutAttributeService.GetAttributeValuesAsync(attributeId);
    }
    public async Task<RFQCartModel> PrepareRFQCartModelAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        if (customer == null || await _customerService.IsGuestAsync(customer))
        {
            // Need to Check if guest users can access RFQ cart
            return new RFQCartModel();
        }
        var store = await _storeContext.GetCurrentStoreAsync();
        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
        var model = new ShoppingCartModel();
        model = await _shoppingCartModelFactory.PrepareShoppingCartModelAsync(model, cart);
        var rfqModel = new RFQCartModel
        {
            ShoppingCartModel = model
        };
        // Load checkout attributes from savedRFQ if any and save in default values
        var savedRfq = _rfqRepository.Table.Where(r => r.CreatedBy == customer.Id && r.IsActive &&
                                                 (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) && r.OrderId == 0)
                                           .OrderByDescending(r => r.CreatedOnUtc)
                                           .FirstOrDefault();
        if (savedRfq != null)
        {
            rfqModel.DefaultValues.Add("ApprovedBudget", savedRfq.ApprovedBudget.ToString());
            rfqModel.DefaultValues.Add("RFQDescription", savedRfq.Description);
            rfqModel.DefaultValues.Add("ValidPeriod", savedRfq.ValidityPeriod.ToString());
            rfqModel.DefaultValues.Add("SupplierProvince", savedRfq.ProvinceId.ToString());
            rfqModel.DefaultValues.Add("BriefingSession", savedRfq.BriefingSessionRequired);
            rfqModel.DefaultValues.Add("PublicationDate", savedRfq.PublicationDateUtc?.ToString("yyyy-MM-dd HH:mm") ?? "");
            rfqModel.DefaultValues.Add("ClosingDate", savedRfq.ClosingDateUtc?.ToString("yyyy-MM-dd HH:mm") ?? "");
            rfqModel.DefaultValues.Add("SpecialCondition", savedRfq.SpecialCondition);
            rfqModel.DefaultValues.Add("RfqId", savedRfq.Id.ToString());
            rfqModel.DefaultValues.Add("RfqNumber", savedRfq.RfqNumber);
            rfqModel.DefaultValues.Add("StatusId", savedRfq.StatusId.ToString());
            rfqModel.DefaultValues.Add("Status", savedRfq.Status.ToString());
            rfqModel.DefaultValues.Add("CreatedOn", savedRfq.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm"));



            rfqModel.SitaRFQPreferentialGoals = await _preferentialGoalsService.GetAllPreferentialGoalsAsync(savedRfq.Id);

            // TODO: Add Rotation information Here
        }
        return rfqModel;
    }

}
