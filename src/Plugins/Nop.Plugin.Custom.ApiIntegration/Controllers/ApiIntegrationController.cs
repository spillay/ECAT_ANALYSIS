using LinqToDB;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Nop.Plugin.Custom.ApiIntegration.Models;
using Nop.Plugin.Custom.ApiIntegration.Services;
using Nop.Services.Customers;
using Nop.Services.Vendors;
using Nop.Web.Framework.Controllers;
using System.Threading.Tasks;

namespace Nop.Plugin.Custom.ApiIntegration.Controllers
{
    public class ApiIntegrationController : BasePluginController
    {
        private readonly ApiAuthService _apiAuthService;
        private readonly IVendorService _vendorService;
        private readonly ICustomerService _customerService;
        private readonly IConfiguration _configuration;

        public ApiIntegrationController(ApiAuthService apiAuthService, 
            IVendorService vendorService, 
            ICustomerService customerService,
            IConfiguration configuration)
        {
            _apiAuthService = apiAuthService;
            _vendorService = vendorService;
            _customerService = customerService;
            _configuration = configuration;
        }

        public async Task<IActionResult> DisplayAuthInfo([FromBody] ApiIntegrationModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.MaaaNumber))
            {
                
                return Json(new { Error = "MAAA number cannot be empty." });
            }

            //Added by Elton 2025-03-26 to prevent Suppliers from registering twice

            if(model != null || !string.IsNullOrEmpty(model?.MaaaNumber))
            {
                int vendorID = await _vendorService.GetVendorIdByMaaaNumber(model.MaaaNumber);

                if (vendorID != -1)
                { 
                    var confirmCustomerExistance = await _customerService.GetCustomerByVendorId(vendorID);
                    if (confirmCustomerExistance)
                    {
                        return Json(new { Error = "This Supplier already exists.\n\n" +
                            "Please consult the Administrator for further assistance.\n\n" +
                            "Contact Us: contact.centre@sita.co.za | 0800 SITA Cares / 0800 748 222"
                        });
                    }
                }
            }
            string? csdUsername = _configuration["ApiIntegrationSettings:CsdUsername"];
            string? csdPassword = _configuration["ApiIntegrationSettings:CsdPassword"];
            var authResponse = await _apiAuthService.AuthenticateUserAsync(csdUsername, csdPassword, model.MaaaNumber);

