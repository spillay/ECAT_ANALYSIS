using Microsoft.AspNetCore.Mvc;
using Nop.Core.Domain.Catalog;
using Nop.Web.Framework.Components;
using Nop.Web.Models.ShoppingCart;

namespace Nop.Plugin.SITA.Core.Components
{
    /// <summary>
    /// Custom checkout attributes view component for enhanced attribute rendering
    /// </summary>
    public partial class CustomCheckoutAttributesViewComponent : NopViewComponent
    {
        public IViewComponentResult Invoke(ShoppingCartModel model)
        {
            if (model?.CheckoutAttributes == null)
                return Content(string.Empty);

            // Detect and mark date picker attributes
            foreach (var attribute in model.CheckoutAttributes)
            {
                // Detect date picker fields by name patterns
                if (IsDatePickerField(attribute))
                {
                    attribute.DefaultValue = "date-picker";
                }
                // Detect decimal/money fields by name patterns  
                else if (IsDecimalField(attribute))
                {
                    attribute.DefaultValue = "decimal-input";
                }
                else
                {
                    attribute.DefaultValue = "standard";
                }
            }

            return View(model);
        }

        /// <summary>
        /// Determines if a checkout attribute should use a date picker
        /// </summary>
        private static bool IsDatePickerField(ShoppingCartModel.CheckoutAttributeModel attribute)
        {
            if (attribute == null) return false;

            var name = attribute.Name?.ToLowerInvariant() ?? string.Empty;
            var textPrompt = attribute.TextPrompt?.ToLowerInvariant() ?? string.Empty;

            // Check for date-related keywords in name or prompt
            return name.Contains("date") ||
                   name.Contains("deadline") ||
                   name.Contains("delivery") ||
                   name.Contains("completion") ||
                   name.Contains("due") ||
                   name.Contains("schedule") ||
                   textPrompt.Contains("date") ||
                   textPrompt.Contains("when") ||
                   textPrompt.Contains("deadline") ||
                   textPrompt.Contains("delivery") ||
                   // Check if already set as date picker control type
                   attribute.AttributeControlType == AttributeControlType.Datepicker;
        }

        /// <summary>
        /// Determines if a checkout attribute should use a decimal input
        /// </summary>
        private static bool IsDecimalField(ShoppingCartModel.CheckoutAttributeModel attribute)
        {
            if (attribute == null) return false;

            var name = attribute.Name?.ToLowerInvariant() ?? string.Empty;
            var textPrompt = attribute.TextPrompt?.ToLowerInvariant() ?? string.Empty;

            return name.Contains("amount") ||
                   name.Contains("budget") ||
                   name.Contains("cost") ||
                   name.Contains("price") ||
                   name.Contains("fee") ||
                   name.Contains("value") ||
                   textPrompt.Contains("amount") ||
                   textPrompt.Contains("budget") ||
                   textPrompt.Contains("decimal") ||
                   textPrompt.Contains("money") ||
                   textPrompt.Contains("currency") ||
                   textPrompt.Contains("$");
        }
    }
}