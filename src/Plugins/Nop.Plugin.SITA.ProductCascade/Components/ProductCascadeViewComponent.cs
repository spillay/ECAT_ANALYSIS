/*using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ProductCascade.Services;
using Nop.Plugin.SITA.ProductCascade.Models;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.ProductCascade.Components
{
	[ViewComponent(Name = "ProductCascadeCheckout")]
	public class ProductCascadeViewComponent : ViewComponent
	{
		private readonly IProductCascadeService _productCascadeService;

		public ProductCascadeViewComponent(IProductCascadeService productCascadeService)
		{
			_productCascadeService = productCascadeService;
		}

		public IViewComponentResult Invoke()
		{
			var items = _productCascadeService.GetItems();
			var firstItem = items.FirstOrDefault();

			var brands = firstItem != null
				? _productCascadeService.GetBrandsByItem(firstItem)
				: new List<string>();

			var firstBrand = brands.FirstOrDefault();

			var products = (firstItem != null && firstBrand != null)
				? _productCascadeService.GetProductsByItemAndBrand(firstItem, firstBrand)
				: new List<string>();

			var model = new ProductCascadeModel
			{
				Item = items,
				Brand = brands,
				Product = products
			};

			return View("~/Plugins/SITA.ProductCascade/Views/Shared/_ProductCascadeCheckout.cshtml", model);
		}
	}
}
*/

using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ProductCascade.Services;

namespace Nop.Plugin.SITA.ProductCascade.Components
{
	[ViewComponent(Name = "ProductCascadeCheckout")]
	public class ProductCascadeCheckoutViewComponent : ViewComponent
	{
		private readonly IProductCascadeService _cascadeService;

		public ProductCascadeCheckoutViewComponent(IProductCascadeService cascadeService)
		{
			_cascadeService = cascadeService;
		}

		/*public IViewComponentResult Invoke(string itemName)
		{
			// Get all available items for dropdown (even though we’ll hide it)
			var model = _cascadeService.PrepareModel();

			// Pass the item name through ViewData
			ViewData["ItemName"] = itemName;

			return View("~/Plugins/SITA.ProductCascade/Views/Shared/_ProductCascadeCheckout.cshtml", model);
		}*/

		public IViewComponentResult Invoke(string itemName)
		{
			var model = _cascadeService.PrepareModel();
			ViewData["ItemName"] = itemName;

			return View("~/Plugins/SITA.ProductCascade/Views/Shared/_ProductCascadeCheckout.cshtml", model);
		}

	}
}
