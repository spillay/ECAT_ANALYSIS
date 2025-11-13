using Nop.Web.Framework.Models;

namespace Nop.Plugin.Custom.UpdateVendorAwardLetter.Models
{
    public record UpdateVendorAwardLetterRecord : BaseNopModel
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }
        public DateTime? UploadedOn { get; set; }
        public string MaaaNumber { get; set; }
        public string Company { get; set; }
        public byte Status { get; set; }
        public string RejectReason { get; set; }
    }
}
