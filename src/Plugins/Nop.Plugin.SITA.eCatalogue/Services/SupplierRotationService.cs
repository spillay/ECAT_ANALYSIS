using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Orders;
using Nop.Core.Domain.Vendors;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Services.Attributes;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Vendors;

namespace Nop.Plugin.SITA.ECatalogue.Services
{
    public class SupplierRotationService : ISupplierRotationService
    {
        private readonly ICustomerService _customerService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly IRepository<AwardManagement> _awardManagementRepository;
        private readonly IRepository<RfqAwardNotification> _awardNotificationRepository;
        private readonly ICsdIntegrationService _csdIntegrationService;
        private readonly IVendorService _vendorService;
        protected readonly IAttributeService<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeService;
        protected readonly IAttributeParser<CheckoutAttribute, CheckoutAttributeValue> _checkoutAttributeParser;
        private readonly IStoreContext _storeContext;
        private readonly ILogger _logger;

        public SupplierRotationService(
            ICustomerService customerService,
            IStateProvinceService stateProvinceService,
            IRepository<GenericAttribute> genericAttributeRepository,
            IRepository<AwardManagement> awardManagementRepository,
            IRepository<RfqAwardNotification> awardNotificationRepository,
            ICsdIntegrationService csdIntegrationService,
            IVendorService vendorService,
            IAttributeService<CheckoutAttribute,CheckoutAttributeValue> checkoutAttributeService,
            IAttributeParser<CheckoutAttribute,CheckoutAttributeValue> checkoutAttributeParser,
            IStoreContext storeContext,
            ILogger logger)
        {
            _customerService = customerService;
            _stateProvinceService = stateProvinceService;
            _genericAttributeRepository = genericAttributeRepository;
            _awardManagementRepository = awardManagementRepository;
            _awardNotificationRepository = awardNotificationRepository;
            _csdIntegrationService = csdIntegrationService;
            _vendorService = vendorService;
            _logger = logger;
            _checkoutAttributeParser = checkoutAttributeParser;
            _checkoutAttributeService = checkoutAttributeService;
            _storeContext = storeContext;
        }

