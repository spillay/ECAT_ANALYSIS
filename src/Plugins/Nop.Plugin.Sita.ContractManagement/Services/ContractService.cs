using Nop.Data;
using Nop.Core.Domain.Directory;
using Nop.Plugin.Sita.ContractManagement.Domain;

namespace Nop.Plugin.Sita.ContractManagement.Services;

public class ContractService : IContractService
{
	private readonly IRepository<SitaSupplierContract> _contractRepo;
	private readonly IRepository<SitaSupplierContractProvinceMapping> _mapRepo;
	private readonly IRepository<StateProvince> _provinceRepo;

	public ContractService(
		IRepository<SitaSupplierContract> contractRepo,
		IRepository<SitaSupplierContractProvinceMapping> mapRepo,
		IRepository<StateProvince> provinceRepo)
	{
		_contractRepo = contractRepo;
		_mapRepo = mapRepo;
		_provinceRepo = provinceRepo;
	}

	public Task<SitaSupplierContract> GetByIdAsync(int id) => _contractRepo.GetByIdAsync(id);

	public async Task<IList<SitaSupplierContract>> GetByVendorIdAsync(int vendorId, bool? active = null)
	{
		var query = _contractRepo.Table.Where(c => c.VendorId == vendorId);
		if (active.HasValue)
			query = query.Where(c => c.IsActive == active.Value);
		return await Task.FromResult(query.OrderByDescending(c => c.CreatedOnUtc).ToList());
	}

	public async Task InsertAsync(SitaSupplierContract contract, IList<int> provinceIds)
	{
		contract.CreatedOnUtc = contract.UpdatedOnUtc = DateTime.UtcNow;
		await _contractRepo.InsertAsync(contract);

		foreach (var pid in provinceIds.Distinct())
			await _mapRepo.InsertAsync(new SitaSupplierContractProvinceMapping { ContractId = contract.Id, ProvinceId = pid });
	}

	public async Task UpdateAsync(SitaSupplierContract contract, IList<int>? provinceIds = null)
	{
		contract.UpdatedOnUtc = DateTime.UtcNow;
		await _contractRepo.UpdateAsync(contract);

		if (provinceIds != null)
		{
			// reset mappings
			var existing = _mapRepo.Table.Where(m => m.ContractId == contract.Id).ToList();
			foreach (var e in existing)
				await _mapRepo.DeleteAsync(e);

			foreach (var pid in provinceIds.Distinct())
				await _mapRepo.InsertAsync(new SitaSupplierContractProvinceMapping { ContractId = contract.Id, ProvinceId = pid });
		}
	}

	public async Task DeleteAsync(SitaSupplierContract contract)
	{
		// delete mappings first
		var existing = _mapRepo.Table.Where(m => m.ContractId == contract.Id).ToList();
		foreach (var e in existing)
			await _mapRepo.DeleteAsync(e);

		await _contractRepo.DeleteAsync(contract);
	}

	public async Task<IList<StateProvince>> GetProvincesForContractAsync(int contractId)
	{
		var provinceIds = _mapRepo.Table.Where(m => m.ContractId == contractId).Select(m => m.ProvinceId).ToList();
		var provinces = _provinceRepo.Table.Where(p => provinceIds.Contains(p.Id)).OrderBy(p => p.Name).ToList();
		return await Task.FromResult(provinces);
	}
}
