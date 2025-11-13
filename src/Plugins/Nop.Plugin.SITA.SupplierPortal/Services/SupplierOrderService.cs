using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Services.Orders;
using System.Threading.Tasks;
using System.Linq;

namespace Nop.Plugin.SITA.SupplierPortal.Services
{
    public class SupplierOrderService : ISupplierOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IOrderService _orderService;

        public SupplierOrderService(
            IRepository<Order> orderRepository,
            IOrderService orderService)
        {
            _orderRepository = orderRepository;
            _orderService = orderService;
        }

        public async Task<IPagedList<Order>> GetAllOrdersForSupplierAsync(int SupplierId = 0, int pageIndex = 0, int pageSize = 10)
        {
            var query = _orderRepository.Table;

            // For now, show all orders (later we'll filter by Supplier-relevant orders)
            query = query.Where(o => !o.Deleted);

            // Order by newest first
            query = query.OrderByDescending(o => o.CreatedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _orderService.GetOrderByIdAsync(orderId);
        }

        public async Task<bool> CanSupplierViewOrderAsync(int SupplierId, int orderId)
        {
            // For now, allow all Suppliers to view all orders
            // Later we'll implement proper access control
            var order = await GetOrderByIdAsync(orderId);
            return order != null && !order.Deleted;
        }
    }
}