using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.SITA.ProductCascade.Infrastructure
{
	public class RouteProvider : IRouteProvider
	{
		public void RegisterRoutes(IEndpointRouteBuilder endpointRouteBuilder)
		{
			endpointRouteBuilder.MapControllerRoute(
				name: "Plugin.SITA.ProductCascade.AddToCart",
				pattern: "Plugins/SITA/ProductCascade/AddToCart",
				defaults: new { controller = "Cascade", action = "AddToCart" }
			);
		}

		public int Priority => 0;
	}
}
