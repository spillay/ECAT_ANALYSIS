using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.ApiIntegration.Models
{
    public record ApiIntegrationModel : BaseNopModel
    {
        public string Token { get; set; }
        public bool IsActive { get; set; } // Changed to bool for better type representation
        public string MaaaNumber { get; set; }
        public string Otp { get; set; }
        public bool SitaAccreditaion { get; set; }

    }
}
