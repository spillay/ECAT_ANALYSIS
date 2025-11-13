using System.Collections.Generic;

namespace Nop.Plugin.SITA.ProductCascade.Models
{
	public record ProductCascadeModel
	{
		public IList<string> Item { get; set; } = new List<string>();
		public IList<string> Brand { get; set; } = new List<string>();
		public IList<string> Product { get; set; } = new List<string>();

		public int SelectedProductId { get; set; }
	}

	public record ProductPictureModel
	{
		// The small image (e.g., 100px) used for thumbnails
		public string ThumbUrl { get; set; }

		// The medium image (e.g., 550px) used for the main product image
		public string DefaultUrl { get; set; }

		// The full-size (original) image, often used for zoom/lightbox
		public string FullUrl { get; set; }

		// Optional: If you want to track which product or picture ID it came from
		public int PictureId { get; set; }

		// Optional: Display order if you want to sort by image priority
		public int DisplayOrder { get; set; }
	}
}
