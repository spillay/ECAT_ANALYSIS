using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.GetOtp.Services;

namespace Nop.Plugin.Custom.GetOtp
{
    public class Startup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register ApiAuthService with HttpClient
            services.AddHttpClient<GetOtpService>();

            // Register the controller service to handle the plugin's API routes
            services.AddControllers()
                    .AddApplicationPart(typeof(Startup).Assembly); 


            // Register ApiCsdValidationService with HttpClient
            //services.AddHttpClient<ApiCsdValidationService>();
        }

        public void Configure(IApplicationBuilder application)
        {
            // Additional middleware configuration if needed

            // Add middleware for API routing
           // application.UseRouting();  // Ensure routing is enabled

            // Configure endpoints for API controllers
           /* application.UseEndpoints(endpoints =>
            {
               
                endpoints.MapControllers(); 
            });*/
        }

        public int Order => 1;
    }
}

