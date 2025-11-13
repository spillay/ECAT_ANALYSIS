using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Custom.GetOtp.Models;
using Nop.Plugin.Custom.GetOtp.Services;
using Nop.Web.Framework.Controllers;
using System.Threading.Tasks;
using Nop.Services.Customers;
using Nop.Core.Domain.Customers;

namespace Nop.Plugin.Custom.GetOtp.Controllers
{
    public class GetOtpController : BasePluginController
    {
        private readonly GetOtpService _getOtpService;
        private readonly ICustomerService _customerService;

        public GetOtpController(GetOtpService getOtpService, ICustomerService customerService)
        {
            _getOtpService = getOtpService ?? throw new System.ArgumentNullException(nameof(getOtpService));
            _customerService = customerService ?? throw new System.ArgumentNullException(nameof(customerService));
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetOtpRequest([FromQuery] string userEmail, [FromQuery] string userCellphone)
        {
            if (string.IsNullOrEmpty(userEmail) || string.IsNullOrEmpty(userCellphone))
            {
                return Json(new { Error = "Email and Cellphone cannot be empty." });
            }

            var authOtpResponse = await _getOtpService.GetOtpAsync(userCellphone, userEmail);

            if (authOtpResponse != null)
            {
                return Json(new { Otp = authOtpResponse.Otp });
            }
            else
            {
                return Json(new { Error = "Failed to retrieve OTP from API." });
            }
        }

        [HttpPost]
        [Route("check-user-exists")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckUserExists([FromBody] UserCheckModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Phone) ||
                string.IsNullOrEmpty(model.IdNumber) || string.IsNullOrEmpty(model.CorporateId))
            {
                return Json(new { exists = true, message = "All fields are required." });
            }

            var existingUser = await _customerService.GetCustomerByCriteriaAsync(
                model.Phone?.Trim(),
                model.IdNumber?.Trim(),
                model.Email?.Trim(),
                model.CorporateId?.Trim()
            );

            var existingFields = new List<string>();


            if (existingUser != null)
            {
                //return Json(new { exists = true, message = "A user with these details already exists." });
                if (existingUser.Email == model.Email?.Trim())
                {
                    existingFields.Add("Email Address");
                }

                if (existingUser.Phone == model.Phone?.Trim())
                {
                    existingFields.Add("Phone Number");
                }

                if (existingUser.IdNumber == model.IdNumber?.Trim())
                {
                    existingFields.Add("ID Number");
                }

                if (existingUser.CorporateId == model.CorporateId?.Trim())
                {
                    existingFields.Add("Employee Number");
                }

                // (Tester Request - Thabelo) If any fields exist, return a detailed response with the field(s) and a message to contact the system administrator
                return Json(new { exists = true, message = $"A user with these details already exists: ID Number, Employee Number, Phone Number or Email Address.\nPlease contact the system administrator for further assistance.\nContact Us: contact.centre@sita.co.za | 0800 SITA Cares / 0800 748 222" });

            }

            return Json(new { exists = false });
        }

    }
}
