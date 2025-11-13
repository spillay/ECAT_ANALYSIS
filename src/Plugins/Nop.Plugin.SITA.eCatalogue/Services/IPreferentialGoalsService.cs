using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.ECatalogue.Models;

namespace Nop.Plugin.SITA.ECatalogue.Services;
public interface IPreferentialGoalsService
{
    public  Task<Dictionary<string, string>> GetGoalDisplayNamesAsync();
    public Task<List<string>> GetDocumentDisplayNamesAsync();
    public Task<List<SitaRFQPreferentialGoals>> GetAllPreferentialGoalsAsync(int Id);
}
