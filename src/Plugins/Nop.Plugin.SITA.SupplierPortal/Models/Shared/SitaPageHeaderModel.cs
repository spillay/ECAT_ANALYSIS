using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.SupplierPortal.Models.Shared
{
    /// <summary>
    /// Represents a shared SITA page header component model
    /// </summary>
    public partial record SitaPageHeaderModel : BaseNopModel
    {
        public SitaPageHeaderModel()
        {
            ShowBreadcrumb = true;
        }

        /// <summary>
        /// Gets or sets the page title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the page description/subtitle
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb model
        /// </summary>
        public SitaBreadcrumbModel Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets whether to show the breadcrumb navigation
        /// </summary>
        public bool ShowBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets an optional icon for the page header
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets the page title CSS class (for custom styling)
        /// </summary>
        public string TitleCssClass { get; set; } = "page-title";

        /// <summary>
        /// Gets or sets the page description CSS class (for custom styling)
        /// </summary>
        public string DescriptionCssClass { get; set; } = "page-description";

        /// <summary>
        /// Gets or sets the header container CSS class (for custom styling)
        /// </summary>
        public string ContainerCssClass { get; set; } = "page-header";

        /// <summary>
        /// Creates a simple page header with title and description
        /// </summary>
        /// <param name="title">The page title</param>
        /// <param name="description">The page description</param>
        /// <param name="icon">Optional icon</param>
        /// <returns>A configured page header model</returns>
        public static SitaPageHeaderModel Create(string title, string description = null, string icon = null)
        {
            return new SitaPageHeaderModel
            {
                Title = title,
                Description = description,
                Icon = icon,
                ShowBreadcrumb = false // No breadcrumb for simple headers
            };
        }

        /// <summary>
        /// Creates a page header with breadcrumb navigation
        /// </summary>
        /// <param name="title">The page title</param>
        /// <param name="description">The page description</param>
        /// <param name="breadcrumb">The breadcrumb model</param>
        /// <param name="icon">Optional icon</param>
        /// <returns>A configured page header model</returns>
        public static SitaPageHeaderModel CreateWithBreadcrumb(string title, string description, 
            SitaBreadcrumbModel breadcrumb, string icon = null)
        {
            return new SitaPageHeaderModel
            {
                Title = title,
                Description = description,
                Breadcrumb = breadcrumb,
                Icon = icon,
                ShowBreadcrumb = true
            };
        }
    }
}
