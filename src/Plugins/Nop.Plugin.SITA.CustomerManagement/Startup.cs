using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.CustomerManagement.Services;

namespace Nop.Plugin.SITA.CustomerManagement
{
	public class Startup : INopStartup
	{
		public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
		{
			services.AddScoped<ICustomerApiService, CustomerApiService>();
		}

		public void Configure(IApplicationBuilder application)
		{
		}

		public int Order => 1000;
	}
}
