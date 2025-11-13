using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.GetOtp.Models
{
    public record UserCheckModel: BaseNopModel
    {
        public string Email { get; set; }
        public string Phone { get; set; }
        public string IdNumber { get; set; }
        public string CorporateId { get; set; }
    }
}
