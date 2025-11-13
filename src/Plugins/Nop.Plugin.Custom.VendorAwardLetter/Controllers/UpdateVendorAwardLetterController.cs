using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.Custom.UpdateVendorAwardLetter.Services;
using Nop.Plugin.Custom.VendorAwardLetter.Services;
using Nop.Services.Security;
using Nop.Web.Framework.Controllers;
using System.Threading.Tasks;
using Nop.Plugin.Custom.VendorAwardLetter.Models;
using Nop.Core;
using Nop.Services.Messages;
using Nop.Core.Domain.Messages;
using DocumentFormat.OpenXml.ExtendedProperties;
using Nop.Core.Domain.Stores;
using Microsoft.Extensions.Configuration;

namespace Nop.Plugin.Custom.VendorAwardLetter.Controllers
{
    [Area("Admin")]
    public class UpdateVendorAwardLetterController : BasePluginController
    {
        private readonly IUpdateVendorAwardLetterService _vendorAwardLetterService;
        private readonly IPermissionService _permissionService;
        private readonly IQueuedEmailService _queuedEmailService;
        private readonly IStoreContext _storeContext;
        private readonly IEmailAccountService _emailAccountService;
        private readonly IConfiguration _configuration;

        public UpdateVendorAwardLetterController(
            IUpdateVendorAwardLetterService vendorAwardLetterService,
            IPermissionService permissionService,
            IQueuedEmailService queuedEmailService,
            IStoreContext storeContext,
            IEmailAccountService emailAccountService,
            IConfiguration configuration)
        {
            _vendorAwardLetterService = vendorAwardLetterService;
            _permissionService = permissionService;
            _queuedEmailService = queuedEmailService;
            _storeContext = storeContext;
            _emailAccountService = emailAccountService;
            _configuration = configuration;
        }

        public async Task<IActionResult> List()
        {
            /*if (!await _permissionService.AuthorizeAsync("ManageApiIntegration"))
                return AccessDeniedView();*/

            var model = await _vendorAwardLetterService.GetAwardLetterListAsync(); // Corrected method name
            return View("~/Plugins/Custom.VendorAwardLetter/Views/Admin/List.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            /*if (!await _permissionService.AuthorizeAsync("ManageApiIntegration"))
                return AccessDeniedView();*/

            var result = await _vendorAwardLetterService.ApproveAwardLetterAsync(id);
            /*if (result)
                return Json(new { success = true, message = "Award letter approved successfully." });*/
            if (result)
            {
                
                var vendorEmail = await _vendorAwardLetterService.GetVendorEmailByAwardLetterIdAsync(id);

                var body = $@"
                            <p>Dear Vendor,</p>
                            <p>Your award letter has been approved.</p>
                            <p>Proceed with <a href=" + _configuration["ApiIntegrationSettings:RegistrationLink"]  + ">Registration</a>.</p>" +
                            "<p>Best regards,<br>SITA</p>";

                // Previously USED: "Your award letter has been approved."
                await SendEmailToVendor(vendorEmail, "Your Award Letter Approval", body);

                return Json(new { success = true, message = "Award letter approved successfully." });
            }


            return Json(new { success = false, message = "Approval failed." });
        }

        public async Task SendEmailToVendor(string vendorEmail, string subject, string body)
        {
            if (string.IsNullOrEmpty(vendorEmail))
                return;

            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(1); 

            // Create the email object
            var email = new QueuedEmail
            {
                Priority = (QueuedEmailPriority)5, 
                Subject = subject,
                Body = body,
                From = emailAccount.Email,
                FromName = emailAccount.DisplayName,
                To = vendorEmail,
                ToName = "Vendor", 
                EmailAccountId = emailAccount.Id,
                CreatedOnUtc = DateTime.UtcNow
            };

            
            await _queuedEmailService.InsertQueuedEmailAsync(email);
        }


        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var fileData = await _vendorAwardLetterService.GetAwardLetterByIdAsync(id);
            if (fileData == null)
                return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(fileData.FilePath);
            // return File(fileBytes, fileData.ContentType, fileData.FileName);

            var contentType = "application/pdf";
            Response.Headers["Content-Disposition"] = $"inline; filename={fileData.FileName}";
            return File(fileBytes, contentType);
        }

        [HttpPost]
        public async Task<IActionResult> RejectAwardLetter(int id, [FromBody] RejectAwardLetterRequest request)
        {
            var vendorAwardLetter = await _vendorAwardLetterService.GetAwardLetterByIdAsync(id);
            if (vendorAwardLetter == null)
                return Json(new { success = false, message = "Vendor award letter not found" });

            var result = await _vendorAwardLetterService.RejectAwardLetterAsync(id, request.RejectReason);

            // Added by Elton for testing
            // var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(1);

            if (result)
            {
                var vendorEmail = await _vendorAwardLetterService.GetVendorEmailByAwardLetterIdAsync(id);

                if (string.IsNullOrEmpty(vendorEmail))
                {
                    return Json(new { success = false, message = "Vendor email not found" });
                }

                var subject = "Your Award Letter Rejection";
                /*var body = $"Dear Vendor,\n\n" +
                           $"We regret to inform you that your award letter has been rejected.\n\n" +
                           $"Reason for Rejection: {request.RejectReason}\n\n" +
                           $"Kind regards,\n" +
                           $"SITA";*/

                var body = $@"
                            <p>Dear Vendor,</p>
                            <p>We regret to inform you that your award letter has been rejected.</p>
                            <p><strong>Reason for Rejection:</strong> {request.RejectReason}</p>
                            <p><strong>Vendor Email:</strong> {vendorEmail}</p>
                            <p>Please review the submission.</p>
                            <p>Kind regards,<br>SITA</p>
                        ";

                // Send email to vendor
                await SendEmailToVendor(vendorEmail, subject, body);

                return Json(new { success = true, message = "Vendor has been rejected successfully" });
            }

            return Json(new { success = false, message = "Rejection failed" });
        }




    }
}
