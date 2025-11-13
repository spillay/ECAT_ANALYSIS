using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Vml.Spreadsheet;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Stores;
using Nop.Core.Http.Extensions;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Helpers;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.ECatalogue.Components;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Plugin.SITA.ECatalogue.Services;
using Nop.Services.Attributes;
using Nop.Services.Catalog;
using Nop.Services.Common;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Media;
using Nop.Services.Orders;
using Nop.Services.Payments;
using Nop.Services.Security;
using Nop.Services.Stores;
using Nop.Web.Controllers;
using Nop.Web.Factories;
using Nop.Web.Framework.Controllers;
using Nop.Web.Models.ShoppingCart;
using Org.BouncyCastle.Ocsp;

namespace Nop.Plugin.SITA.ECatalogue.Controllers;
public class RFQCartController : BasePublicController
{
    #region Fields

    private readonly ICustomCheckoutValidationService _customCheckoutValidationService;
    private readonly IWorkContext _workContext;
    private readonly IStoreContext _storeContext;
    private readonly ILogger _logger;
    protected readonly IShoppingCartService _shoppingCartService;
    protected readonly IShoppingCartModelFactory _shoppingCartModelFactory;
    protected readonly IPermissionService _permissionService;
    protected readonly IGenericAttributeService _genericAttributeService;
    protected readonly IProductService _productService;
    protected readonly IAttributeService<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeService;
    protected readonly IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeParser;
    protected readonly IStaticCacheManager _staticCacheManager;
    protected readonly IStoreMappingService _storeMappingService;
    protected readonly IDownloadService _downloadService;
    private static readonly char[] _separator = [','];
    //rfq save
    private readonly IRfqService _rfqService;
    private readonly ICustomerService _customerService;
    private readonly IStateProvinceService _stateProvinceService;
    private readonly IRepository<SitaRFQ> _rfqRepository;
    private readonly IRepository<SitaRFQPreferentialGoals> _preferentialGoalsRepo;
    private readonly ICheckOutService _checkOutService;
    // Process Order
    private readonly IPaymentService _paymentService;
    private readonly IOrderProcessingService _orderProcessingService;
    private readonly ISITAOrderService _sitaOrderService;

    #endregion

    #region Ctor

    public RFQCartController(
        ICustomCheckoutValidationService customCheckoutValidationService,
        IWorkContext workContext,
        IStoreContext storeContext,
        IShoppingCartService shoppingCartService,
        IShoppingCartModelFactory shoppingCartModelFactory,
IPermissionService permissionService,
    IGenericAttributeService genericAttributeService,
        IProductService productService,
   IAttributeService<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeService,
        IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> checkoutAttributeParser,
 IStaticCacheManager staticCacheManager,
        IStoreMappingService storeMappingService,
        IDownloadService downloadService,
        ILogger logger,
        IRfqService rfqService,
        ICustomerService customerService,
        IStateProvinceService stateProvinceService,
   IRepository<SitaRFQ> rfqRepository,
 IRepository<SitaRFQPreferentialGoals> preferentialGoalsRepo,
 ICheckOutService checkOutService,
 IPaymentService paymentService,
 IOrderProcessingService orderProcessingService,
 ISITAOrderService sitaOrderService
        )
    {
        _customCheckoutValidationService = customCheckoutValidationService;
        _workContext = workContext;
        _storeContext = storeContext;
        _logger = logger;
        _shoppingCartService = shoppingCartService;
        _shoppingCartModelFactory = shoppingCartModelFactory;
        _permissionService = permissionService;
        _genericAttributeService = genericAttributeService;
        _productService = productService;
        _checkoutAttributeService = checkoutAttributeService;
        _checkoutAttributeParser = checkoutAttributeParser;
        _staticCacheManager = staticCacheManager;
        _storeMappingService = storeMappingService;
        _downloadService = downloadService;
        _rfqService = rfqService;
        _customerService = customerService;
        _stateProvinceService = stateProvinceService;
        _rfqRepository = rfqRepository;
        _preferentialGoalsRepo = preferentialGoalsRepo;
        _checkOutService = checkOutService;
        _paymentService = paymentService;
        _orderProcessingService = orderProcessingService;
        _sitaOrderService = sitaOrderService;
    }

