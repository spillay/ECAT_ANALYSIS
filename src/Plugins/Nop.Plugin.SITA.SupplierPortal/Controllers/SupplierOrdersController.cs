// Create: Controllers/SupplierOrdersController.cs
using Microsoft.AspNetCore.Mvc;
using Nop.Services.Security;
using Nop.Services.Helpers;
using Nop.Services.Orders;
using Nop.Services.Localization;
using Nop.Core.Domain.Orders;
using Nop.Services.Customers;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Web.Areas.Admin.Controllers; // Add this for BaseAdminController

namespace Nop.Plugin.SITA.SupplierPortal.Controllers
{
    [Nop.Web.Framework.Mvc.Filters.AuthorizeAdmin]
    [Area("Admin")]
    public class SupplierOrdersController : BaseAdminController // Change base class
    {
        private readonly ISupplierOrderService _SupplierOrderService;
        private readonly ICustomerService _customerService;
        private readonly ILocalizationService _localizationService;
        private readonly IPermissionService _permissionService;
        private readonly IDateTimeHelper _dateTimeHelper;
        private readonly IOrderService _orderService; // Inject IOrderService

        public SupplierOrdersController(
            ISupplierOrderService SupplierOrderService,
            ICustomerService customerService,
            ILocalizationService localizationService,
            IPermissionService permissionService,
            IDateTimeHelper dateTimeHelper,
            IOrderService orderService) // Add to constructor
        {
            _SupplierOrderService = SupplierOrderService;
            _customerService = customerService;
            _localizationService = localizationService;
            _permissionService = permissionService;
            _dateTimeHelper = dateTimeHelper;
            _orderService = orderService;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            if (!await _permissionService.AuthorizeAsync(Nop.Services.Security.StandardPermission.Orders.ORDERS_VIEW))
                return AccessDeniedView();

            var orders = await _SupplierOrderService.GetAllOrdersForSupplierAsync(
                SupplierId: 0, // For now, not filtering by Supplier
                pageIndex: page - 1,
                pageSize: pageSize);

            var model = new SupplierOrderListModel();

            foreach (var order in orders)
            {
                var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);
                var customerName = customer != null ? await _customerService.GetCustomerFullNameAsync(customer) : "Unknown";
                var orderItems = await _orderService.GetOrderItemsAsync(order.Id); // Get order items

                model.Orders.Add(new SupplierOrderModel
                {
                    OrderId = order.Id,
                    OrderNumber = order.CustomOrderNumber,
                    CustomerName = customerName,
                    CustomerEmail = customer?.Email ?? "Unknown",
                    OrderStatus = order.OrderStatus.ToString(),
                    OrderTotal = order.OrderTotal.ToString("C"),
                    CreatedOn = order.CreatedOnUtc,
                    CreatedOnString = (await _dateTimeHelper.ConvertToUserTimeAsync(order.CreatedOnUtc)).ToString("dd/MM/yyyy HH:mm"),
                    TotalItems = orderItems?.Count ?? 0, // Use orderItems count
                    IsRfq = order.OrderStatus == OrderStatus.Pending, // Assuming RFQs are pending
                    ViewOrderUrl = Url.Action("ViewOrder", new { id = order.Id })
                });
            }

            model.TotalOrders = orders.TotalCount;

            return View("~/Plugins/SITA.SupplierPortal/Areas/Admin/Views/SupplierOrders/Index.cshtml", model);
        }

        public async Task<IActionResult> ViewOrder(int id)
        {
            if (!await _permissionService.AuthorizeAsync(Nop.Services.Security.StandardPermission.Orders.ORDERS_VIEW))
                return AccessDeniedView();

            var order = await _SupplierOrderService.GetOrderByIdAsync(id);
            if (order == null)
                return NotFound();

            // For now, redirect to standard order view
            // Later we'll create a custom Supplier order view
            return RedirectToAction("Edit", "Order", new { id = id, area = "Admin" });
        }
    }
}