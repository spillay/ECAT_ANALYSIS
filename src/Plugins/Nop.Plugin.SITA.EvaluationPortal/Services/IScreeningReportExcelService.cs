using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.SITA.EvaluationPortal.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Services;
public interface IScreeningReportExcelService
{
    Task<byte[]> GenerateScreeningReportExcelAsync(List<ScreeningReportRFQModel> rfqReports);
}