// CustomEmailService.cs
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.SupplierPortal.Models;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Mail
{
    public class CustomEmailService : ICustomEmailService
    {
        #region Fields

        private readonly EmailSettings _emailSettings;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public CustomEmailService(IOptions<EmailSettings> emailSettings, ILogger logger)
        {
            _emailSettings = emailSettings.Value;
            _logger = logger;
        }

        #endregion

        #region Methods

        public async Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string body, byte[] attachment = null, string attachmentFileName = null, string replyToEmail = null, string replyToName = null)
        {
            try
            {
                await _logger.InformationAsync($"Attempting to send email to: {toEmail}, Subject: {subject}");

                // Validate configuration
                if (!await IsConfigurationValidAsync())
                {
                    await _logger.ErrorAsync("Email configuration is invalid. Please check appsettings.json");
                    return false;
                }

                using var smtpClient = CreateSmtpClient();
                using var mailMessage = CreateMailMessage(toEmail, toName, subject, body, replyToEmail, replyToName);

                // Add attachment if provided
                if (attachment != null && !string.IsNullOrEmpty(attachmentFileName))
                {
                    using var stream = new System.IO.MemoryStream(attachment);
                    var contentType = GetContentType(attachmentFileName);
                    mailMessage.Attachments.Add(new Attachment(stream, attachmentFileName, contentType));
                }

                await smtpClient.SendMailAsync(mailMessage);

                await _logger.InformationAsync($"Email sent successfully to: {toEmail}");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Failed to send email to {toEmail}: {ex.Message}", ex);
                return false;
            }
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, string replyToEmail = null, string replyToName = null)
        {
            return await SendEmailAsync(toEmail, toEmail, subject, body, null, null, replyToEmail, replyToName);
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                await _logger.InformationAsync("Testing SMTP connection...");

                if (!await IsConfigurationValidAsync())
                {
                    await _logger.ErrorAsync("Email configuration is invalid");
                    return false;
                }

                using var smtpClient = CreateSmtpClient();

                // Test connection by creating a test message to ourselves
                using var testMessage = CreateMailMessage(_emailSettings.EmailFrom, "Test", "SMTP Connection Test",
                    $"Test email sent at {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC");

                await smtpClient.SendMailAsync(testMessage);

                await _logger.InformationAsync("SMTP connection test successful");
                return true;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SMTP connection test failed: {ex.Message}", ex);
                return false;
            }
        }

        #endregion

        #region Utilities

        private SmtpClient CreateSmtpClient()
        {
            return new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                EnableSsl = _emailSettings.EnableSsl,
                Credentials = new NetworkCredential(_emailSettings.SmtpUser, _emailSettings.SmtpPassword),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Timeout = 30000 // 30 seconds
            };
        }

        private MailMessage CreateMailMessage(string toEmail, string toName, string subject, string body, string replyToEmail = null, string replyToName = null)
        {
            var mailMessage = new MailMessage
            {
                From = new MailAddress(_emailSettings.EmailFrom, _emailSettings.DisplayName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(new MailAddress(toEmail, toName));

            // Add reply-to address if provided
            if (!string.IsNullOrEmpty(replyToEmail))
            {
                var replyToAddress = string.IsNullOrEmpty(replyToName)
                    ? new MailAddress(replyToEmail)
                    : new MailAddress(replyToEmail, replyToName);

                mailMessage.ReplyToList.Add(replyToAddress);

                _logger.InformationAsync($"Added reply-to address: {replyToEmail}").Wait();
            }

            return mailMessage;
        }

        private async Task<bool> IsConfigurationValidAsync()
        {
            if (string.IsNullOrEmpty(_emailSettings.SmtpServer))
            {
                await _logger.ErrorAsync("SMTP Server is not configured");
                return false;
            }

            if (string.IsNullOrEmpty(_emailSettings.SmtpUser))
            {
                await _logger.ErrorAsync("SMTP User is not configured");
                return false;
            }

            if (string.IsNullOrEmpty(_emailSettings.SmtpPassword))
            {
                await _logger.ErrorAsync("SMTP Password is not configured");
                return false;
            }

            if (_emailSettings.SmtpPort <= 0)
            {
                await _logger.ErrorAsync("SMTP Port is not configured properly");
                return false;
            }

            if (string.IsNullOrEmpty(_emailSettings.EmailFrom))
            {
                await _logger.ErrorAsync("Email From address is not configured");
                return false;
            }

            return true;
        }

        private string GetContentType(string fileName)
        {
            var extension = System.IO.Path.GetExtension(fileName)?.ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".txt" => "text/plain",
                _ => "application/octet-stream"
            };
        }

        #endregion
    }
}