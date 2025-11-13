using Microsoft.EntityFrameworkCore;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Media;
using Nop.Data;
using Nop.Plugin.SITA.ProductCascade.Domain;
using Nop.Plugin.SITA.ProductCascade.Models;
using Nop.Services.Media;
using System.Collections.Generic;
using System.Linq;

namespace Nop.Plugin.SITA.ProductCascade.Services
{
	public class ProductCascadeService : IProductCascadeService
	{
		private readonly IRepository<SitaCertifiedProduct> _repository;
		private readonly IRepository<ProductPicture> _productPictureRepository;
		private readonly IRepository<Picture> _pictureRepository;
		private readonly IPictureService _pictureService;

		public ProductCascadeService(
			IRepository<SitaCertifiedProduct> repository,
			IRepository<ProductPicture> productPictureRepository,
			IRepository<Picture> pictureRepository,
			IPictureService pictureService

			)
		{
			_repository = repository;
			_productPictureRepository = productPictureRepository;
			_pictureRepository = pictureRepository;
			_pictureService = pictureService;
		}

		public ProductCascadeModel PrepareModel()
		{
			var allProducts = _repository.Table.ToList();

			return new ProductCascadeModel
			{
				Item = allProducts.Select(p => p.Item).Distinct().OrderBy(i => i).ToList(),
				Brand = allProducts.Select(p => p.Brand).Distinct().OrderBy(b => b).ToList(),
				Product = allProducts.Select(p => p.Product).Distinct().OrderBy(p => p).ToList()
			};
		}

		public IList<string> GetItems()
		{
			return _repository.Table
				.Select(x => x.Item)
				.Distinct()
				.OrderBy(x => x)
				.ToList();
		}

		public IList<string> GetBrandsByItem(string item)
		{
			return _repository.Table
				.Where(x => x.Item == item)
				.Select(x => x.Brand)
				.Distinct()
				.OrderBy(x => x)
				.ToList();
		}

		public IList<string> GetProductsByItemAndBrand(string item, string brand)
		{
			return _repository.Table
				.Where(x => x.Item == item && x.Brand == brand)
				.Select(x => x.Product)
				.Distinct()
				.OrderBy(x => x)
				.ToList();
		}

		public IList<SitaCertifiedProduct> GetAllProducts()
		{
			return _repository.Table.ToList();
		}

		public IList<string> GetBrandsByItemName(string itemName)
		{
			return _repository.Table
				.Where(x => x.Item.ToLower() == itemName.ToLower())
				.Select(x => x.Brand)
				.Distinct()
				.OrderBy(x => x)
				.ToList();
		}

		public IList<string> GetProductsByItemNameAndBrand(string itemName, string brand)
		{
			return _repository.Table
				.Where(x => x.Item.ToLower() == itemName.ToLower() && x.Brand.ToLower() == brand.ToLower())
				.Select(x => x.Product)
				.Distinct()
				.OrderBy(x => x)
				.ToList();
		}

		public async Task<IEnumerable<ProductPictureModel>> GetPicturesByCascadeAsync(string item, string brand, string product)
		{
			item = item?.Trim();
			brand = brand?.Trim();
			product = product?.Trim();

			// 1️⃣ Fetch product records
			var query = _repository.Table.AsQueryable()
				.Where(x => x.Item.Trim() == item && x.Brand.Trim() == brand);

			if (!string.IsNullOrWhiteSpace(product) && product != "Any")
			{
				query = query.Where(x => x.Product.Trim() == product);
			}

			var productRecords = await query.ToListAsync();

			if (!productRecords.Any())
				return Enumerable.Empty<ProductPictureModel>();

			var pictures = new List<ProductPictureModel>();

			foreach (var productRecord in productRecords)
			{
				if (string.IsNullOrWhiteSpace(productRecord.Cert_No))
					continue;

				if (!int.TryParse(productRecord.Cert_No, out var certNo))
					continue;

				var picture = await _pictureRepository.Table
					.FirstOrDefaultAsync(p => p.SeoFilename == certNo + ".jpg");

				if (picture == null)
					continue;

				var thumbUrl = await _pictureService.GetPictureUrlAsync(picture.Id, 100);
				var defaultUrl = await _pictureService.GetPictureUrlAsync(picture.Id, 550);
				var fullUrl = await _pictureService.GetDefaultPictureUrlAsync(picture.Id, 0);

				pictures.Add(new ProductPictureModel
				{
					PictureId = picture.Id,
					DisplayOrder = 0,
					ThumbUrl = thumbUrl,
					DefaultUrl = defaultUrl,
					FullUrl = fullUrl
				});
			}

			return pictures;
		}
	}
}
