using Nop.Core.Domain.Security;

namespace Nop.Plugin.Sita.ContractManagement.Infrastructure
{
	public static class Permissions
	{
		public static readonly PermissionRecord ManageVendorContracts = new()
		{
			Name = "Admin area. Manage vendor contracts",
			SystemName = "ManageVendorContracts",
			Category = "Vendor management"
		};
	}
}
