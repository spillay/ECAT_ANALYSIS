using Nop.Core;

namespace Nop.Plugin.SITA.ProductCascade.Domain
{
	public class SitaCertifiedProduct : BaseEntity
	{
		public string Cert_No { get; set; }
		public string Domain { get; set; }
		public string Brand { get; set; }
		public string Item { get; set; }
		public string Product { get; set; }
		public DateTime? Expiry { get; set; }
	}
}