using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Models;
public class EmailSettings
{
    public string SmtpServer { get; set; }
    public int SmtpPort { get; set; }
    public string SmtpUser { get; set; }
    public string SmtpPassword { get; set; }
    public string EmailFrom { get; set; }
    public bool EnableSsl { get; set; } = true;
    public string DisplayName { get; set; } = "SITA Procurement Portal";
}
