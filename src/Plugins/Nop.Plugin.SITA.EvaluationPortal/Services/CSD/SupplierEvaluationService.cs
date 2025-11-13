using Nop.Core.Domain.Common;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Vendors;
using Nop.Data;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.EvaluationPortal.Services.CSD;
using Nop.Services.Customers;
using Nop.Services.Directory;
using Nop.Services.Logging;
using Nop.Services.Vendors;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class SupplierEvaluationService : ISupplierEvaluationService
    {
        private readonly ICustomerService _customerService;
        private readonly IStateProvinceService _stateProvinceService;
        private readonly IRepository<GenericAttribute> _genericAttributeRepository;
        private readonly ILogger _logger;
        private readonly ICsdIntegrationService _csdIntegrationService;
        private readonly IVendorService _vendorService;

        public SupplierEvaluationService(
            ICustomerService customerService,
            IStateProvinceService stateProvinceService,
            IRepository<GenericAttribute> genericAttributeRepository,
            ILogger logger,
            ICsdIntegrationService csdIntegrationService,
            IVendorService vendorService)
        {
            _customerService = customerService;
            _stateProvinceService = stateProvinceService;
            _genericAttributeRepository = genericAttributeRepository;
            _logger = logger;
            _csdIntegrationService = csdIntegrationService;
            _vendorService = vendorService;
        }

        public async Task<int> GetTotalEligibleSuppliersByProvinceAsync(int provinceId)
        {
            try
            {
                var suppliers = await GetSuppliersWithMaaaInProvinceAsync(provinceId);
                if (!suppliers.Any())
                    return 0;

                var eligibleCount = 0;
                foreach (var supplier in suppliers)
                {
                    if (await IsSupplierEligibleAsync(supplier.MaaaNumber, provinceId))
                        eligibleCount++;
                }

                await _logger.InformationAsync($"Found {eligibleCount} eligible suppliers in province {provinceId}");
                return eligibleCount;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting eligible suppliers for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<List<SupplierSummary>> GetEligibleSuppliersByProvinceAsync(int provinceId)
        {
            var results = new List<SupplierSummary>();

            try
            {
                var suppliers = await GetSuppliersWithMaaaInProvinceAsync(provinceId);

                foreach (var supplier in suppliers)
                {
                    var evaluation = await GetSupplierEvaluationFromApiAsync(supplier.MaaaNumber);
                    if (evaluation != null && IsSupplierEligible(evaluation, provinceId))
                    {
                        results.Add(new SupplierSummary
                        {
                            CustomerId = supplier.CustomerId,
                            VendorId = supplier.VendorId,
                            MaaaNumber = supplier.MaaaNumber,
                            LegalName = evaluation.LegalName,
                            Province = evaluation.Province,
                            IsTaxCompliant = evaluation.IsTaxCompliant,
                            HasValidBEE = evaluation.HasValidBEECertificate,
                            IsActive = evaluation.IsActive
                        });
                    }
                }

                return results;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting eligible suppliers list for province {provinceId}", ex);
                return results;
            }
        }

        public async Task<SupplierEvaluationResult> GetSupplierEvaluationDetailsAsync(string maaaNumber)
        {
            var result = new SupplierEvaluationResult();

            try
            {
                var supplierData = await GetSupplierByMaaaNumberAsync(maaaNumber);
                if (supplierData == null)
                {
                    result.Reason = "Supplier not found";
                    return result;
                }

                result.Customer = supplierData.Customer;
                result.Vendor = supplierData.Vendor;

                var csdEvaluation = await GetSupplierEvaluationFromApiAsync(maaaNumber);
                if (csdEvaluation == null)
                {
                    result.Reason = "CSD evaluation failed";
                    return result;
                }

                result.CsDetails = csdEvaluation;
                result.IsEligible = IsSupplierEligible(csdEvaluation, supplierData.Customer.StateProvinceId);
                result.Reason = result.IsEligible ? "Eligible" : GetIneligibilityReason(csdEvaluation);

                return result;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error evaluating supplier {maaaNumber}", ex);
                result.Reason = "Evaluation error";
                return result;
            }
        }

        public async Task<bool> IsSupplierEligibleAsync(string maaaNumber, int provinceId)
        {
            try
            {
                var evaluation = await GetSupplierEvaluationFromApiAsync(maaaNumber);
                return evaluation != null && IsSupplierEligible(evaluation, provinceId);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error checking eligibility for {maaaNumber}", ex);
                return false;
            }
        }

        public async Task<int> GetPreviouslyAwardedSuppliersCountAsync(int provinceId)
        {
            try
            {
                var suppliers = await GetSuppliersInProvinceAsync(provinceId);
                return suppliers.Count(s => s.AwardCount > 0);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting awarded suppliers count for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<List<Customer>> GetPrioritizedSuppliersByAwardsAsync(int provinceId = 0, int take = 0)
        {
            try
            {
                var suppliers = await GetSuppliersInProvinceAsync(provinceId);
                var prioritized = suppliers
                    .Where(s => s.AwardCount > 0)
                    .OrderByDescending(s => s.IsPreferredSupplier)
                    .ThenByDescending(s => s.PerformanceRating)
                    .ThenByDescending(s => s.LastAwardDateUtc ?? DateTime.MinValue)
                    .ToList();

                return take > 0 ? prioritized.Take(take).ToList() : prioritized;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting prioritized suppliers for province {provinceId}", ex);
                return new List<Customer>();
            }
        }

        public async Task<List<Customer>> GetSuppliersForRotationAsync(int provinceId, int count)
        {
            try
            {
                var prioritized = await GetPrioritizedSuppliersByAwardsAsync(provinceId);
                var awardedSuppliers = prioritized.Take(count / 2).ToList();
                var remainingCount = count - awardedSuppliers.Count;

                if (remainingCount <= 0)
                    return awardedSuppliers;

                var allSuppliers = await GetSuppliersInProvinceAsync(provinceId);
                var newSuppliers = allSuppliers
                    .Where(s => s.AwardCount == 0)
                    .Take(remainingCount)
                    .ToList();

                return awardedSuppliers.Concat(newSuppliers).ToList();
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting suppliers for rotation in province {provinceId}", ex);
                return new List<Customer>();
            }
        }

        public async Task<int> GetSuppliersWithMaaaCountAsync(int provinceId)
        {
            try
            {
                var suppliers = await GetSuppliersWithMaaaInProvinceAsync(provinceId);
                return suppliers.Count;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting suppliers with MAAA count for province {provinceId}", ex);
                return 0;
            }
        }

        public async Task<List<SupplierData>> GetSuppliersWithMaaaInProvinceAsync(int provinceId)
        {
            var suppliers = await GetSuppliersInProvinceAsync(provinceId);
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

        private async Task<List<Customer>> GetSuppliersInProvinceAsync(int provinceId)
        {
            var supplierRole = await _customerService.GetCustomerRoleBySystemNameAsync("Suppliers");
            if (supplierRole == null)
                return new List<Customer>();

            var suppliers = (await _customerService.GetAllCustomersAsync(customerRoleIds: new[] { supplierRole.Id })).ToList();

            if (provinceId <= 0)
                return suppliers;

            var provinceName = GetProvinceNameById(provinceId);
            var stateProvinces = await _stateProvinceService.GetStateProvincesAsync();

            return suppliers
                .Where(s => s.StateProvinceId > 0)
                .Where(s =>
                {
                    var supplierProvince = stateProvinces.FirstOrDefault(sp => sp.Id == s.StateProvinceId);
                    return supplierProvince?.Name.Equals(provinceName, StringComparison.OrdinalIgnoreCase) == true;
                })
                .ToList();
        }

        private async Task<SupplierData> GetSupplierByMaaaNumberAsync(string maaaNumber)
        {
            var maaaAttributes = await _genericAttributeRepository.GetAllAsync(query =>
                query.Where(ga => ga.KeyGroup == "Supplier" &&
                       ga.Key == "MaaaNumber" &&
                       ga.Value == maaaNumber));

            var maaaAttribute = maaaAttributes.FirstOrDefault();
            if (maaaAttribute == null)
                return null;

            var customer = await _customerService.GetCustomerByIdAsync(maaaAttribute.EntityId);
            if (customer == null)
                return null;

            var vendor = await _vendorService.GetVendorByIdAsync(customer.VendorId);

            return new SupplierData
            {
                CustomerId = customer.Id,
                VendorId = customer.VendorId,
                MaaaNumber = maaaNumber,
                Customer = customer,
                Vendor = vendor
            };
        }

        private bool IsSupplierEligible(CsdSupplierEvaluationResult evaluation, int provinceId)
        {
            if (evaluation == null)
                return false;

            var provinceName = GetProvinceNameById(provinceId);
            var provinceMatch = string.IsNullOrEmpty(provinceName) ||
                               evaluation.Province?.Equals(provinceName, StringComparison.OrdinalIgnoreCase) == true;

            return evaluation.IsRegistered &&
                   evaluation.IsActive &&
                   evaluation.IsTaxCompliant &&
                   provinceMatch &&
                   !evaluation.IsRestricted &&
                   !evaluation.IsBlacklisted &&
                   !evaluation.IsTenderDefaulter &&
                   (!evaluation.TaxClearanceExpiryDate.HasValue || evaluation.TaxClearanceExpiryDate > DateTime.Now);
        }

        private string GetIneligibilityReason(CsdSupplierEvaluationResult evaluation)
        {
            if (!evaluation.IsRegistered)
                return "Not registered";
            if (!evaluation.IsActive)
                return "Inactive";
            if (!evaluation.IsTaxCompliant)
                return "Tax non-compliant";
            if (evaluation.IsRestricted)
                return "Restricted";
            if (evaluation.IsBlacklisted)
                return "Blacklisted";
            if (evaluation.IsTenderDefaulter)
                return "Tender defaulter";
            return "Not eligible";
        }

        private string GetProvinceNameById(int provinceId)
        {
            var provinces = new Dictionary<int, string>
            {
                {1, "Eastern Cape"}, {2, "Free State"}, {3, "Gauteng"}, {4, "KwaZulu-Natal"},
                {5, "Limpopo"}, {6, "Mpumalanga"}, {7, "Northern Cape"}, {8, "North West"}, {9, "Western Cape"}
            };
            return provinces.GetValueOrDefault(provinceId);
        }

        #endregion
    }
}