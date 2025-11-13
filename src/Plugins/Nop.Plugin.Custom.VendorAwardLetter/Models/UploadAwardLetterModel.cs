using Microsoft.AspNetCore.Http;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.VendorAwardLetter.Models
{
    public record UploadAwardLetterModel:BaseNopModel
    {
        public IFormFile AwardLetterFile { get; set; }  // Uploaded file
        public string FileName { get; set; }  // Original file name
        public string ContentType { get; set; }  
        public DateTime UploadedOn { get; set; } = DateTime.UtcNow;
    }
}

