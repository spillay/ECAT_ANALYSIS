using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Nop.Data;
using Nop.Services.Logging;
using Nop.Plugin.SITA.SupplierPortal.Domain;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Core.Domain.Customers;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{

    public class CustomDataService : ICustomDataService
    {
        private readonly ILogger _logger;
        private readonly IRepository<SitaRFQ> _sitaRfqRepository;
        private readonly IRepository<RFQNotification> _rfqNotificationRepository;
        private readonly IRepository<Customer> _customerRepository;

        public CustomDataService(
            ILogger logger,
            IRepository<SitaRFQ> sitaRfqRepository,
            IRepository<RFQNotification> rfqNotificationRepository,
            IRepository<Customer> customerRepository)
        {
            _logger = logger;
            _sitaRfqRepository = sitaRfqRepository;
            _rfqNotificationRepository = rfqNotificationRepository;
            _customerRepository = customerRepository;
        }

        public async Task<(string RfqNumber, string Title)> GetRfqDetailsAsync(int rfqId)
        {
            try
            {
                var rfq = await _sitaRfqRepository.GetByIdAsync(rfqId);

                if (rfq != null)
                {
                    await _logger.InformationAsync($"Found RFQ: {rfq.RfqNumber} - {rfq.Title}");
                    return (rfq.RfqNumber, rfq.Title);
                }
                else
                {
                    await _logger.WarningAsync($"RFQ ID {rfqId} not found in SitaRFQ table");
                    return ($"RFQ-{rfqId}", "Cancelled RFQ");
                }
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting RFQ details for ID {rfqId}: {ex.Message}");
                return ($"RFQ-{rfqId}", "Cancelled RFQ");
            }
        }

        public async Task<List<int>> GetSupplierIdsFromNotificationsAsync(int rfqId)
        {
            try
            {
                var supplierIds = await _rfqNotificationRepository.Table
                    .Where(n => n.RFQId == rfqId && n.SupplierId > 0)
                    .Select(n => n.SupplierId)
                    .Distinct()
                    .ToListAsync();

                await _logger.InformationAsync($"Found {supplierIds.Count} supplier IDs for RFQ {rfqId}");

                return supplierIds;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting supplier notifications for RFQ ID {rfqId}: {ex.Message}");
                return new List<int>();
            }
        }

        public async Task<List<Customer>> GetSuppliersWithEmailsAsync(List<int> supplierIds)
        {
            try
            {
                if (supplierIds == null || supplierIds.Count == 0)
                    return new List<Customer>();

                var suppliers = await _customerRepository.Table
                    .Where(c => supplierIds.Contains(c.Id) &&
                               !string.IsNullOrEmpty(c.Email) &&
                               !c.Deleted)
                    .ToListAsync();

                await _logger.InformationAsync($"Found {suppliers.Count} valid suppliers with emails");

                return suppliers;
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting suppliers: {ex.Message}");
                return new List<Customer>();
            }
        }

        public async Task<Customer> GetCustomerAsync(int customerId)
        {
            try
            {
                return await _customerRepository.GetByIdAsync(customerId);
            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Error getting customer {customerId}: {ex.Message}");
                return null;
            }
        }
    }
}