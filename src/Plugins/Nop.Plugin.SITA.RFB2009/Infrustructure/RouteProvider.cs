using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.RFB2009.Infrastructure
{
	public class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
		{
			endpointRouteBuilder.MapControllerRoute(
				name: "Plugin.SITA.RFB2009",
				pattern: "RFB2009-MVP",
				defaults: new { controller = "RFB2009", action = "Index" });
		}

		public int Priority => 0;
	}
}
