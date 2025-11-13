using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.GetOtp.Models
{
    public record GetOtpModel : BaseNopModel
    {
        public string UserEmail { get; set; }
        public string UserCellphone { get; set; }
    }
}
