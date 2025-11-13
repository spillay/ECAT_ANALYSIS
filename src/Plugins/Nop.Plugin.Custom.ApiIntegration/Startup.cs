using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.ApiIntegration.Services;

namespace Nop.Plugin.Custom.ApiIntegration
{
    public class Startup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register ApiAuthService with HttpClient
            services.AddHttpClient<ApiAuthService>();

            // Register ApiCsdValidationService with HttpClient
            //services.AddHttpClient<ApiCsdValidationService>();
        }

        public void Configure(IApplicationBuilder application)
        {
            // Additional middleware configuration if needed
        }

        public int Order => 1; // Ensure it runs early in the startup pipeline
    }
}
