using Nop.Web.Framework.Models;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.CustomerManagement.Models
{
	public record ExternalCustomerRegisterModel : BaseNopModel
	{
		[Required]
		public string Email { get; set; }

		[Required]
		public string ExternalUserId { get; set; }

		[Required]
		public string FirstName { get; set; }

		[Required]
		public string LastName { get; set; }

		[Required]
		public string Role { get; set; }

		public int CountryId { get; set; }
		public int StateProvinceId { get; set; }

		public int Doa { get; set; }

		public string IdNumber { get; set; }
	}
}
