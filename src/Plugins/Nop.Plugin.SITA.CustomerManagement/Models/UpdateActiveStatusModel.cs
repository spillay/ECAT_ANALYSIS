using Nop.Web.Framework.Models;
using System.ComponentModel.DataAnnotations;

namespace Nop.Plugin.SITA.CustomerManagement.Models
{
	public record UpdateActiveStatusModel : BaseNopModel
	{
		public string Email { get; set; }
		public bool Active { get; set; }
	}
}

