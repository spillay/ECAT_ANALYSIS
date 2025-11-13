using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.Sita.ContractManagement.Models;

public class ContractModel
{
	public int Id { get; set; }

	[Required]
	[Display(Name = "Contract number")]
	public string ContractNumber { get; set; } = string.Empty;

	public int VendorId { get; set; }

	[Display(Name = "Active")] public bool IsActive { get; set; } = true;

	[Display(Name = "Provinces")] public IList<int> SelectedProvinceIds { get; set; } = new List<int>();

	public IList<SelectListItem> AvailableProvinces { get; set; } = new List<SelectListItem>();
}
