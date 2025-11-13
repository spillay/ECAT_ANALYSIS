using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Nop.Core.Domain.Customers;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.Sita.ContractManagement.Domain;
using Nop.Services.Customers;
using Nop.Services.Logging;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    /// <summary>
    /// Supplier rotation service implementation
    /// </summary>
    public class SupplierRotationService : ISupplierRotationService
    {
        #region Fields

        private readonly IRepository<Customer> _customerRepository;
        private readonly IRepository<CustomerCustomerRoleMapping> _customerCustomerRoleMappingRepository;
        private readonly IRepository<SitaSupplierContract> _contractRepository;
        private readonly IRepository<SitaSupplierContractProvinceMapping> _contractProvinceMappingRepository;
        private readonly IRepository<SupplierRotationState> _supplierRotationStateRepository;
        private readonly ICustomerService _customerService;
        private readonly ILogger _logger;

        #endregion

        #region Ctor

        public SupplierRotationService(
            IRepository<Customer> customerRepository,
            IRepository<CustomerCustomerRoleMapping> customerCustomerRoleMappingRepository,
            IRepository<SitaSupplierContract> contractRepository,
            IRepository<SitaSupplierContractProvinceMapping> contractProvinceMappingRepository,
            IRepository<SupplierRotationState> supplierRotationStateRepository,
            ICustomerService customerService,
            ILogger logger)
        {
            _customerRepository = customerRepository;
            _customerCustomerRoleMappingRepository = customerCustomerRoleMappingRepository;
            _contractRepository = contractRepository;
            _contractProvinceMappingRepository = contractProvinceMappingRepository;
            _supplierRotationStateRepository = supplierRotationStateRepository;
            _customerService = customerService;
            _logger = logger;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets suppliers for an RFQ based on business rules
        /// </summary>
        public virtual async Task<IList<Customer>> GetSuppliersForRFQAsync(SitaRFQ rfq)
        {
            if (rfq == null)
                throw new ArgumentNullException(nameof(rfq));

            try
            {
                // Get all suppliers in the RFQ's province
                var suppliersInProvince = await GetSuppliersInProvinceAsync(rfq.ProvinceId);

                if (!suppliersInProvince.Any())
                {
                    await _logger.WarningAsync($"SupplierRotationService: No suppliers found in province {rfq.ProvinceId} for RFQ {rfq.Id}");
                    return new List<Customer>();
                }

                // Determine selection mode based on business rules
                var selectionMode = DetermineSelectionMode(rfq);

                if (selectionMode == SupplierSelectionMode.AllSuppliers)
                {
                    await _logger.InformationAsync($"SupplierRotationService: Sending RFQ {rfq.Id} to all {suppliersInProvince.Count} suppliers in province {rfq.ProvinceId}");
                    return suppliersInProvince;
                }

                // Apply rotation logic
                var rotationCount = rfq.RotationSupplierCount ?? GetDefaultRotationCount(suppliersInProvince.Count);
                var selectedSuppliers = await ApplyRotationLogicAsync(suppliersInProvince, rfq.ProvinceId, rotationCount);

                await _logger.InformationAsync($"SupplierRotationService: Selected {selectedSuppliers.Count} suppliers via rotation for RFQ {rfq.Id} in province {rfq.ProvinceId}");

                return selectedSuppliers;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SupplierRotationService: Error getting suppliers for RFQ {rfq.Id}", ex);
                throw;
            }
        }

        /// <summary>
        /// Gets all active suppliers in a specific province through their contracts
        /// </summary>
        public virtual async Task<IList<Customer>> GetSuppliersInProvinceAsync(int provinceId)
        {
            try
            {
                // Get supplier role
                var supplierRole = await _customerService.GetCustomerRoleBySystemNameAsync("Suppliers");
                if (supplierRole == null)
                {
                    await _logger.WarningAsync("SupplierRotationService: Supplier role not found");
                    return new List<Customer>();
                }

                // Query suppliers with active contracts in the specified province
                var query = from customer in _customerRepository.Table
                            join roleMapping in _customerCustomerRoleMappingRepository.Table on customer.Id equals roleMapping.CustomerId
                            join contract in _contractRepository.Table on customer.VendorId equals contract.VendorId
                            join contractMapping in _contractProvinceMappingRepository.Table on contract.Id equals contractMapping.ContractId
                            where roleMapping.CustomerRoleId == supplierRole.Id &&
                                  customer.Active &&
                                  !customer.Deleted &&
                                  contract.IsActive &&
                                  contractMapping.ProvinceId == provinceId
                            select customer;

                var suppliers = await query.Distinct().ToListAsync();

                await _logger.InformationAsync($"SupplierRotationService: Found {suppliers.Count} active suppliers in province {provinceId}");

                return suppliers;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SupplierRotationService: Error getting suppliers for province {provinceId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Applies rotation logic to select a subset of suppliers
        /// </summary>
        public virtual async Task<IList<Customer>> ApplyRotationLogicAsync(IList<Customer> suppliers, int provinceId, int count)
        {
            if (suppliers == null || !suppliers.Any())
                return new List<Customer>();

            // If requested count is greater than or equal to available suppliers, return all
            if (count >= suppliers.Count)
            {
                await _logger.InformationAsync($"SupplierRotationService: Requested count ({count}) >= available suppliers ({suppliers.Count}), returning all suppliers");
                return suppliers;
            }

            try
            {
                // Get rotation state for the province
                var rotationState = await GetOrCreateRotationStateAsync(provinceId);

                // Parse last selected supplier IDs
                var lastSelectedIds = new List<int>();
                if (!string.IsNullOrEmpty(rotationState.LastSelectedSupplierIds))
                {
                    try
                    {
                        lastSelectedIds = JsonConvert.DeserializeObject<List<int>>(rotationState.LastSelectedSupplierIds) ?? new List<int>();
                    }
                    catch (JsonException)
                    {
                        await _logger.WarningAsync($"SupplierRotationService: Invalid JSON in rotation state for province {provinceId}, resetting");
                        lastSelectedIds = new List<int>();
                    }
                }

                // Apply rotation logic: prioritize suppliers not recently selected
                var supplierIds = suppliers.Select(s => s.Id).ToList();
                var notRecentlySelected = suppliers.Where(s => !lastSelectedIds.Contains(s.Id)).ToList();
                var recentlySelected = suppliers.Where(s => lastSelectedIds.Contains(s.Id)).OrderBy(s => lastSelectedIds.IndexOf(s.Id)).ToList();

                // Build selection pool: not recently selected first, then recently selected in order
                var selectionPool = new List<Customer>();
                selectionPool.AddRange(notRecentlySelected);
                selectionPool.AddRange(recentlySelected);

                // Select the requested number of suppliers
                var selectedSuppliers = selectionPool.Take(count).ToList();

                // Update rotation state
                var selectedIds = selectedSuppliers.Select(s => s.Id).ToList();
                await UpdateRotationStateAsync(provinceId, selectedIds);

                await _logger.InformationAsync($"SupplierRotationService: Applied rotation logic for province {provinceId}, selected {selectedSuppliers.Count} suppliers from pool of {suppliers.Count}");

                return selectedSuppliers;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SupplierRotationService: Error applying rotation logic for province {provinceId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Updates rotation state after supplier selection
        /// </summary>
        public virtual async Task UpdateRotationStateAsync(int provinceId, IList<int> selectedSupplierIds)
        {
            try
            {
                var rotationState = await GetOrCreateRotationStateAsync(provinceId);

                // Update rotation state
                rotationState.LastSelectedSupplierIds = JsonConvert.SerializeObject(selectedSupplierIds);
                rotationState.LastRotationDateUtc = DateTime.UtcNow;
                rotationState.RotationCount++;
                rotationState.UpdatedOnUtc = DateTime.UtcNow;

                await _supplierRotationStateRepository.UpdateAsync(rotationState);

                await _logger.InformationAsync($"SupplierRotationService: Updated rotation state for province {provinceId}, rotation count: {rotationState.RotationCount}");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SupplierRotationService: Error updating rotation state for province {provinceId}", ex);
                throw;
            }
        }

        /// <summary>
        /// Gets the current rotation state for a province
        /// </summary>
        public virtual async Task<SupplierRotationState> GetOrCreateRotationStateAsync(int provinceId)
        {
            try
            {
                var rotationState = await _supplierRotationStateRepository.Table
                    .FirstOrDefaultAsync(rs => rs.ProvinceId == provinceId);

                if (rotationState == null)
                {
                    rotationState = new SupplierRotationState
                    {
                        ProvinceId = provinceId,
                        LastSelectedSupplierIds = "[]",
                        LastRotationDateUtc = DateTime.UtcNow,
                        RotationCount = 0,
                        CreatedOnUtc = DateTime.UtcNow,
                        UpdatedOnUtc = DateTime.UtcNow
                    };

                    await _supplierRotationStateRepository.InsertAsync(rotationState);

                    await _logger.InformationAsync($"SupplierRotationService: Created new rotation state for province {provinceId}");
                }

                return rotationState;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"SupplierRotationService: Error getting/creating rotation state for province {provinceId}", ex);
                throw;
            }
        }

        ////csharp Plugins\Nop.Plugin.SITA.SupplierPortal\Services\SupplierRotationService.cs
        //public virtual async Task<int> GetEligibleSupplierCountAsync(int provinceId)
        //{
        //    try
        //    {
        //        // Get all suppliers in the province (already excludes inactive/deleted)
        //        var suppliers = await GetSuppliersInProvinceAsync(provinceId);

        //        // Exclude blacklisted/restricted/tender defaulters
        //        // You may need to adjust this logic based on your domain model
        //        var eligibleSuppliers = suppliers
        //            .Where(s => !s.Blacklisted && !s.Restricted && !s.TenderDefaulter)
        //            .ToList();

        //        await _logger.InformationAsync($"SupplierRotationService: Found {eligibleSuppliers.Count} eligible suppliers in province {provinceId}");

        //        return eligibleSuppliers.Count;
        //    }
        //    catch (Exception ex)
        //    {
        //        await _logger.ErrorAsync($"SupplierRotationService: Error getting eligible supplier count for province {provinceId}", ex);
        //        throw;
        //    }
        //}

        #endregion

        #region Utilities

        /// <summary>
        /// Determines the selection mode based on business rules and RFQ settings
        /// </summary>
        private SupplierSelectionMode DetermineSelectionMode(SitaRFQ rfq)
        {
            // Apply business rule: budget <= 1M = rotation, > 1M = all suppliers
            if (rfq.ApprovedBudget.HasValue && rfq.ApprovedBudget.Value > 1_000_000m)
                return SupplierSelectionMode.AllSuppliers;

            // If explicitly set by buyer, use that setting
            if (rfq.SupplierSelectionMode > 0)
                return (SupplierSelectionMode)rfq.SupplierSelectionMode;

            return SupplierSelectionMode.SupplierRotation;
        }

        /// <summary>
        /// Gets default rotation count based on supplier pool size
        /// </summary>
        private int GetDefaultRotationCount(int supplierPoolSize)
        {
            // Default rotation logic: select approximately 30-50% of available suppliers, minimum 3, maximum 10
            var defaultCount = Math.Max(3, Math.Min(10, supplierPoolSize / 2));
            return Math.Min(defaultCount, supplierPoolSize);
        }

        #endregion
    }
}