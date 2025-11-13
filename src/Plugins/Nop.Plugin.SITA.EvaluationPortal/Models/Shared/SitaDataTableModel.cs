using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models.Shared
{
    /// <summary>
    /// Model for the reusable SITA data table component
    /// </summary>
    public class SitaDataTableModel
    {
        public SitaDataTableModel()
        {
            Columns = new List<SitaTableColumn>();
            Rows = new List<SitaTableRow>();
            TableClass = "sita-data-table";
            ShowHeader = true;
        }

        /// <summary>
        /// Table column definitions
        /// </summary>
        public List<SitaTableColumn> Columns { get; set; }

        /// <summary>
        /// Table row data
        /// </summary>
        public List<SitaTableRow> Rows { get; set; }

        /// <summary>
        /// CSS class for the table
        /// </summary>
        public string TableClass { get; set; }

        /// <summary>
        /// Whether to show the table header
        /// </summary>
        public bool ShowHeader { get; set; }

        /// <summary>
        /// Table title (optional)
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Table description (optional)
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Additional CSS classes for the table wrapper
        /// </summary>
        public string WrapperClass { get; set; } = "table-responsive";

        /// <summary>
        /// Whether the table should be sortable
        /// </summary>
        public bool IsSortable { get; set; } = false;
    }

    /// <summary>
    /// Table column definition
    /// </summary>
    public class SitaTableColumn
    {
        /// <summary>
        /// Unique key for the column (used to match with row data)
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Display name for the column header
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// CSS class for the column
        /// </summary>
        public string CssClass { get; set; }

        /// <summary>
        /// Whether this column is sortable
        /// </summary>
        public bool IsSortable { get; set; } = false;

        /// <summary>
        /// Column width (optional)
        /// </summary>
        public string Width { get; set; }

        /// <summary>
        /// Text alignment for the column
        /// </summary>
        public string TextAlign { get; set; } = "left";

        /// <summary>
        /// Whether this column contains HTML content
        /// </summary>
        public bool IsHtml { get; set; } = false;
    }

    /// <summary>
    /// Table row data
    /// </summary>
    public class SitaTableRow
    {
        public SitaTableRow()
        {
            Cells = new Dictionary<string, object>();
        }

        /// <summary>
        /// Cell data keyed by column key
        /// </summary>
        public Dictionary<string, object> Cells { get; set; }

        /// <summary>
        /// CSS class for the row
        /// </summary>
        public string CssClass { get; set; }

        /// <summary>
        /// Unique identifier for the row (for actions, etc.)
        /// </summary>
        public string RowId { get; set; }

        /// <summary>
        /// Additional data attributes for the row
        /// </summary>
        public Dictionary<string, string> DataAttributes { get; set; } = new Dictionary<string, string>();
    }
}
