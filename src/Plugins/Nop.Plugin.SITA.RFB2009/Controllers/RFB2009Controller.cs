using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.RFB2009.Models;
using Nop.Web.Controllers;
using Nop.Web.Framework.Controllers;
using System.Linq;
using System.Threading.Tasks;
using Nop.Services.Catalog;

namespace Nop.Plugin.SITA.RFB2009.Controllers
{
	public class RFB2009Controller : BasePublicController
	{
		private readonly ICategoryService _categoryService;

		public RFB2009Controller(ICategoryService categoryService)
		{
			_categoryService = categoryService;
		}

		[HttpGet]
		public async Task<IActionResult> Index()
		{
			var model = new RFB2009Model();
			var categories = await _categoryService.GetAllCategoriesByParentCategoryIdAsync(parentCategoryId: 1, showHidden: true);

			model.Categories = categories
				.OrderBy(c => c.DisplayOrder)
				.Select(c => c.Name)
				.ToList();
			return View("~/Plugins/SITA.RFB2009/Views/RFB2009/Form.cshtml", model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public IActionResult Submit(RFB2009Model model)
		{
			if (!ModelState.IsValid)
				return View("~/Plugins/SITA.RFB2009/Views/RFB2009/Form.cshtml", model);

			// TODO: Save model to database or send notification
			// Example summary display:
			ViewBag.Submitted = true;
			return View("~/Plugins/SITA.RFB2009/Views/RFB2009/Form.cshtml", model);
		}
	}
}
