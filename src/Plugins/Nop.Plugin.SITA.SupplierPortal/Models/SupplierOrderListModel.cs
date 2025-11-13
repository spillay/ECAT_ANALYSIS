using Nop.Web.Framework.Models;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Models
{
    public record SupplierOrderListModel : BaseNopModel
    {
        public SupplierOrderListModel()
        {
            Orders = new List<SupplierOrderModel>();
        }

        public IList<SupplierOrderModel> Orders { get; set; }
        public int TotalOrders { get; set; }
    }

    public record SupplierOrderModel : BaseNopModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string OrderStatus { get; set; }
        public string OrderTotal { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedOnString { get; set; }
        public int TotalItems { get; set; }
        public bool IsRfq { get; set; }
        public string ViewOrderUrl { get; set; }
    }
}