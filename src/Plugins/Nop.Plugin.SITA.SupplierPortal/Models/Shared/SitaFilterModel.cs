using System.Collections.Generic;
using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.SupplierPortal.Models.Shared
{
    /// <summary>
    /// Represents a shared SITA filter component model
    /// </summary>
    public partial record SitaFilterModel : BaseNopModel
    {
        public SitaFilterModel()
        {
            Dropdowns = new List<SitaFilterDropdown>();
            ShowSearchBox = true;
            ShowClearButton = true;
        }

        /// <summary>
        /// Gets or sets the filter dropdowns
        /// </summary>
        public IList<SitaFilterDropdown> Dropdowns { get; set; }

        /// <summary>
        /// Gets or sets whether to show the search input box
        /// </summary>
        public bool ShowSearchBox { get; set; }

        /// <summary>
        /// Gets or sets the search placeholder text
        /// </summary>
        public string SearchPlaceholder { get; set; } = "Search RFQ number or title...";

        /// <summary>
        /// Gets or sets whether to show the clear button
        /// </summary>
        public bool ShowClearButton { get; set; }

        /// <summary>
        /// Gets or sets the filter button text
        /// </summary>
        public string FilterButtonText { get; set; } = "Filter";

        /// <summary>
        /// Gets or sets the clear button text
        /// </summary>
        public string ClearButtonText { get; set; } = "Clear";

        /// <summary>
        /// Adds a dropdown filter to the component
        /// </summary>
        /// <param name="label">The dropdown label</param>
        /// <param name="name">The dropdown name attribute</param>
        /// <param name="options">The dropdown options</param>
        /// <param name="defaultText">The default option text</param>
        public void AddDropdown(string label, string name, Dictionary<string, string> options, string defaultText = "")
        {
            var dropdown = new SitaFilterDropdown
            {
                Label = label,
                Name = name,
                DefaultText = defaultText,
                Options = options ?? new Dictionary<string, string>()
            };

            Dropdowns.Add(dropdown);
        }
    }

    /// <summary>
    /// Represents a filter dropdown
    /// </summary>
    public partial record SitaFilterDropdown
    {
        public SitaFilterDropdown()
        {
            Options = new Dictionary<string, string>();
        }

        /// <summary>
        /// Gets or sets the dropdown label (not displayed, used for accessibility)
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets the dropdown name attribute
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the default option text
        /// </summary>
        public string DefaultText { get; set; }

        /// <summary>
        /// Gets or sets the dropdown options (value -> display text)
        /// </summary>
        public Dictionary<string, string> Options { get; set; }
    }
}
