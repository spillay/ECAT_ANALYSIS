using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using static Nop.Web.Models.ShoppingCart.ShoppingCartModel;


namespace Nop.Plugin.SITA.ECatalogue.Models;
public class Event
{
    public string Data { get; set; }
    public string Type { get; set; }
    public string Admin { get; set; }
    public string AttributeDBName { get; set; }
    public IList<CheckoutAttributeValueModel> AttributeValues { get; set; }
    public CheckoutAttributeModel Attribute { get; set; }
}
