using System.Collections.Generic;

namespace Nop.Plugin.SITA.SupplierPortal.Models.Shared
{
    /// <summary>
    /// SITA RFQ Card component model for consistent RFQ display across all SITA plugins
    /// </summary>
    public partial class SitaRfqCardModel
    {
        public SitaRfqCardModel()
        {
            Details = new List<RfqDetail>();
            Actions = new List<RfqAction>();
        }

        /// <summary>
        /// RFQ title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// RFQ status text
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// CSS class for status styling
        /// </summary>
        public string StatusClass { get; set; }

        /// <summary>
        /// List of RFQ details to display
        /// </summary>
        public List<RfqDetail> Details { get; set; }

        /// <summary>
        /// List of actions/buttons for the RFQ
        /// </summary>
        public List<RfqAction> Actions { get; set; }

        /// <summary>
        /// Additional CSS class for the card
        /// </summary>
        public string CardClass { get; set; } = "sita-rfq-card";

        /// <summary>
        /// Add a detail item to the RFQ card
        /// </summary>
        public void AddDetail(string label, string value, string icon = null, string cssClass = null)
        {
            Details.Add(new RfqDetail
            {
                Label = label,
                Value = value,
                Icon = icon,
                CssClass = cssClass,
                IsHtml = false
            });
        }

        /// <summary>
        /// Add a detail item with HTML content to the RFQ card
        /// </summary>
        public void AddHtmlDetail(string label, string htmlValue, string icon = null, string cssClass = null)
        {
            Details.Add(new RfqDetail
            {
                Label = label,
                Value = htmlValue,
                Icon = icon,
                CssClass = cssClass,
                IsHtml = true
            });
        }

        /// <summary>
        /// Add an action button to the RFQ card
        /// </summary>
        public void AddAction(string text, string url, string icon = null, string cssClass = "sita-btn sita-btn-primary", bool isDisabled = false)
        {
            Actions.Add(new RfqAction
            {
                Text = text,
                Url = url,
                Icon = icon,
                CssClass = cssClass,
                IsDisabled = isDisabled
            });
        }
    }

    /// <summary>
    /// RFQ detail item (label-value pair)
    /// </summary>
    public partial class RfqDetail
    {
        /// <summary>
        /// Detail label
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Detail value
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Whether the value contains HTML content
        /// </summary>
        public bool IsHtml { get; set; } = false;

        /// <summary>
        /// Optional icon CSS class
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Additional CSS class for this detail
        /// </summary>
        public string CssClass { get; set; }
    }

    /// <summary>
    /// RFQ action button
    /// </summary>
    public partial class RfqAction
    {
        /// <summary>
        /// Action button text
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Action URL
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// Optional icon CSS class
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// CSS class for button styling
        /// </summary>
        public string CssClass { get; set; } = "sita-btn sita-btn-primary";

        /// <summary>
        /// Whether the action is disabled
        /// </summary>
        public bool IsDisabled { get; set; }

        /// <summary>
        /// Optional title/tooltip text
        /// </summary>
        public string Title { get; set; }
    }
}
