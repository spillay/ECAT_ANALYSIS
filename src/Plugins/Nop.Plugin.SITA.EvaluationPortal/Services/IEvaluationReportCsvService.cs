using System.IO;
using System.Threading.Tasks;
using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface IEvaluationReportCsvService
    {
        Task<byte[]> GenerateEvaluationReportCsvAsync(ConsolidatedEvaluationReportModel model);
        Task<ConsolidatedEvaluationReportModel> ReadEvaluationReportCsvAsync(Stream csvStream);
    }
}
