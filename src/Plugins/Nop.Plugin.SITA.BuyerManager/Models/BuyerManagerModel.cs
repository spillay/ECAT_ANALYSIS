using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.BuyerManager.Models
{
	public record BuyerManagerModel : BaseNopEntityModel
	{
		public int BuyerId { get; set; }

		public int? ManagerId { get; set; }

		public int DepartmentId { get; set; }

		// Manager dropdown data
		public IList<SelectListItem> AvailableManagers { get; set; } = new List<SelectListItem>();

		// Department dropdown data
		public IList<SelectListItem> AvailableDepartments { get; set; } = new List<SelectListItem>();

		public IList<SelectListItem> AvailableCompanies { get; set; } = new List<SelectListItem>();

		// For convenience when showing current manager
		public int? CurrentManagerId { get; set; }

		public string? CurrentManagerName { get; set; }

		public BuyerManagerModel()
		{
			AvailableManagers = new List<SelectListItem>();
			AvailableDepartments = new List<SelectListItem>();
			AvailableCompanies = new List<SelectListItem>();
		}
	}
}
