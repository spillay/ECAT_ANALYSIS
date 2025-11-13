using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Domain.Orders;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.Core.Infrastructure;
using Nop.Plugin.SITA.Core.Services;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Services.Events;

namespace Nop.Plugin.SITA.Core.Infrastructure
{
    /// <summary>
    /// Represents plugin startup for SITA Core
    /// </summary>
    public class PluginNopStartup : INopStartup
    {
        /// <summary>
        /// Add and configure any of the middleware
        /// </summary>
        /// <param name="services">Collection of service descriptors</param>
        /// <param name="configuration">Configuration of the application</param>
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register plugin services
            services.AddScoped<IRfqService, RfqService>();
            services.AddScoped<IRfqStatusService, RfqStatusService>();
            services.AddScoped<IRfqApprovalService, RfqApprovalService>();
            services.AddScoped<IRfqNotificationService, RfqNotificationService>();
            services.AddScoped<IManagerBuyerService, ManagerBuyerService>();

            // Register custom checkout validation services
            services.AddScoped<ICustomCheckoutValidationService, CustomCheckoutValidationService>();

            // Register view components
            services.AddTransient<Components.CustomCheckoutAttributesViewComponent>();

            // Register integration services
            services.AddHttpClient<CsdIntegrationService>();
            services.AddScoped<ICsdIntegrationService, CsdIntegrationService>();

            // Register event consumer for OrderPlacedEvent
            services.AddScoped<IConsumer<OrderPlacedEvent>, OrderEventConsumer>();
        }

        /// <summary>
        /// Configure the using of added middleware
        /// </summary>
        /// <param name="application">Builder for configuring an application's request pipeline</param>
        public void Configure(IApplicationBuilder application)
        {
            // No middleware configuration needed for this plugin
        }

        /// <summary>
        /// Gets order of this startup configuration implementation
        /// </summary>
        public int Order => 1000;
    }
}
