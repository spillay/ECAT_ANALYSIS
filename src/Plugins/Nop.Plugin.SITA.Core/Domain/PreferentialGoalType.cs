using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;

namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents a predefined preferential goal type/template
    /// </summary>
    [Table("PreferentialGoalType")]
    public partial class PreferentialGoalType : BaseEntity
    {
        /// <summary>
        /// Gets or sets the unique key identifier for the goal type
        /// This is used as the value in dropdowns and API calls
        /// </summary>
        public string GoalKey { get; set; }

        /// <summary>
        /// Gets or sets the display name of the preferential goal
        /// This is what users see in the UI
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the description of the preferential goal
        /// Optional field for additional context
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets whether this goal type is active/available for selection
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Gets or sets whether this is a system-defined goal type (cannot be deleted)
        /// </summary>
        public bool IsSystemDefined { get; set; }

        /// <summary>
        /// Gets or sets the display order for sorting
        /// </summary>
        public int DisplayOrder { get; set; }

        /// <summary>
        /// Gets or sets when this goal type was created
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets when this goal type was last updated
        /// </summary>
        public DateTime UpdatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the customer ID who created this goal type (for custom goals)
        /// Null for system-defined goals
        /// </summary>
        public int? CreatedByCustomerId { get; set; }
    }
}