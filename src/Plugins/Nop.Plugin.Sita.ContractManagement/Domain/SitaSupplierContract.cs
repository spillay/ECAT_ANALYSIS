using Nop.Core;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nop.Plugin.Sita.ContractManagement.Domain
{
	public class SitaSupplierContract : BaseEntity
	{
		public int VendorId { get; set; }
		public string ContractNumber { get; set; } = string.Empty;
		public int ContractId { get; set; } // relates to NopCommerce Category
		public bool IsActive { get; set; } = true;
		public DateTime StartDateUtc { get; set; }
		public DateTime ExpireDateUtc { get; set; }
		public DateTime CreatedOnUtc { get; set; }
		public DateTime UpdatedOnUtc { get; set; }
	}
}