        public async Task<RotationResult> RotateSuppliersAsync(int provinceId, int requiredSuppliers, string rfqNumber = "RFQ-76")
        {
            var result = new RotationResult
            {
                RfqNumber = rfqNumber,
                ProvinceId = provinceId,
                RequestedCount = requiredSuppliers
            };

            try
            {
                await _logger.InformationAsync($"Starting supplier rotation for RFQ: {rfqNumber}, Province: {provinceId}, Required: {requiredSuppliers}");

                // Check if this RFQ already has awarded suppliers
                if (await HasRfqBeenProcessedAsync(rfqNumber))
                {
                    result.Success = false;
                    result.Message = $"RFQ {rfqNumber} has already been processed and awards allocated.";
                    await _logger.WarningAsync(result.Message);
                    return result;
                }

                // Get available suppliers with proper CSD validation
                var allAvailableSuppliers = await GetAvailableSuppliersForRotationAsync(provinceId);

                if (!allAvailableSuppliers.Any())
                {
                    result.Success = false;
                    result.Message = "No available suppliers found for rotation";
                    await _logger.WarningAsync(result.Message);
                    return result;
                }

                result.TotalAvailable = allAvailableSuppliers.Count;
                result.TotalEligible = allAvailableSuppliers.Count;

                // Fair rotation logic: prioritize suppliers with fewer awards and older last award dates
                var rotationCandidates = allAvailableSuppliers
                    .Where(s => s.IsEligible) // Only eligible suppliers
                    .OrderBy(s => s.AwardCount)         // Lowest award count first
                    .ThenBy(s => s.LastAwardDate)       // Then oldest award date
                    .ThenBy(s => s.Customer.CreatedOnUtc) // Then by registration date
                    .ToList();

                var selectedSuppliers = rotationCandidates
                    .Take(requiredSuppliers)
                    .ToList();

                result.TotalSelected = selectedSuppliers.Count;

                if (selectedSuppliers.Count < requiredSuppliers)
                {
                    result.Success = false;
                    result.Message = $"Only {selectedSuppliers.Count} eligible suppliers available, but {requiredSuppliers} required";
                    await _logger.WarningAsync(result.Message);
                    return result;
                }

                // Create award records for each selected supplier
                foreach (var supplier in selectedSuppliers)
                {
                    await CreateAwardRecordAsync(supplier.Customer.Id, rfqNumber);
                    await CreateAwardNotificationAsync(supplier.Customer.Id, rfqNumber);

                    // Calculate updated award count for the summary
                    var updatedAwardCount = await GetSupplierAwardCountAsync(supplier.Customer.Id);

                    result.SelectedSuppliers.Add(new SupplierSummary
                    {
                        CustomerId = supplier.Customer.Id,
                        VendorId = supplier.VendorId,
                        MaaaNumber = supplier.MaaaNumber,
                        LegalName = supplier.LegalName,
                        Province = supplier.Province,
                        AwardCount = updatedAwardCount,
                        IsAvailable = true,
                        IsTaxCompliant = supplier.IsTaxCompliant,
                        HasValidBEE = supplier.HasValidBEE,
                        IsActive = supplier.IsActive
                    });
                }

                result.Success = true;
                result.Message = $"Successfully selected {selectedSuppliers.Count} suppliers for rotation using fair selection";

                await _logger.InformationAsync($"Rotation completed: {result.Message}");
                await _logger.InformationAsync($"Rotation details - Requested: {requiredSuppliers}, Selected: {selectedSuppliers.Count}, Total Available: {allAvailableSuppliers.Count}");

                return result;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Message = $"Error during supplier rotation: {ex.Message}";
                await _logger.ErrorAsync($"Supplier rotation failed for RFQ: {rfqNumber}", ex);
                return result;
            }
        }

        public async Task<bool> HasRfqBeenProcessedAsync(string rfqNumber)
        {
            var existingAwards = await GetAwardsForRfqAsync(rfqNumber);
            return existingAwards.Any();
        }

        public async Task<SupplierRotationStats> GetSupplierRotationStatsAsync(int provinceId)
        {
            var stats = new SupplierRotationStats { ProvinceId = provinceId };

            try
            {
                // Get total suppliers in province
                var totalSuppliers = await GetTotalSuppliersByProvinceAsync(provinceId);
                stats.TotalSuppliers = totalSuppliers;

                // Get eligible suppliers with CSD validation
                var eligibleSuppliers = await GetEligibleSuppliersByProvinceAsync(provinceId);
                stats.EligibleSuppliers = eligibleSuppliers.Count;

                // Get available suppliers count
                var availableSuppliers = await GetAvailableSuppliersCountAsync(provinceId);
                stats.AvailableSuppliers = availableSuppliers;

                // Get previously awarded count
                stats.PreviouslyAwarded = await GetPreviouslyAwardedSuppliersCountAsync(provinceId);

                await _logger.InformationAsync($"Rotation stats for province {provinceId}: Total={totalSuppliers}, Eligible={stats.EligibleSuppliers}, Available={availableSuppliers}, Awarded={stats.PreviouslyAwarded}");

                return stats;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting rotation stats for province {provinceId}", ex);
                return stats;
            }
        }

