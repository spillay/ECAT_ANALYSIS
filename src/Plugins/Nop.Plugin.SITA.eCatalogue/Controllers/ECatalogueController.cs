using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Services.Customers;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Orders;
using Nop.Services.Security;
using Nop.Web.Controllers;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.SITA.ECatalogue.Controllers
{
    public class ECatalogueController : BasePublicController
    {
        #region Fields

        private readonly ICustomerService _customerService;
        private readonly IWorkContext _workContext;

        #endregion

        #region Ctor

        public ECatalogueController(ICustomerService customerService,IWorkContext workContext)
        {
            _customerService = customerService;
            _workContext = workContext;

        }

        #endregion

        #region Methods

        public virtual async Task<IActionResult> Home()
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            var customerRoles = await _customerService.GetCustomerRolesAsync(customer);

            if (customerRoles.ToList().Find(r => r.Name == "Administrators") != null && customerRoles.ToList().Find(r => r.Name == "Administrators").Id > 0)
            {
                return View();
            }


            //check whether the current customer is a guest  
            if (customerRoles.ToList().Find(r => r.Name == "Guests") != null && customerRoles.ToList().Find(r => r.Name == "Guests").Id > 0)
            {
                //redirect to login page  
                //Url.RouteUrl("Login");
                Response.Redirect(Url.RouteUrl("Login"), true);

            }
            // Check whether the current customer is a registered user  
            else if (customerRoles.ToList().Find(r => r.Name == "Registered") != null && customerRoles.ToList().Find(r => r.Name == "Registered").Id > 0)
            {
                if (customerRoles.ToList().Find(r => r.Name == "Suppliers") != null && customerRoles.ToList().Find(r => r.Name == "Suppliers").Id > 0)
                {
                    //redirect to supplier page  
                    Response.Redirect(Url.Action("Index", "SupplierPortal"), true);  
                }
                else if (customerRoles.ToList().Find(r => r.Name == "TenderOffice") != null && customerRoles.ToList().Find(r => r.Name == "TenderOffice").Id > 0)
                {
                    // redirect to Evaluation Page
                    Response.Redirect(Url.Action("Index", "EvaluationPortal"), true);
                }
                else if (customerRoles.ToList().Find(r => r.Name == "Buyers") != null && customerRoles.ToList().Find(r => r.Name == "Buyers").Id > 0)
                {
                    //redirect to admin page  
                    //Response.Redirect(Url.RouteUrl("Admin"));
                    return View("~/Plugins/SITA.eCatalogue/Views/Home/Index.cshtml");
                }
            }
            return View();

        }



        #endregion
    }
}
