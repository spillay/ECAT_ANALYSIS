using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface IScreeningReportPdfService
    {
        Task<byte[]> GeneratePdfReportAsync(ScreeningReportModel model);
    }
}