    #endregion

    #region Methods



    public virtual async Task<IActionResult> Cart()
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.ENABLE_SHOPPING_CART))
            return RedirectToRoute("Homepage");

        var rfqModel = await _checkOutService.PrepareRFQCartModelAsync();

        // Check if ShoppingCartModel has no items than redirect to home page
        if (rfqModel?.ShoppingCartModel?.Items == null || !rfqModel.ShoppingCartModel.Items.Any())
        {
            return new RedirectToRouteResult("Homepage", null);
        }


        return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml", rfqModel);

    }

    [HttpPost, ActionName("Cart")]
    [FormValueRequired("continueshopping")]
    public virtual async Task<IActionResult> ContinueShopping()
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var returnUrl = await _genericAttributeService.GetAttributeAsync<string>(await _workContext.GetCurrentCustomerAsync(), NopCustomerDefaults.LastContinueShoppingPageAttribute, store.Id);

        if (!string.IsNullOrEmpty(returnUrl))
            return Redirect(returnUrl);

        return RedirectToRoute("Homepage");
    }

    [HttpPost, ActionName("Cart")]
    [FormValueRequired("updatecart")]
    public virtual async Task<IActionResult> UpdateCart(IFormCollection form)
    {
        if (!await _permissionService.AuthorizeAsync(StandardPermission.PublicStore.ENABLE_SHOPPING_CART))
            return RedirectToRoute("Homepage");

        var customer = await _workContext.GetCurrentCustomerAsync();
        var store = await _storeContext.GetCurrentStoreAsync();
        var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

        //get identifiers of items to remove
        var itemIdsToRemove = form["removefromcart"]
                  .SelectMany(value => value.Split(_separator, StringSplitOptions.RemoveEmptyEntries))
           .Select(idString => int.TryParse(idString, out var id) ? id : 0)
         .Distinct().ToList();

        var products = (await _productService.GetProductsByIdsAsync(cart.Select(item => item.ProductId).Distinct().ToArray()))
            .ToDictionary(item => item.Id, item => item);

        //get order items with changed quantity
        var itemsWithNewQuantity = cart.Select(item => new
        {
            //try to get a new quantity for the item, set 0 for items to remove
            NewQuantity = itemIdsToRemove.Contains(item.Id) ? 0 : int.TryParse(form[$"itemquantity{item.Id}"], out var quantity) ? quantity : item.Quantity,
            Item = item,
            Product = products.TryGetValue(item.ProductId, out var value) ? value : null
        }).Where(item => item.NewQuantity != item.Item.Quantity);

        //order cart items
        //first should be items with a reduced quantity and that require other products; or items with an increased quantity and are required for other products
        var orderedCart = await itemsWithNewQuantity
             .OrderByDescendingAwait(async cartItem =>
                       (cartItem.NewQuantity < cartItem.Item.Quantity &&
              (cartItem.Product?.RequireOtherProducts ?? false)) ||
                (cartItem.NewQuantity > cartItem.Item.Quantity && cartItem.Product != null && (await _shoppingCartService
        .GetProductsRequiringProductAsync(cart, cartItem.Product)).Any()))
               .ToListAsync();

        //try to update cart items with new quantities and get warnings
        var warnings = await orderedCart.SelectAwait(async cartItem => new
        {
            ItemId = cartItem.Item.Id,
            Warnings = await _shoppingCartService.UpdateShoppingCartItemAsync(customer,
                cartItem.Item.Id, cartItem.Item.AttributesXml, cartItem.Item.CustomerEnteredPrice,
    cartItem.Item.RentalStartDateUtc, cartItem.Item.RentalEndDateUtc, cartItem.NewQuantity, true)
        }).ToListAsync();

        //updated cart
        cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

        //parse and save checkout attributes
        await ParseAndSaveCheckoutAttributesAsync(cart, form);

        //prepare model
        var model = new ShoppingCartModel();
        model = await _shoppingCartModelFactory.PrepareShoppingCartModelAsync(model, cart);

        //update current warnings
        foreach (var warningItem in warnings.Where(warningItem => warningItem.Warnings.Any()))
        {
            //find shopping cart item model to display appropriate warnings
            var itemModel = model.Items.FirstOrDefault(item => item.Id == warningItem.ItemId);
            if (itemModel != null)
                itemModel.Warnings = warningItem.Warnings.Concat(itemModel.Warnings).Distinct().ToList();
        }
        var rfqModel = await _checkOutService.PrepareRFQCartModelAsync();

        // Check if ShoppingCartModel has no items than redirect to home page
        if (rfqModel?.ShoppingCartModel?.Items == null || !rfqModel.ShoppingCartModel.Items.Any())
        {
            return new RedirectToRouteResult("Homepage", null);
        }

        return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml", rfqModel);
    }

    private RFQCartModel loadFormValues(RFQCartModel model, IFormCollection form)
    {
        foreach (var item in form)
        {
            Console.WriteLine(item.Key + ":" + item.Value);
        }
        return model;
    }

    private DateTime FormatDateTime(String dtString)
    {
        DateTime dt = DateTime.MinValue;
        if (!string.IsNullOrEmpty(dtString))
        {
            if (DateTime.TryParseExact(dtString, new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss" }, System.Globalization.CultureInfo.InvariantCulture,
           System.Globalization.DateTimeStyles.None, out var pubDate))
            {
                dt = pubDate;
            }
        }
        return dt;
    }

    /// <summary>
    /// Save or Edit RFQ - handles both new saves (status 100) and edits (status 110)
    /// First save = Saved (100), subsequent saves = Edited (110)
    /// </summary>
    [HttpPost, ActionName("Cart")]
    [FormValueRequired("save-rfq")]
    public virtual async Task<IActionResult> SaveCheckoutData(IFormCollection form)
    {
        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null)
            {
                await _logger.ErrorAsync("RFQ Cart: Customer is NULL!");
                return Json(new
                {
                    success = false,
                    message = "Customer session not found. Please refresh the page and try again."
                });
            }

            await _logger.InformationAsync($"RFQ Cart: Customer ID = {customer.Id}, Email = {customer.Email}");

            // Log all form keys for debugging
            await _logger.InformationAsync($"RFQ Cart: Form Keys Count = {form.Keys.Count}");
            foreach (var key in form.Keys)
            {
                await _logger.InformationAsync($"RFQ Cart: Form[{key}] = {form[key]}");
            }

            var rfq = await SaveRFQAsync(customer, form);
            await ParseAndSavePreferentialGoalsAsync(rfq.Id, customer.Id, form);


            // Return view for regular form submissions
            var rfqModel = await _checkOutService.PrepareRFQCartModelAsync();
            rfqModel.SaveMessage = "RFQ saved successfully. You can logout and resume later.";
            // Check if this is needed
            rfqModel.RfqId = rfq.Id;
            rfqModel.RfqNumber = rfq.RfqNumber;

            return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml", rfqModel);
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync("========================================");
            await _logger.ErrorAsync($"RFQ Cart: EXCEPTION in SaveCheckoutData!");
            await _logger.ErrorAsync($"Error: {ex.Message}");
            await _logger.ErrorAsync($"Stack Trace: {ex.StackTrace}");
            await _logger.ErrorAsync("========================================");

            return Json(new { success = false, message = $"Error: {ex.Message}" });
        }
    }


    /// <summary>
    /// Delete saved/edited RFQ
    /// </summary>
    [HttpPost]
    public virtual async Task<IActionResult> DeleteRfq(int rfqId)
    {
        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var rfq = await _rfqService.GetRfqByIdAsync(rfqId);

            if (rfq == null)
            {
                return Json(new { success = false, message = "RFQ not found" });
            }

            if (rfq.CreatedBy != customer.Id)
            {
                return Json(new { success = false, message = "Unauthorized access" });
            }

            // Only allow deleting saved/edited RFQs (status 100 or 110)
            if (rfq.StatusId != (int)RfqStatus.Saved && rfq.StatusId != (int)RfqStatus.Edited)
            {
                return Json(new
                {
                    success = false,
                    message = $"Cannot delete RFQ with status {rfq.Status}. Only saved/edited RFQs can be deleted."
                });
            }

            await _rfqService.DeleteRfqAsync(rfq);

            await _logger.InformationAsync($"RFQ Cart: Deleted RFQ {rfqId} for customer {customer.Id}");
            var store = await _storeContext.GetCurrentStoreAsync();
            // Clear shopping cart items
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
            foreach (var item in cart)
            {
                await _shoppingCartService.DeleteShoppingCartItemAsync(item.Id, resetCheckoutData: true);
            }

            return Json(new { success = true, message = "RFQ deleted successfully" });
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"RFQ Cart: Error deleting RFQ {rfqId}: {ex.Message}", ex);
            return Json(new { success = false, message = "Error deleting RFQ" });
        }
    }

    /// <summary>
    /// Delete saved/edited RFQ and clear shopping cart
    /// </summary>
    [HttpPost, ActionName("Cart")]
    [FormValueRequired("delete-rfq")]
    public virtual async Task<IActionResult> DeleteRfqCart()
    {
        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null)
            {
                return Json(new { success = false, message = "Customer session not found" });
            }

            var store = await _storeContext.GetCurrentStoreAsync();

            // Find active saved/edited RFQ without order
            var rfq = _rfqRepository.Table.Where(r => r.CreatedBy == customer.Id && r.IsActive &&
                    (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) && r.OrderId == 0)
                    .OrderByDescending(r => r.CreatedOnUtc)
                    .FirstOrDefault();

            // Delete RFQ if exists
            if (rfq != null)
            {
                // Delete associated preferential goals
                var preferentialGoals = _preferentialGoalsRepo.Table
                 .Where(pg => pg.RfqId == rfq.Id).ToList();

                foreach (var goal in preferentialGoals)
                {
                    await _preferentialGoalsRepo.DeleteAsync(goal);
                }

                // Delete RFQ
                await _rfqService.DeleteRfqAsync(rfq);
                await _logger.InformationAsync($"RFQ Cart: Deleted RFQ {rfq.Id} for customer {customer.Id}");
            }

            // Clear shopping cart items
            var cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);
            foreach (var item in cart)
            {
                await _shoppingCartService.DeleteShoppingCartItemAsync(item.Id, resetCheckoutData: true);
            }

            await _logger.InformationAsync($"RFQ Cart: Cleared {cart.Count} cart items for customer {customer.Id}");

            cart = await _shoppingCartService.GetShoppingCartAsync(customer, ShoppingCartType.ShoppingCart, store.Id);

            //var newModel = await _checkOutService.PrepareRFQCartModelAsync();
           // return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml",newModel);
            return RedirectToRoute("Homepage");
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"RFQ Cart: Error in DeleteRfqCart: {ex.Message}", ex);
            return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml");
        }
    }

    /// <summary>
    /// Validates all checkout data including preferential goals and custom attributes
    /// </summary>
    /// <param name="form">The form collection containing checkout data</param>
    /// <returns>JSON result indicating validation success or failure with error messages</returns>


   

    [HttpPost, ActionName("Cart")]
    [FormValueRequired("validate")]
    public virtual async Task<IActionResult> ValidateAllCheckoutDataAsync(IFormCollection form)
    {
        try
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var store = await _storeContext.GetCurrentStoreAsync();

            if (customer == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Customer session not found. Please refresh the page and try again."
                });
            }

            // First Save EveryThing to the Database To make sure all data is updated
            var rfq = await SaveRFQAsync(customer, form);
            await ParseAndSavePreferentialGoalsAsync(rfq.Id, customer.Id, form);


            var rfqCartModel = await _checkOutService.PrepareRFQCartModelAsync();



            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(rfqCartModel);
            var valid = Validator.TryValidateObject(rfqCartModel, context, validationResults, true);
            if (!valid)
            {
                rfqCartModel.ValidationResults = validationResults;
                return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml", rfqCartModel);
            }


            //var validationResult = await _customCheckoutValidationService.ValidateAllCheckoutDataAsync(customer.Id, store.Id, form);

            //if (!validationResult.IsValid)
            //{
            //    var rfqModel = await _checkOutService.PrepareRFQCartModelAsync();
            //    rfqModel = loadFormValues(rfqModel, form);
            //    // Add the Validation Errors to the RFQ Cart Model
            //    rfqModel.ValidationResult = validationResult;
            //    return View("~/Plugins/SITA.eCatalogue/Views/ShoppingCart/Cart.cshtml", rfqModel);

            //}
            //return RedirectToRoute("CheckoutOnePage");
            await PlaceOrder(rfq);
            return new RedirectToRouteResult("Homepage", null);
            //return View(store.Url);
            //return Json(new
            //{
            //    success = true,
            //    message = "All validations passed successfully"
            //});
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Error in ValidateAllCheckoutData: {ex.Message}", ex);
            return Json(new
            {
                success = false,
                message = "An error occurred during validation. Please try again."
            });
        }
    }

    /// <summary>
    /// Validates checkout attributes only (real-time validation)
    /// </summary>
    /// <param name="form">The form collection containing checkout attribute values</param>
    /// <returns>JSON result indicating validation success or failure with error messages</returns>
    [HttpPost]
    public virtual async Task<IActionResult> ValidateCheckoutAttributes(IFormCollection form)
    {
        try
        {
            var validationResult = await _customCheckoutValidationService.ValidateCheckoutAttributesAsync(form);

            return Json(new
            {
                success = validationResult.IsValid,
                errors = validationResult.Errors,
                message = validationResult.IsValid ? "Validation passed" : "Validation failed"
            });
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Error in ValidateCheckoutAttributes: {ex.Message}", ex);
            return Json(new
            {
                success = false,
                message = "Validation error occurred"
            });
        }
    }

    /// <summary>
    /// Validates a specific date attribute
    /// </summary>
    /// <param name="attributeId">The checkout attribute identifier</param>
    /// <param name="form">The form collection containing date values</param>
    /// <returns>JSON result indicating date validation status</returns>
    [HttpPost]
    public virtual async Task<IActionResult> ValidateDateAttribute(int attributeId, IFormCollection form)
    {
        try
        {
            var validationResult = await _customCheckoutValidationService.ValidateDateAttributeAsync(attributeId, form);

            return Json(new
            {
                success = validationResult.IsValid,
                errors = validationResult.Errors,
                attributeId = attributeId
            });
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Error in ValidateDateAttribute for attribute {attributeId}: {ex.Message}", ex);
            return Json(new
            {
                success = false,
                message = "Error validating date field",
                attributeId = attributeId
            });
        }
    }

    /// <summary>
    /// Validates a specific decimal attribute
    /// </summary>
    /// <param name="attributeId">The checkout attribute identifier</param>
    /// <param name="form">The form collection containing decimal values</param>
    /// <returns>JSON result indicating decimal validation status</returns>
    [HttpPost]
    public virtual async Task<IActionResult> ValidateDecimalAttribute(int attributeId, IFormCollection form)
    {
        try
        {
            var validationResult = await _customCheckoutValidationService.ValidateDecimalAttributeAsync(attributeId, form);

            return Json(new
            {
                success = validationResult.IsValid,
                errors = validationResult.Errors,
                attributeId = attributeId
            });
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Error in ValidateDecimalAttribute for attribute {attributeId}: {ex.Message}", ex);
            return Json(new
            {
                success = false,
                message = "Error validating decimal field",
                attributeId = attributeId
            });
        }
    }

    /// <summary>
    /// Validates time input for a specific checkout attribute
    /// </summary>
    /// <param name="attributeId">The checkout attribute ID</param>
    /// <param name="form">The form data containing the time value</param>
    /// <returns>JSON result indicating validation success or failure with error messages</returns>
    [HttpPost]
    public virtual async Task<IActionResult> ValidateTimeAttribute(int attributeId, IFormCollection form)
    {
        try
        {
            var validationResult = await _customCheckoutValidationService.ValidateTimeAttributeAsync(attributeId, form);

            return Json(new
            {
                success = validationResult.IsValid,
                errors = validationResult.Errors,
                attributeId = attributeId
            });
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"Error in ValidateTimeAttribute for attribute {attributeId}: {ex.Message}", ex);
            return Json(new
            {
                success = false,
                message = "Error validating time field",
                attributeId = attributeId
            });
        }
    }

    protected virtual async Task ParseAndSaveCheckoutAttributesAsync(IList<ShoppingCartItem> cart, IFormCollection form)
    {
        ArgumentNullException.ThrowIfNull(cart);
        ArgumentNullException.ThrowIfNull(form);

        var attributesXml = string.Empty;
        var excludeShippableAttributes = !await _shoppingCartService.ShoppingCartRequiresShippingAsync(cart);
        var store = await _storeContext.GetCurrentStoreAsync();
        var checkoutAttributes = await _checkoutAttributeService.GetAllAttributesAsync(_staticCacheManager, _storeMappingService, store.Id, excludeShippableAttributes);
        foreach (var attribute in checkoutAttributes)
        {
            var controlId = $"checkout_attribute_{attribute.Id}";
            switch (attribute.AttributeControlType)
            {
                case AttributeControlType.DropdownList:
                case AttributeControlType.RadioList:
                case AttributeControlType.ColorSquares:
                case AttributeControlType.ImageSquares:
                    {
                        var ctrlAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                        {
                            var selectedAttributeId = int.Parse(ctrlAttributes);
                            if (selectedAttributeId > 0)
                                attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                                             attribute, selectedAttributeId.ToString());
                        }
                    }

                    break;
                case AttributeControlType.Checkboxes:
                    {
                        var cblAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(cblAttributes))
                        {
                            foreach (var item in cblAttributes.ToString().Split(_separator, StringSplitOptions.RemoveEmptyEntries))
                            {
                                var selectedAttributeId = int.Parse(item);
                                if (selectedAttributeId > 0)
                                    attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                                 attribute, selectedAttributeId.ToString());
                            }
                        }
                    }

                    break;
                case AttributeControlType.ReadonlyCheckboxes:
                    {
                        //load read-only  values
                        var attributeValues = await _checkoutAttributeService.GetAttributeValuesAsync(attribute.Id);
                        foreach (var selectedAttributeId in attributeValues
                                    .Where(v => v.IsPreSelected)
                               .Select(v => v.Id)
                             .ToList())
                        {
                            attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                                     attribute, selectedAttributeId.ToString());
                        }
                    }

                    break;
                case AttributeControlType.TextBox:
                case AttributeControlType.MultilineTextbox:
                    {
                        var ctrlAttributes = form[controlId];
                        if (!StringValues.IsNullOrEmpty(ctrlAttributes))
                        {
                            var enteredText = ctrlAttributes.ToString().Trim();
                            attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                              attribute, enteredText);
                        }
                    }

                    break;
                case AttributeControlType.Datepicker:
                    {
                        var date = form[controlId + "_day"];
                        var month = form[controlId + "_month"];
                        var year = form[controlId + "_year"];
                        DateTime? selectedDate = null;
                        try
                        {
                            selectedDate = new DateTime(int.Parse(year), int.Parse(month), int.Parse(date));
                        }
                        catch
                        {
                            // ignored
                        }

                        if (selectedDate.HasValue)
                            attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                          attribute, selectedDate.Value.ToString("D"));
                    }

                    break;
                case AttributeControlType.FileUpload:
                    {
                        _ = Guid.TryParse(form[controlId], out var downloadGuid);
                        var download = await _downloadService.GetDownloadByGuidAsync(downloadGuid);
                        if (download != null)
                        {
                            attributesXml = _checkoutAttributeParser.AddAttribute(attributesXml,
                               attribute, download.DownloadGuid.ToString());
                        }
                    }

                    break;
                default:
                    break;
            }
        }

        //validate conditional attributes (if specified)
        foreach (var attribute in checkoutAttributes)
        {
            var conditionMet = await _checkoutAttributeParser.IsConditionMetAsync(attribute.ConditionAttributeXml, attributesXml);
            if (conditionMet.HasValue && !conditionMet.Value)
                attributesXml = _checkoutAttributeParser.RemoveAttribute(attributesXml, attribute.Id);
        }

        //save checkout attributes
        await _genericAttributeService.SaveAttributeAsync(await _workContext.GetCurrentCustomerAsync(), NopCustomerDefaults.CheckoutAttributes, attributesXml, store.Id);
    }

    #endregion

    #region Utilities


    /// Elias Parse and save preferential goals from form data
    /// Suresh PlaceOrder
    private async Task PlaceOrder(SitaRFQ rfq) {
        var customer = await _workContext.GetCurrentCustomerAsync();
        if (customer == null)
        {
            await _logger.ErrorAsync("RFQ Cart: Customer is NULL!");
        }
        var store = await _storeContext.GetCurrentStoreAsync();

        var processPaymentRequest = new ProcessPaymentRequest();
        await _paymentService.GenerateOrderGuidAsync(processPaymentRequest);
        processPaymentRequest.StoreId = store.Id;
        processPaymentRequest.CustomerId = customer.Id;
        processPaymentRequest.PaymentMethodSystemName = await _genericAttributeService.GetAttributeAsync<string>(customer,
            NopCustomerDefaults.SelectedPaymentMethodAttribute, store.Id);


        var placeOrderResult = await _sitaOrderService.PlaceOrderAsync(processPaymentRequest);
        if (placeOrderResult.Success)
        { 
            Console.WriteLine("Order placed successfully.");
            var id = placeOrderResult.PlacedOrder.Id;
            Console.WriteLine("Order ID: " + id);
            rfq.OrderId = id;
            rfq.StatusId = (int)RfqStatus.PendingApproval;
            await _rfqService.UpdateRfqAsync(rfq);
        }
    }
    private async Task ParseAndSavePreferentialGoalsAsync(int rfqId, int customerId, IFormCollection form)
    {
        try
        {
            // Get all existing preferential goals for this RFQ
            var existingGoals = _preferentialGoalsRepo.Table.Where(pg => pg.RfqId == rfqId && !pg.IsDraft).ToList();

            // Delete existing goals - we'll recreate them from form data
            foreach (var goal in existingGoals)
            {
                await _preferentialGoalsRepo.DeleteAsync(goal);
            }

            // Parse form data using ASP.NET MVC model binding convention
            // Format: PreferentialGoals[{index}].Goal, PreferentialGoals[{index}].Percentage, etc.
            var goalIndices = form.Keys.Where(k => k.StartsWith("PreferentialGoals[") && k.EndsWith("].Goal"))
                .Select(k =>
                {
                    // Extract index from "PreferentialGoals[0].Goal" -> "0"
                    var match = System.Text.RegularExpressions.Regex.Match(k, @"PreferentialGoals\[(\d+)\]\.Goal");
                    return match.Success ? match.Groups[1].Value : null;
                })
                .Where(index => index != null)
                .Distinct()
                .ToList();

            await _logger.InformationAsync($"RFQ Cart: Found {goalIndices.Count} preferential goal entries in form");

            foreach (var index in goalIndices)
            {
                var goalName = form[$"PreferentialGoals[{index}].Goal"].FirstOrDefault();
                var percentageString = form[$"PreferentialGoals[{index}].Percentage"].FirstOrDefault();
                var pointsString = form[$"PreferentialGoals[{index}].Point"].FirstOrDefault();
                var requiredDocuments = form[$"PreferentialGoals[{index}].RequiredDocuments"].FirstOrDefault();

                // Skip if goal name is empty
                if (string.IsNullOrWhiteSpace(goalName))
                {
                    await _logger.InformationAsync($"RFQ Cart: Skipping goal at index {index} - empty goal name");
                    continue;
                }

                // Parse percentage and points
                var percentage = string.IsNullOrEmpty(percentageString) ? "0" : percentageString;
                var points = 0;
                if (!string.IsNullOrEmpty(pointsString) && int.TryParse(pointsString, out var parsedPoints))
                {
                    points = parsedPoints;
                }

                // Create new preferential goal record
                var preferentialGoal = new SitaRFQPreferentialGoals
                {
                    RfqId = rfqId,
                    PreferentialGoal = goalName,
                    Percentage = percentage,
                    Points = points,
                    RequiredDocuments = requiredDocuments,
                    CreatedByCustomerId = customerId,
                    CreatedOnUtc = DateTime.UtcNow,
                    IsDraft = false,
                    DraftKey = null,
                    OrderId = 0 // Will be set when RFQ is submitted to workflow
                };

                await _preferentialGoalsRepo.InsertAsync(preferentialGoal);
                await _logger.InformationAsync($"RFQ Cart: Saved preferential goal - {goalName}, {percentage}%, {points} points, Docs: {requiredDocuments}");
            }

            await _logger.InformationAsync($"RFQ Cart: Successfully saved {goalIndices.Count} preferential goals for RFQ {rfqId}");
        }
        catch (Exception ex)
        {
            await _logger.ErrorAsync($"RFQ Cart: Error parsing/saving preferential goals: {ex.Message}", ex);
            await _logger.ErrorAsync($"RFQ Cart: Stack trace: {ex.StackTrace}");
        }
    }
    /// <summary>
    /// Links draft preferential goals to RFQ
    /// </summary>
    private async Task LinkPreferentialGoalsToRfq(int rfqId, int customerId)
    {
        var draftGoals = _preferentialGoalsRepo.Table
                 .Where(pg => pg.CreatedByCustomerId == customerId && pg.IsDraft)
                 .ToList();

        if (draftGoals.Any())
        {
            foreach (var goal in draftGoals)
            {
                goal.RfqId = rfqId;
                goal.IsDraft = false;
                await _preferentialGoalsRepo.UpdateAsync(goal);
            }

            await _logger.InformationAsync($"RFQ Cart: Linked {draftGoals.Count} preferential goals to RFQ {rfqId}");
        }
    }

    private async Task<SitaRFQ> LoadCheckOutFormValues(SitaRFQ model, IFormCollection form)
    {
        var budget = form["ApprovedBudget"].ToString();
        if (budget.Contains("R"))
        {
            budget = budget.Replace("R", "");
        }
        model.ApprovedBudget = decimal.TryParse(budget, out var newBudget) ? newBudget : 0m;
        model.ValidityPeriod = int.TryParse(form["ValidPeriod"], out var vp) ? vp : 30;
        model.Description = form["RFQDescription"].Count == 0 ? "" : form["RFQDescription"].ToString();
        model.ProvinceId = int.TryParse(form["SupplierProvince"], out var pId) ? pId : 0;
        model.BriefingSessionRequired = form["BriefingSession"].Count == 0 ? "" : form["BriefingSession"];
        model.PublicationDateUtc = DateTime.TryParse(form["PublicationDate"], out var pubDate) ? pubDate : (DateTime?)null;
        model.ClosingDateUtc = DateTime.TryParse(form["ClosingDate"], out var closeDate) ? closeDate : (DateTime?)null;
        model.SpecialCondition = form["SpecialCondition"].Count == 0 ? "" : form["SpecialCondition"];
        model.CreatedBy = (await _workContext.GetCurrentCustomerAsync()).Id;
        model.StatusId = (int)RfqStatus.Saved;
        model.IsActive = true;
        return model;
    }
    private async Task<SitaRFQ> SaveRFQAsync(Customer customer,IFormCollection form) {
        // Check if customer already has an active SAVED/EDITED RFQ (not Draft)
        var existingRfq = _rfqRepository.Table.Where(r => r.CreatedBy == customer.Id && r.IsActive &&
                        (r.StatusId == (int)RfqStatus.Saved || r.StatusId == (int)RfqStatus.Edited) && r.OrderId == 0)
                        .OrderByDescending(r => r.CreatedOnUtc)
                        .FirstOrDefault();
        SitaRFQ updatedModel;
        if (existingRfq != null)
        {
            updatedModel = await LoadCheckOutFormValues(existingRfq, form);
            await _rfqService.UpdateRfqAsync(updatedModel);
        }
        else
        { 
            updatedModel = await LoadCheckOutFormValues(new SitaRFQ(), form);
            await _rfqService.InsertRfqAsync(updatedModel);
            updatedModel.RfqNumber = $"RFQ-SAVED-{updatedModel.Id}";
            await _rfqService.UpdateRfqAsync(updatedModel);
            // Parse and save preferential goals
        }
        return updatedModel;
    }
    #endregion
}
