using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Nop.Core;
using Nop.Core.Domain.Messages;
using Nop.Plugin.Custom.VendorAwardLetter.Services;
using Nop.Services.Messages;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.Custom.VendorAwardLetter.Controllers
{
    [Route("api/vendor-award-letter")]
    public class VendorAwardLetterController : BasePluginController
    {
        private readonly IUploadAwardLetterService _uploadAwardLetterService;
        private readonly IQueuedEmailService _queuedEmailService;
        private readonly IStoreContext _storeContext;
        private readonly IEmailAccountService _emailAccountService;
        
        //ivate readonly ILogger<VendorAwardLetterController> _logger;

        public VendorAwardLetterController(
            IUploadAwardLetterService uploadAwardLetterService,
            IQueuedEmailService queuedEmailService,
            IStoreContext storeContext,
            IEmailAccountService emailAccountService/*
            ILogger<VendorAwardLetterController> logger*/)
        {
            _uploadAwardLetterService = uploadAwardLetterService;
            _queuedEmailService = queuedEmailService;
            _storeContext = storeContext;
            _emailAccountService = emailAccountService;
            //logger = logger;
        }

        public IActionResult UploadPage()
        {
            return View("~/Plugins/Custom.VendorAwardLetter/Views/UploadAwardLetter.cshtml");
        }

        [AllowAnonymous]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string maaaNumber, [FromForm] string company, [FromForm] string email)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            try
            {
                var existingAwardLetters = await _uploadAwardLetterService.GetVendorAwardLettersAsync(maaaNumber);
                if (existingAwardLetters != null && existingAwardLetters.Any(l => l.Status != 1))
                {
                    return BadRequest(new { message = "A file for this MAAA number already exists. Duplicate submissions are not allowed." });
                }

                var awardLetter = await _uploadAwardLetterService.SaveAwardLetterAsync(file, maaaNumber, company, email);
                // Send email notification
                await SendVendorSubmissionNotification(maaaNumber, company, email);
                return Ok(new { message = "File uploaded successfully", awardLetter });
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error uploading file for MAAA Number: {MaaaNumber}, Company: {Company}", maaaNumber, company);

                return StatusCode(500, new
                {
                    message = "An error occurred while uploading the file.",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        private async Task SendVendorSubmissionNotification(string maaaNumber, string company, string vendorEmail)
        {
            var store = await _storeContext.GetCurrentStoreAsync();
            var storeOwnerEmail = "elton.oliver@sita.co.za";
            var emailAccount = await _emailAccountService.GetEmailAccountByIdAsync(1);

            var subject = "New Vendor Award Letter Submission";
            var body = $@"
                            <p>Hello,</p>
                            <p>A new vendor has submitted an award letter for approval.</p>
                            <p><strong>Company:</strong> {company}</p>
                            <p><strong>MAAA Number:</strong> {maaaNumber}</p>
                            <p><strong>Vendor Email:</strong> {vendorEmail}</p>
                            <p>Please review the submission.</p>
                            <p>Best Regards,<br>{store.Name}</p>
                        ";

            var email = new QueuedEmail
            {
                Priority = (QueuedEmailPriority)5,
                Subject = subject,
                Body = body,
                From = emailAccount.Email,
                FromName = emailAccount.DisplayName,
                To = storeOwnerEmail,
                ToName = "Store Owner",
                EmailAccountId = emailAccount.Id,
                CreatedOnUtc = DateTime.UtcNow
            };

            await _queuedEmailService.InsertQueuedEmailAsync(email);
        }

		[AllowAnonymous]
		[HttpGet("list/{maaaNumber}")]
        public async Task<IActionResult> GetVendorAwardLetters(string maaaNumber)
        {
            var files = await _uploadAwardLetterService.GetVendorAwardLettersAsync(maaaNumber);
            return Ok(files);
        }
		[AllowAnonymous]
		[HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadAwardLetter(int id)
        {
            var fileRecord = await _uploadAwardLetterService.GetAwardLetterByIdAsync(id);
            if (fileRecord == null || !System.IO.File.Exists(fileRecord.FilePath))
                return NotFound("File not found.");

            var fileBytes = await System.IO.File.ReadAllBytesAsync(fileRecord.FilePath);

            return File(fileBytes, fileRecord.ContentType, fileRecord.FileName);
            
        }
    }
}
