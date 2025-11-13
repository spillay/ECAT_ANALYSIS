using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.RFB2009.Models
{
	public record RFB2009Model : BaseNopModel
	{
		public List<string>? Categories { get; set; }
		[MaxLength(4000)]
		public string? AsIs { get; set; }
		[MaxLength(4000)]
		public string? ToBe { get; set; }
		public List<IFormFile>? UploadedDocuments { get; set; }
		public IFormFile? FloorPlans { get; set; }
		public IFormFile? BusinessCase { get; set; }
		public bool IsBrandSpecific { get; set; }
		public string? Brand { get; set; }
		public string? SiteVisitDate { get; set; }
	}
}
