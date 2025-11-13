using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.ProductCascade.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ProductCascade
{
	public class Startup : INopStartup
	{
		public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
		{
			// Register service
			services.AddScoped<IProductCascadeService, ProductCascadeService>();

			// Register HttpClient
			services.AddHttpClient();

			


		}

		public void Configure(IApplicationBuilder application)
		{
			// Middleware configurations
			application.UseStaticFiles();
		}

		public int Order => 1;
	}
}
