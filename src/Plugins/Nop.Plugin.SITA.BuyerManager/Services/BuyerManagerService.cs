using System.Linq;
using System.Threading.Tasks;
using Nop.Data;
using Nop.Plugin.SITA.BuyerManager.Models;

namespace Nop.Plugin.SITA.BuyerManager.Services
{
	public class BuyerManagerService : IBuyerManagerService
	{
		private readonly IRepository<BuyerManagerMapping> _repository;

		public BuyerManagerService(IRepository<BuyerManagerMapping> repository)
		{
			_repository = repository;
		}

		public async Task LinkBuyerToManagerAsync(int buyerId, int? managerId, int departmentId)
		{
			var existing = await _repository.Table.FirstOrDefaultAsync(x => x.BuyerId == buyerId);
			if (existing == null)
			{
				await _repository.InsertAsync(new BuyerManagerMapping
				{
					BuyerId = buyerId,
					ManagerId = managerId,
					DepartmentId = departmentId
				});
			}
			else
			{
				existing.ManagerId = managerId;
				existing.DepartmentId = departmentId;
				await _repository.UpdateAsync(existing);
			}
		}

		public async Task<BuyerManagerMapping> GetByBuyerIdAsync(int buyerId)
			=> await _repository.Table.FirstOrDefaultAsync(x => x.BuyerId == buyerId);

		public async Task UpdateManagerAsync(int buyerId, int newManagerId)
		{
			var record = await GetByBuyerIdAsync(buyerId);
			if (record != null)
			{
				record.ManagerId = newManagerId;
				await _repository.UpdateAsync(record);
			}
		}
	}
}
