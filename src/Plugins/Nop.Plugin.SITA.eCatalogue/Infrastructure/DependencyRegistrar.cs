using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.ECatalogue.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.Sita.eCatalogue.Infrastructure
{
    /// <summary>
    /// Dependency registrar for eCatalogue plugin
    /// </summary>
    public class NopStartup : INopStartup
    {
        /// <summary>
        /// Configure services
        /// </summary>
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register PreferentialGoalsService
            
        }

        /// <summary>
        /// Configure middleware
        /// </summary>
        public void Configure(IApplicationBuilder application)
        {
            // No middleware to configure
        }

        /// <summary>
        /// Order of this startup configuration
        /// </summary>
        public int Order => 1000;
    }
}
