using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Sita.ContractManagement.Services;
using Nop.Web.Framework.Infrastructure.Extensions;

namespace Nop.Plugin.Sita.ContractManagement.Infrastructure;

public class SitaContractManagementStartup : INopStartup
{
	public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
	{
		services.AddScoped<IContractService, ContractService>();
	}

	public void Configure(IApplicationBuilder application)
	{
		// nothing special here
	}

	public int Order => 3000; // after core
}
