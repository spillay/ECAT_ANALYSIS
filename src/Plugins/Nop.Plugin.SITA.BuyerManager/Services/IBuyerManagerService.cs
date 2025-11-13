using System.Threading.Tasks;
using Nop.Plugin.SITA.BuyerManager.Models;

namespace Nop.Plugin.SITA.BuyerManager.Services
{
	public interface IBuyerManagerService
	{
		Task LinkBuyerToManagerAsync(int buyerId, int? managerId, int departmentId);
		Task<BuyerManagerMapping> GetByBuyerIdAsync(int buyerId);
		Task UpdateManagerAsync(int buyerId, int newManagerId);
	}
}
