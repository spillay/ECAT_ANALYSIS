using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.SITA.ProductCascade.Models;
using Nop.Plugin.SITA.ProductCascade.Services;
using Nop.Services.Common;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;
using System.Linq;

namespace Nop.Plugin.SITA.ProductCascade.Controllers
{
	[AutoValidateAntiforgeryToken]
	public class CascadeController : BasePluginController
	{
		private readonly IProductCascadeService _cascadeService;
		private readonly IGenericAttributeService _genericAttributeService;
		private readonly IWorkContext _workContext;

		public CascadeController(
			IProductCascadeService cascadeService, 
			IGenericAttributeService genericAttributeService,
			IWorkContext workContext
			)
		{
			_cascadeService = cascadeService;
			_genericAttributeService = genericAttributeService;
			_workContext = workContext;
		}

		// Admin Index View
		[Area("Admin")]
		[AuthorizeAdmin]
		public IActionResult Index()
		{
			var items = _cascadeService.GetItems();
			ViewBag.Items = items;  // keep for Admin view
			return View("~/Plugins/SITA.ProductCascade/Views/Cascade/Index.cshtml");
		}

		// Checkout view for cascading dropdowns
		[HttpGet]
		public IActionResult Checkout()
		{
			var items = _cascadeService.GetItems();

			var model = new ProductCascadeModel
			{
				Item = items,
				Brand = new List<string>(),   // empty initially
				Product = new List<string>()  // empty initially
			};

			return View("~/Plugins/SITA.ProductCascade/Views/Shared/_ProductCascadeCheckout.cshtml", model);
		}

		[HttpGet]
		public IActionResult GetBrandsByItem(string item)
		{
			var brands = _cascadeService.GetBrandsByItem(item)
				.OrderBy(x => x)
				.ToList();
			return Json(brands);
		}

		[HttpGet]
		public IActionResult GetProductsByItemAndBrand(string item, string brand)
		{
			var products = _cascadeService.GetProductsByItemAndBrand(item, brand)
				.OrderBy(x => x)
				.ToList();
			return Json(products);
		}

		[HttpGet]
		public IActionResult GetBrandsByItemName(string itemName)
		{
			if (string.IsNullOrWhiteSpace(itemName))
				return Json(new string[0]);

			var brands = _cascadeService.GetBrandsByItemName(itemName);
			return Json(brands);
		}

		[HttpGet]
		public IActionResult GetProductsByItemNameAndBrand(string itemName, string brand)
		{
			if (string.IsNullOrWhiteSpace(itemName) || string.IsNullOrWhiteSpace(brand))
				return Json(new string[0]);

			var products = _cascadeService.GetProductsByItemNameAndBrand(itemName, brand);
			return Json(products);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> SaveCascadeSelection(int productId, string item, string brand, string model, IFormFile pdfFile)
		{
			var customer = await _workContext.GetCurrentCustomerAsync();

			string savedFileName = null;

			if (pdfFile != null && pdfFile.Length > 0)
			{
				// Validate PDF
				if (pdfFile.ContentType != "application/pdf")
					return BadRequest("Only PDF files are allowed.");

				if (pdfFile.Length > 5 * 1024 * 1024)
					return BadRequest("File size exceeds 5MB.");

				// Generate unique filename
				savedFileName = $"{Guid.NewGuid()}_{Path.GetFileName(pdfFile.FileName)}";

				// Ensure folder exists
				var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
				if (!Directory.Exists(uploadPath))
					Directory.CreateDirectory(uploadPath);

				var filePath = Path.Combine(uploadPath, savedFileName);

				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await pdfFile.CopyToAsync(stream);
				}
			}

			var data = new
			{
				ProductId = productId,
				Item = item,
				Brand = brand,
				Model = model,
				PdfFile = savedFileName,
				Date = DateTime.UtcNow
			};

			var json = System.Text.Json.JsonSerializer.Serialize(data);

			await _genericAttributeService.SaveAttributeAsync(customer, $"CascadeSelection_Product_{productId}", json);

			return Json(new { success = true, fileName = savedFileName });
		}

		[HttpGet]
		public async Task<IActionResult> GetPicturesByItemBrandProduct(string item, string brand, string product)
		{
			// Await the async service call
			var pictures = await _cascadeService.GetPicturesByCascadeAsync(item, brand, product);

			// Return only image URLs
			var result = pictures.Select(p => new
			{
				ThumbUrl = p.ThumbUrl,
				FullUrl = p.FullUrl,
				DefaultUrl = p.DefaultUrl
			});

			return Json(result);
		}




	}
}
