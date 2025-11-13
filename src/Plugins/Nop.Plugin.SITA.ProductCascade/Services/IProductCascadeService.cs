using Nop.Data;
using Nop.Plugin.SITA.ProductCascade.Domain;
using Nop.Plugin.SITA.ProductCascade.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.ProductCascade.Services
{
	public interface IProductCascadeService
	{
		IList<string> GetItems();
		IList<string> GetBrandsByItem(string item);
		IList<string> GetProductsByItemAndBrand(string item, string brand);

		IList<SitaCertifiedProduct> GetAllProducts();

		IList<string> GetBrandsByItemName(string itemName);

		ProductCascadeModel PrepareModel();

		IList<string> GetProductsByItemNameAndBrand(string itemName, string brand);

		Task<IEnumerable<ProductPictureModel>> GetPicturesByCascadeAsync(string item, string brand, string product);


	}
}
