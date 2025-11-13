using Nop.Plugin.Sita.ContractManagement.Domain;
using Nop.Core.Domain.Directory;

namespace Nop.Plugin.Sita.ContractManagement.Services;

public interface IContractService
{
	Task<SitaSupplierContract> GetByIdAsync(int id);
	Task<IList<SitaSupplierContract>> GetByVendorIdAsync(int vendorId, bool? active = null);
	Task InsertAsync(SitaSupplierContract contract, IList<int> provinceIds);
	Task UpdateAsync(SitaSupplierContract contract, IList<int>? provinceIds = null);
	Task DeleteAsync(SitaSupplierContract contract);
	Task<IList<StateProvince>> GetProvincesForContractAsync(int contractId);
}
