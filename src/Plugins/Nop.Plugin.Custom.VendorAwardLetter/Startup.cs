using System;
using Google;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.UpdateVendorAwardLetter.Services;
using Nop.Plugin.Custom.VendorAwardLetter.Services; 

namespace Nop.Plugin.Custom.VendorAwardLetter
{
    public class Startup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register service
            services.AddScoped<IUpdateVendorAwardLetterService, UpdateVendorAwardLetterService>();

            // Register service
            services.AddScoped<IUploadAwardLetterService, UploadAwardLetterService>();

            // Register HttpClient
            services.AddHttpClient();

   
            
        }

        public void Configure(IApplicationBuilder application)
        {
            // Middleware configurations
        }

        public int Order => 1;
    }
}