        public async Task<List<SupplierRotationInfo>> GetAvailableSuppliersForRotationAsync(int provinceId)
        {
            var results = new List<SupplierRotationInfo>();

            try
            {
                // Get suppliers with MAAA numbers
                var suppliers = await GetAllSuppliersWithMaaaAsync();

                foreach (var supplier in suppliers)
                {
                    // Get CSD evaluation for each supplier
                    var evaluation = await GetSupplierEvaluationFromApiAsync(supplier.MaaaNumber);

                    if (evaluation != null && IsSupplierEligibleForRequestedProvince(evaluation, provinceId))
                    {
                        var awardCount = await GetSupplierAwardCountAsync(supplier.CustomerId);
                        var lastAwardDate = await GetLastAwardDateAsync(supplier.CustomerId);

                        results.Add(new SupplierRotationInfo
                        {
                            Customer = await _customerService.GetCustomerByIdAsync(supplier.CustomerId),
                            VendorId = supplier.VendorId,
                            MaaaNumber = supplier.MaaaNumber,
                            LegalName = evaluation.LegalName,
                            Province = evaluation.Province,
                            AwardCount = awardCount,
                            LastAwardDate = lastAwardDate ?? DateTime.MinValue,
                            IsEligible = true,
                            IsAvailable = true,
                            IsTaxCompliant = evaluation.IsTaxCompliant,
                            HasValidBEE = evaluation.HasValidBEECertificate,
                            IsActive = evaluation.IsActive
                        });
                    }
                }

                await _logger.InformationAsync($"Found {results.Count} available and eligible suppliers for rotation in province {provinceId}");

                return results;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting available suppliers for rotation in province {provinceId}", ex);
                return results;
            }
        }

