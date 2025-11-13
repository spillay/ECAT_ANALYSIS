using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nop.Core.Domain.Orders;
using Nop.Plugin.SITA.ECatalogue.Models;

namespace Nop.Plugin.SITA.ECatalogue.Services;
public interface ICheckOutService
{
    public  Task<IList<CheckoutAttribute>> GetAllCheckoutAttributesAsync();
    public Task<IList<CheckoutAttributeValue>> GetCheckoutAttributeByIdAsync(int attributeId);


    // Other checkout related methods can be added here
    public Task<RFQCartModel> PrepareRFQCartModelAsync();

}
