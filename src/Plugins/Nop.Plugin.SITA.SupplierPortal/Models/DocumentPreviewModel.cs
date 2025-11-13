using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Models;
public class DocumentPreviewModel
{
    public string FileName { get; set; }
    public string MimeType { get; set; }
    public string Base64Content { get; set; }
    public string DocumentType { get; set; }
}
