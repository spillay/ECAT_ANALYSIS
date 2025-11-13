using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.BuyerManager.Services;

namespace Nop.Plugin.SITA.BuyerManager
{
	public class Startup : INopStartup
	{
		// Called by nopCommerce at startup to register dependencies
		public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
		{
			// Register your plugin services here
			services.AddScoped<IBuyerManagerService, BuyerManagerService>();
		}

		// Called by nopCommerce after app initialization — optional for middleware
		public void Configure(IApplicationBuilder application)
		{
			// Nothing to configure for now
		}

		// Determines load order relative to other startups (higher = later)
		public int Order => 1000;
	}
}