            if (authResponse != null)
            {
                /*HttpContext.Session.SetString("Token", authResponse.Token);
                HttpContext.Session.SetString("IsActive", authResponse.IsAccountActive);
                HttpContext.Session.SetString("MaaaNumber", authResponse.MaaaNumber);
                HttpContext.Session.SetString("Otp", authResponse.Otp);
                HttpContext.Session.SetString("Name", authResponse.Name);
                HttpContext.Session.SetString("Surname", authResponse.Surname);
                HttpContext.Session.SetString("CellphoneNumber", authResponse.CellphoneNumber);
                HttpContext.Session.SetString("EmailAddress", authResponse.EmailAddress);
                HttpContext.Session.SetString("AddressLine1", authResponse.AddressLine1);
                HttpContext.Session.SetString("PostalCode", authResponse.PostalCode);
                HttpContext.Session.SetString("CityName", authResponse.CityName);
                HttpContext.Session.SetString("SAIDNumber", authResponse.SAIDNumber);
                HttpContext.Session.SetString("LegalName", authResponse.LegalName);
                HttpContext.Session.SetInt32("SitaAccreditation", authResponse.SitaAccreditation ? 1 : 0);*/

                //return Json(new { IsSuccess = true, Message = "Login successful" });

                /*var sessionData = new
                {
                    Token = HttpContext.Session.GetString("Token"),
                    IsActive = HttpContext.Session.GetInt32("IsActive") == 1,
                    MaaaNumber = HttpContext.Session.GetString("MaaaNumber"),
                    Otp = HttpContext.Session.GetString("Otp"),
                    Name = HttpContext.Session.GetString("Name"),
                    Surname = HttpContext.Session.GetString("Surname"),
                    CellphoneNumber = HttpContext.Session.GetString("CellphoneNumber"),
                    EmailAddress = HttpContext.Session.GetString("EmailAddress"),
                    AddressLine1 = HttpContext.Session.GetString("AddressLine1"),
                    PostalCode = HttpContext.Session.GetString("PostalCode"),
                    CityName = HttpContext.Session.GetString("CityName"),
                    SAIDNumber = HttpContext.Session.GetString("SAIDNumber"),
                    LegalName = HttpContext.Session.GetString("LegalName"),
                    SitaAccreditation = HttpContext.Session.GetInt32("SitaAccreditation") == 1
                };

                return Json(sessionData);*/

                var getEmailOfCustomer = await _customerService.GetCustomerByEmailAsync(authResponse.EmailAddress);

                if (getEmailOfCustomer != null)
                {
                    return Json(new { Error = "This MAAA Number has already been used.\nPlease contact your system administrator." });
                }

                return Json(new
                {
                   // Token = authResponse.Token,
                   // IsActive = authResponse.IsAccountActive,
                    MaaaNumber = authResponse.MaaaNumber,
                    Otp = authResponse.Otp,
                    Name = authResponse.Name,
                    Surname = authResponse.Surname,
                    CellphoneNumber = authResponse.CellphoneNumber,
                    EmailAddress = authResponse.EmailAddress,
                    AddressLine1 = authResponse.AddressLine1,
                    PostalCode = authResponse.PostalCode,
                    CityName = authResponse.CityName,
                    SAIDNumber = authResponse.SAIDNumber,
                    LegalName = authResponse.LegalName,
                    SitaAccreditation = authResponse.SitaAccreditation,
                    CorporateId = authResponse.SAIDNumber,
                    CountryId = authResponse.CountryName,
                    ProvinceName = authResponse.ProvinceName
                });
            }
            else
            {
                return Json(new { Error = "Failed to retrieve data from the API." });
            }
        }

        public async Task<IActionResult> GetOtp([FromBody] ApiIntegrationModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Otp))
            {
                return Json(new { Error = "OTP number cannot be empty." });
            }
            // FIXME: ELTON JUST FOR TEST
            var authResponse = await _apiAuthService.GetOtpAsync("0722153138", "elton.oliver@sita.co.za");

            

            if (authResponse != null)
            {
                return Json(new
                {
                    Otp = authResponse.Otp,
                });
            }
            else
            {
                return Json(new { Error = "Failed to retrieve data from the API." });
            }
        }

        [HttpGet]
        public IActionResult GetSessionData()
        {
            var sessionData = new
            {
                Token = HttpContext.Session.GetString("Token"),
                IsActive = HttpContext.Session.GetInt32("IsActive") == 1,
                MaaaNumber = HttpContext.Session.GetString("MaaaNumber"),
                Otp = HttpContext.Session.GetString("Otp"),
                Name = HttpContext.Session.GetString("Name"),
                Surname = HttpContext.Session.GetString("Surname"),
                CellphoneNumber = HttpContext.Session.GetString("CellphoneNumber"),
                EmailAddress = HttpContext.Session.GetString("EmailAddress"),
                AddressLine1 = HttpContext.Session.GetString("AddressLine1"),
                PostalCode = HttpContext.Session.GetString("PostalCode"),
                CityName = HttpContext.Session.GetString("CityName"),
                SAIDNumber = HttpContext.Session.GetString("SAIDNumber"),
                LegalName = HttpContext.Session.GetString("LegalName"),
                SitaAccreditation = HttpContext.Session.GetInt32("SitaAccreditation") == 1
            };

            return Json(sessionData);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View("~/Plugins/Custom.ApiIntegration/Views/Register.cshtml");
        }

    }
}
