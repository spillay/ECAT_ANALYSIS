using System;
using Nop.Core;

namespace Nop.Plugin.Custom.VendorAwardLetter.Models
{
    public class VendorAwardLetterRecord : BaseEntity
    {
        // public int VendorId { get; set; }  
        /*public string FileName { get; set; }  
        public string FilePath { get; set; } 
        public string ContentType { get; set; }  
        public string MaaaNumber { get; set; }
        public string Company {  get; set; }
        public int Status {  get; set; }
        public DateTime UploadedOn { get; set; }  */

        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string ContentType { get; set; }
        public DateTime? UploadedOn { get; set; }
        public string MaaaNumber { get; set; }
        public string Company { get; set; }
        public int Status { get; set; }
        public string RejectReason { get; set; }
        public string Email {  get; set; }
    }
}
