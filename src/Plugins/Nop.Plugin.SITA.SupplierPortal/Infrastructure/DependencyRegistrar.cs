using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Web.Framework.Infrastructure;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Core.Infrastructure;
using Nop.Services.Events;
using Nop.Plugin.SITA.Core.Events;
using Nop.Plugin.SITA.SupplierPortal.Events;

namespace Nop.Plugin.SITA.SupplierPortal.Infrastructure
{
    public class NopStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.ISupplierService, Nop.Plugin.SITA.SupplierPortal.Services.SupplierService>();
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.ISupplierOrderService, Nop.Plugin.SITA.SupplierPortal.Services.SupplierOrderService>();
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.ISupplierRFQService, Nop.Plugin.SITA.SupplierPortal.Services.SupplierRFQService>();
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.IRFQQuestionnaireService, Nop.Plugin.SITA.SupplierPortal.Services.RFQQuestionnaireService>();
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.IPreferentialGoalCacheService, Nop.Plugin.SITA.SupplierPortal.Services.PreferentialGoalCacheService>();
            services.AddScoped<Nop.Plugin.SITA.SupplierPortal.Services.ISupplierRotationService, Nop.Plugin.SITA.SupplierPortal.Services.SupplierRotationService>();
            services.AddScoped<SupplierPortalLocalizationService>();

            // Register event consumer for RFQPublishedEvent
            services.AddScoped<IConsumer<RFQPublishedEvent>, RFQPublishedEventConsumer>();
        }

        public void Configure(IApplicationBuilder application)
        {
            // No middleware to configure
        }

        public int Order => 1;
    }
}