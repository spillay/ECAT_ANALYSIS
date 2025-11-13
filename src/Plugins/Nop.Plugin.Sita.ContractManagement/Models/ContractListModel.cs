namespace Nop.Plugin.Sita.ContractManagement.Models;

public class ContractListModel
{
	public int VendorId { get; set; }
	public IList<ContractRow> Contracts { get; set; } = new List<ContractRow>();

	public class ContractRow
	{
		public int Id { get; set; }
		public string ContractNumber { get; set; } = string.Empty;
		public bool IsActive { get; set; }
		public string ProvincesCsv { get; set; } = string.Empty;
		public string CreatedOnUtc { get; set; } = string.Empty;
	}
}
