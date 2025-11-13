using Nop.Core;

namespace Nop.Plugin.SITA.BuyerManager.Domain
{
	public class SitaDepartment : BaseEntity
	{
		public string Department { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
	}
}
