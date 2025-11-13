using Nop.Core;
using Nop.Core.Domain.Orders;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    public interface ISupplierOrderService
    {
        Task<IPagedList<Order>> GetAllOrdersForSupplierAsync(int SupplierId = 0, int pageIndex = 0, int pageSize = 10);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task<bool> CanSupplierViewOrderAsync(int SupplierId, int orderId);
    }
}