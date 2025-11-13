using Nop.Core;

namespace Nop.Plugin.SITA.BuyerManager.Models
{
	public class BuyerManagerMapping : BaseEntity
	{
		public int BuyerId { get; set; }
		public int? ManagerId { get; set; }
		public int DepartmentId { get; set; }
	}
}
