using Nop.Core;
using System.ComponentModel.DataAnnotations.Schema;
namespace Nop.Plugin.Sita.ContractManagement.Domain;

public class SitaSupplierContractProvinceMapping : BaseEntity
{
	public int ContractId { get; set; }
	public int ProvinceId { get; set; } // relates to NopCommerce StateProvince
}
