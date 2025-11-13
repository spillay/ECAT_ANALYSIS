using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Domain.Customers;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.ManagerPortal.Services;
using Nop.Services.Events;

namespace Nop.Plugin.SITA.ManagerPortal.Infrastructure
{
    /// <summary>
    /// Startup configuration for Manager Portal plugin
    /// </summary>
    public class NopStartup : INopStartup
    {
        /// <summary>
        /// Register services and interfaces
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        /// <param name="configuration">Configuration</param>
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register the login event handler
            services.AddScoped<IConsumer<CustomerLoggedinEvent>, ManagerLoginEventHandler>();

            // Register the result filter for manager redirects
            services.Configure<MvcOptions>(options =>
            {
                options.Filters.Add<ManagerRedirectResultFilter>();
            });
        }

        /// <summary>
        /// Configure the HTTP request pipeline
        /// </summary>
        /// <param name="application">Application builder</param>
        public void Configure(IApplicationBuilder application)
        {
            // No middleware to configure
        }

        /// <summary>
        /// Order of this startup configuration implementation
        /// </summary>
        public int Order => 1;
    }
}