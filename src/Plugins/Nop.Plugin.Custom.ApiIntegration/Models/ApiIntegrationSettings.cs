using Nop.Core.Configuration;

namespace Nop.Plugin.Custom.ApiIntegration
{
    public class ApiIntegrationSettings : ISettings
    {
        public string UploadUrl { get; set; }
    }
}