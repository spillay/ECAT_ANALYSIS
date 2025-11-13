using Nop.Core.Domain.Localization;
using QuestPDF.Helpers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services.Pdf
{
    public class RfqCancellationSource : DocumentSource
    {
        public string OurRef { get; set; }
        public string Enquiries { get; set; }
        public string BuyerFullName { get; set; } 
        public string Tel { get; set; }
        public string Date { get; set; }
        public string RfqNumber { get; set; }
        public string RfqTitle { get; set; }
        public string DepartmentName { get; set; }
        public string Province { get; set; }
        public string EntityName { get; set; }
        public string CancellationReason { get; set; }
    }
}