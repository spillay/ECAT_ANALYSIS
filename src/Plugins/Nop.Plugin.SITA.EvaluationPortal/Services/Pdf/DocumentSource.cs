using Nop.Core.Domain.Localization;
using QuestPDF.Helpers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    public abstract class DocumentSource
    {
        public Language Language { get; set; }
        public string FontFamily { get; set; }
        public PageSize PageSize { get; set; }
        public string StoreUrl { get; set; }
        public byte[] LogoData { get; set; }
        public string GeneratedBy { get; set; }
    }
}