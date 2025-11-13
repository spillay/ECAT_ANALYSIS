using System;
using System.Globalization;
using Nop.Core.Domain.Orders;

namespace Nop.Plugin.SITA.Core.Helpers
{
    /// <summary>
    /// Utility class for RFQ-related operations
    /// </summary>
    public static class RFQUtils
    {
        /// <summary>
        /// Extracts a specific property value from order checkout attributes
        /// </summary>
        /// <param name="order">The order containing checkout attributes</param>
        /// <param name="propertyName">The property name to extract</param>
        /// <returns>The property value or empty string if not found</returns>
        public static string GetFromCheckoutAttributes(Order order, string propertyName)
        {
            if (order == null || string.IsNullOrEmpty(order.CheckoutAttributeDescription))
                return string.Empty;

            // Split the data into individual records using <br /> as the separator
            var records = order.CheckoutAttributeDescription.Split(new[] { "<br />" }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var record in records)
            {
                // Split each record into key and value using : as the separator
                var keyValue = record.Split(new[] { ":" }, 2, StringSplitOptions.RemoveEmptyEntries);
                if (keyValue.Length == 2 && keyValue[0].Trim().Equals(propertyName, StringComparison.OrdinalIgnoreCase))
                {
                    return keyValue[1].Trim();
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Parses a date from checkout attributes format (e.g., "Friday, August 1, 2025") to DateTime
        /// </summary>
        /// <param name="dateString">The date string in checkout attributes format</param>
        /// <returns>Parsed DateTime or null if parsing fails</returns>
        public static DateTime? ParseCheckoutAttributeDate(string dateString)
        {
            if (string.IsNullOrWhiteSpace(dateString))
                return null;

            // Try to parse the date format: "Friday, August 1, 2025"
            var formats = new[]
            {
                "dddd, MMMM d, yyyy",      // Friday, August 1, 2025
                "MMMM d, yyyy",            // August 1, 2025
                "dd/MM/yyyy",              // 01/08/2025
                "MM/dd/yyyy",              // 08/01/2025
                "yyyy-MM-dd",              // 2025-08-01
                "dd-MM-yyyy"               // 01-08-2025
            };

            foreach (var format in formats)
            {
                if (DateTime.TryParseExact(dateString.Trim(), format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                {
                    return parsedDate;
                }
            }

            // Try general parsing as fallback
            if (DateTime.TryParse(dateString.Trim(), out var generalParsedDate))
            {
                return generalParsedDate;
            }

            return null;
        }

        /// <summary>
        /// Parses a boolean value from checkout attributes (e.g., "Yes" -> true, "No" -> false)
        /// </summary>
        /// <param name="boolString">The boolean string value</param>
        /// <returns>Parsed boolean value</returns>
        public static bool ParseCheckoutAttributeBoolean(string boolString)
        {
            if (string.IsNullOrWhiteSpace(boolString))
                return false;

            var trimmed = boolString.Trim();
            return trimmed.Equals("Yes", StringComparison.OrdinalIgnoreCase) ||
                   trimmed.Equals("True", StringComparison.OrdinalIgnoreCase) ||
                   trimmed.Equals("1", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Parses an integer value from checkout attributes
        /// </summary>
        /// <param name="intString">The integer string value</param>
        /// <param name="defaultValue">Default value if parsing fails</param>
        /// <returns>Parsed integer value or default value</returns>
        public static int ParseCheckoutAttributeInt(string intString, int defaultValue = 0)
        {
            if (string.IsNullOrWhiteSpace(intString))
                return defaultValue;

            return int.TryParse(intString.Trim(), out var result) ? result : defaultValue;
        }

        /// <summary>
        /// Parses a decimal value from checkout attributes
        /// </summary>
        /// <param name="decimalString">The decimal string value</param>
        /// <param name="defaultValue">Default value if parsing fails</param>
        /// <returns>Parsed decimal value or default value</returns>
        public static decimal ParseCheckoutAttributeDecimal(string decimalString, decimal defaultValue = 0m)
        {
            if (string.IsNullOrWhiteSpace(decimalString))
                return defaultValue;

            return decimal.TryParse(decimalString.Trim(), out var result) ? result : defaultValue;
        }
        /// <summary>
        /// Parses a time value from checkout attributes (supports both 12-hour and 24-hour formats)
        /// </summary>
        /// <param name="timeString">The time string value (e.g., "2:30 PM" or "14:30")</param>
        /// <returns>TimeSpan representation of the time or null if parsing fails</returns>
        public static TimeSpan? ParseCheckoutAttributeTime(string timeString)
        {
            if (string.IsNullOrWhiteSpace(timeString))
                return null;

            var trimmed = timeString.Trim();

            // Try to parse 12-hour format with AM/PM
            if (DateTime.TryParseExact(trimmed, new[] { "h:mm tt", "hh:mm tt", "h:mm:ss tt", "hh:mm:ss tt" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var time12))
            {
                return time12.TimeOfDay;
            }

            // Try to parse 24-hour format
            if (TimeSpan.TryParseExact(trimmed, new[] { @"h\:mm", @"hh\:mm", @"h\:mm\:ss", @"hh\:mm\:ss" },
                CultureInfo.InvariantCulture, out var time24))
            {
                return time24;
            }

            return null;
        }

        /// <summary>
        /// Combines a date and time into a single DateTime
        /// </summary>
        /// <param name="date">The date component</param>
        /// <param name="time">The time component</param>
        /// <returns>Combined DateTime or null if date is null</returns>
        public static DateTime? CombineDateAndTime(DateTime? date, TimeSpan? time)
        {
            if (!date.HasValue)
                return null;

            if (!time.HasValue)
                return date; // Return date with zero time if no time specified

            return date.Value.Date.Add(time.Value);
        }
    }
}
