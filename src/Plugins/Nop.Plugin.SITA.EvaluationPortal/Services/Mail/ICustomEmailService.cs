// ICustomEmailService.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Mail;
public interface ICustomEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string toName, string subject, string body, byte[] attachment = null, string attachmentFileName = null, string replyToEmail = null, string replyToName = null);
    Task<bool> SendEmailAsync(string toEmail, string subject, string body, string replyToEmail = null, string replyToName = null);
    Task<bool> TestConnectionAsync();
}