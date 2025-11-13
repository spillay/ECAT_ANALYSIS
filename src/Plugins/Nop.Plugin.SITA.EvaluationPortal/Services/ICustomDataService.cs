using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Customers;
using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Services;
public interface ICustomDataService
{
    Task<(string RfqNumber, string Title)> GetRfqDetailsAsync(int rfqId);
    Task<List<int>> GetSupplierIdsFromNotificationsAsync(int rfqId);
    Task<List<Customer>> GetSuppliersWithEmailsAsync(List<int> supplierIds);
    Task<Customer> GetCustomerAsync(int customerId);
}
