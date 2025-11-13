using Nop.Web.Framework.Mvc.ModelBinding;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.ApiIntegration.Models
{
    public record ConfigurationModel : BaseNopModel
    {
        [NopResourceDisplayName("Plugins.Custom.ApiIntegration.UploadUrl")]
        public string UploadUrl { get; set; }
    }
}
