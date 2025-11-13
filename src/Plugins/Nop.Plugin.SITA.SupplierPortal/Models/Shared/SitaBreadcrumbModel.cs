using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Models.Shared
{
    /// <summary>
    /// SITA Breadcrumb component model for consistent navigation across all SITA plugins
    /// </summary>
    public partial class SitaBreadcrumbModel
    {
        public SitaBreadcrumbModel()
        {
            Items = new List<BreadcrumbItem>();
        }

        /// <summary>
        /// List of breadcrumb items
        /// </summary>
        public List<BreadcrumbItem> Items { get; set; }

        /// <summary>
        /// Additional CSS class for the breadcrumb container
        /// </summary>
        public string CssClass { get; set; } = "sita-breadcrumb-nav";

        /// <summary>
        /// ARIA label for accessibility
        /// </summary>
        public string AriaLabel { get; set; } = "breadcrumb";

        /// <summary>
        /// Add a breadcrumb item to the navigation
        /// </summary>
        /// <param name="text">Display text for the breadcrumb item</param>
        /// <param name="url">URL for the breadcrumb link (null for active/current item)</param>
        /// <param name="isActive">Whether this is the current active item</param>
        /// <param name="icon">Optional CSS icon class (e.g., "fas fa-home")</param>
        public void AddItem(string text, string url = null, bool isActive = false, string icon = null)
        {
            Items.Add(new BreadcrumbItem
            {
                Text = text,
                Url = url,
                IsActive = isActive,
                Icon = icon
            });
        }

        /// <summary>
        /// Add multiple breadcrumb items at once
        /// </summary>
        /// <param name="items">Array of breadcrumb items to add</param>
        public void AddItems(params BreadcrumbItem[] items)
        {
            Items.AddRange(items);
        }

        /// <summary>
        /// Clear all breadcrumb items
        /// </summary>
        public void Clear()
        {
            Items.Clear();
        }
    }

    /// <summary>
    /// Individual breadcrumb item
    /// </summary>
    public partial class BreadcrumbItem
    {
        /// <summary>
        /// Display text for the breadcrumb item
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// URL for the breadcrumb link (null if this is the active/current item)
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Whether this is the current active item (displayed without link)
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Optional CSS icon class (e.g., "fas fa-home", "far fa-folder")
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Additional CSS class for this specific breadcrumb item
        /// </summary>
        public string CssClass { get; set; }

        /// <summary>
        /// Title attribute for accessibility and tooltips
        /// </summary>
        public string Title { get; set; }
    }
}
