using Nop.Web.Framework.Models;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    public partial record CsdValidationModel : BaseNopModel
    {
        public int SubmissionId { get; set; }
        public bool IsValid { get; set; }
        public List<string> CheckResults { get; set; }
        public CsdSupplierEvaluationResult ValidationResult { get; set; }
    }
}