        public async Task<int> GetAvailableSuppliersCountAsync(int provinceId)
        {
            try
            {
                var availableSuppliers = await GetAvailableSuppliersForRotationAsync(provinceId);
                return availableSuppliers.Count;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting available suppliers count for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<List<SupplierSummary>> GetEligibleSuppliersByProvinceAsync(int provinceId)
        {
            var results = new List<SupplierSummary>();

            try
            {
                var suppliers = await GetAllSuppliersWithMaaaAsync();

                foreach (var supplier in suppliers)
                {
                    var evaluation = await GetSupplierEvaluationFromApiAsync(supplier.MaaaNumber);
                    if (evaluation != null && IsSupplierEligibleForRequestedProvince(evaluation, provinceId))
                    {
                        var awardCount = await GetSupplierAwardCountAsync(supplier.CustomerId);

                        results.Add(new SupplierSummary
                        {
                            CustomerId = supplier.CustomerId,
                            VendorId = supplier.VendorId,
                            MaaaNumber = supplier.MaaaNumber,
                            LegalName = evaluation.LegalName,
                            Province = evaluation.Province,
                            IsTaxCompliant = evaluation.IsTaxCompliant,
                            HasValidBEE = evaluation.HasValidBEECertificate,
                            IsActive = evaluation.IsActive,
                            AwardCount = awardCount,
                            IsAvailable = true
                        });
                    }
                }

                await _logger.InformationAsync($"Found {results.Count} eligible suppliers for province {provinceId}");
                return results;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting eligible suppliers list for province {provinceId}", ex);
                return results;
            }
        }

        public async Task<int> GetTotalEligibleSuppliersByProvinceAsync(int provinceId)
        {
            try
            {
                var suppliers = await GetAllSuppliersWithMaaaAsync();
                if (!suppliers.Any())
                    return 0;

                var eligibleCount = 0;
                foreach (var supplier in suppliers)
                {
                    if (await IsSupplierEligibleForRequestedProvinceAsync(supplier.MaaaNumber, provinceId))
                        eligibleCount++;
                }

                await _logger.InformationAsync($"Found {eligibleCount} eligible suppliers for province {provinceId}");
                return eligibleCount;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting eligible suppliers for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<int> GetPreviouslyAwardedSuppliersCountAsync(int provinceId)
        {
            try
            {
                var suppliers = await GetAllSuppliersWithMaaaAsync();
                var awardedCount = 0;

                foreach (var supplier in suppliers)
                {
                    var awardCount = await GetSupplierAwardCountAsync(supplier.CustomerId);
                    if (awardCount > 0)
                        awardedCount++;
                }

                return awardedCount;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting awarded suppliers count for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<bool> IsSupplierEligibleAsync(string maaaNumber, int provinceId)
        {
            try
            {
                var evaluation = await GetSupplierEvaluationFromApiAsync(maaaNumber);
                return evaluation != null && IsSupplierEligibleForRequestedProvince(evaluation, provinceId);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking eligibility for {maaaNumber}", ex);
                return false;
            }
        }

        public async Task<List<SupplierRotationInfo>> GetEligibleSuppliersForRotationAsync(int provinceId)
        {
            return await GetAvailableSuppliersForRotationAsync(provinceId);
        }

        public async Task<int> GetEligibleSuppliersCountAsync(int provinceId)
        {
            return await GetAvailableSuppliersCountAsync(provinceId);
        }

        #region Private Methods

        private async Task<CsdSupplierEvaluationResult> GetSupplierEvaluationFromApiAsync(string maaaNumber)
        {
            try
            {
                return await _csdIntegrationService.GetSupplierEvaluationDetailsAsync(maaaNumber);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error calling CSD service for {maaaNumber}", ex);
                return null;
            }
        }

        private async Task<List<SupplierData>> GetAllSuppliersWithMaaaAsync()
        {
            var supplierRole = await _customerService.GetCustomerRoleBySystemNameAsync("Suppliers");
            if (supplierRole == null)
                return new List<SupplierData>();

            var suppliers = (await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { supplierRole.Id })).ToList();

            if (!suppliers.Any())
                return new List<SupplierData>();

            var customerIds = suppliers.Select(s => s.Id).ToList();
            var maaaAttributes = await _genericAttributeRepository.GetAllAsync(query =>
                query.Where(ga => ga.KeyGroup == "Supplier" &&
                       ga.Key == "MaaaNumber" &&
                       !string.IsNullOrEmpty(ga.Value) &&
                       customerIds.Contains(ga.EntityId)));

            var result = new List<SupplierData>();
            foreach (var attr in maaaAttributes)
            {
                var customer = suppliers.FirstOrDefault(s => s.Id == attr.EntityId);
                if (customer != null)
                {
                    var vendor = await _vendorService.GetVendorByIdAsync(customer.VendorId);

                    result.Add(new SupplierData
                    {
                        CustomerId = customer.Id,
                        VendorId = customer.VendorId,
                        MaaaNumber = attr.Value,
                        Customer = customer,
                        Vendor = vendor
                    });
                }
            }

            return result;
        }

        private async Task<int> GetTotalSuppliersByProvinceAsync(int provinceId)
        {
            var supplierRole = await _customerService.GetCustomerRoleBySystemNameAsync("Suppliers");
            if (supplierRole == null)
                return 0;

            var suppliers = await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { supplierRole.Id });
            return suppliers.Count();
        }

        private async Task<bool> IsSupplierEligibleForRequestedProvinceAsync(string maaaNumber, int provinceId)
        {
            try
            {
                var evaluation = await GetSupplierEvaluationFromApiAsync(maaaNumber);
                return evaluation != null && IsSupplierEligibleForRequestedProvince(evaluation, provinceId);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking eligibility for {maaaNumber}", ex);
                return false;
            }
        }

        private bool IsSupplierEligibleForRequestedProvince(CsdSupplierEvaluationResult evaluation, int provinceId)
        {
            if (evaluation == null)
                return false;

            var requestedProvinceName = GetProvinceNameById(provinceId).Result;

            var provinceMatch = !string.IsNullOrEmpty(requestedProvinceName) &&
                               evaluation.Province?.Equals(requestedProvinceName, StringComparison.OrdinalIgnoreCase) == true;

            // Log evaluation details for debugging
            _logger.InformationAsync($"{evaluation.SupplierNumber} - Province: {evaluation.Province}, Registered: {evaluation.IsRegistered}, Active: {evaluation.IsActive}, TaxCompliant: {evaluation.IsTaxCompliant}");

            return evaluation.IsRegistered &&
                   evaluation.IsActive &&
                   evaluation.IsTaxCompliant &&
                   provinceMatch &&
                   !evaluation.IsRestricted &&
                   !evaluation.IsBlacklisted &&
                   !evaluation.IsTenderDefaulter &&
                   (!evaluation.TaxClearanceExpiryDate.HasValue || evaluation.TaxClearanceExpiryDate > DateTime.Now);
        }

        private async Task<string> GetProvinceNameById(int provinceId)
        {
            //var attributesXml = string.Empty;
            //var excludeShippableAttributes = true;
            var store = await _storeContext.GetCurrentStoreAsync();
            var checkoutAttributes =  await _checkoutAttributeService.GetAllAttributesAsync();

            foreach (var attribute in checkoutAttributes)
            { 
                Console.WriteLine(attribute.Name);
                if (attribute.Name == "Supplier Province")
                {
                    var attValues = await _checkoutAttributeService.GetAttributeValuesAsync(attribute.Id);
                    foreach (var attValue in attValues)
                    {
                        if (attValue.Id == provinceId)
                        {
                            return attValue.Name;
                        }
                    }
                }
            }
            return "UnknownProvince";
            //var provinces = new Dictionary<int, string>
            //{
            //    {13, "Eastern Cape"}, {14, "Free State"}, {3, "Gauteng"}, {21, "KwaZulu-Natal"},
            //    {22, "Limpopo"}, {4, "Mpumalanga"}, {23, "Northern Cape"}, {24, "North West"}, {25, "Western Cape"}
            //};
            //return provinces.GetValueOrDefault(provinceId);
        }

        private async Task CreateAwardRecordAsync(int customerId, string rfqNumber)
        {
            try
            {
                var awardRecord = new AwardManagement
                {
                    EntityId = customerId,
                    RfqNumber = rfqNumber,
                    AwardCount = 1,
                    AwardDate = DateTime.UtcNow,
                    CreatedOnUtc = DateTime.UtcNow,
                    Deleted = false
                };

                await _awardManagementRepository.InsertAsync(awardRecord);
                await _logger.InformationAsync($"Created award record for customer {customerId}, RFQ: {rfqNumber}");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error creating award record for customer {customerId}", ex);
                throw;
            }
        }

        private async Task CreateAwardNotificationAsync(int customerId, string rfqNumber)
        {
            try
            {
                var notification = new RfqAwardNotification
                {
                    EntityId = customerId,
                    RfqNumber = rfqNumber,
                    NotificationType = "Award",
                    InvitationDateSent = DateTime.UtcNow,
                    CreatedOnDateTime = DateTime.UtcNow,
                    Deleted = false
                };

                await _awardNotificationRepository.InsertAsync(notification);
                await _logger.InformationAsync($"Created award notification for customer {customerId}, RFQ: {rfqNumber}");
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error creating award notification for customer {customerId}", ex);
                throw;
            }
        }

        private async Task<List<AwardManagement>> GetAwardsForRfqAsync(string rfqNumber)
        {
            return (await _awardManagementRepository.GetAllAsync(query =>
                query.Where(am => am.RfqNumber == rfqNumber && !am.Deleted)))
                .ToList();
        }

        private async Task<int> GetSupplierAwardCountAsync(int customerId)
        {
            try
            {
                var awardRecords = await _awardManagementRepository.GetAllAsync(query =>
                    query.Where(am => am.EntityId == customerId && !am.Deleted));

                return awardRecords.Count();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting award count for customer {customerId}", ex);
                return 0;
            }
        }

        private async Task<DateTime?> GetLastAwardDateAsync(int customerId)
        {
            try
            {
                var lastAward = (await _awardManagementRepository.GetAllAsync(query =>
                    query.Where(am => am.EntityId == customerId && !am.Deleted)
                    .OrderByDescending(am => am.AwardDate)))
                    .FirstOrDefault();

                return lastAward?.AwardDate;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting last award date for customer {customerId}", ex);
                return null;
            }
        }

        #endregion
    }
}