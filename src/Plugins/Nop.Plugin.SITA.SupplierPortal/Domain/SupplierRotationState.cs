using Nop.Core;
using System;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents supplier rotation state per province to ensure fair distribution
    /// </summary>
    public partial class SupplierRotationState : BaseEntity
    {
        /// <summary>
        /// Gets or sets the province identifier
        /// </summary>
        public int ProvinceId { get; set; }

        /// <summary>
        /// Gets or sets the last selected supplier IDs (JSON array format)
        /// Used to track recent selections and avoid consecutive picks
        /// </summary>
        public string LastSelectedSupplierIds { get; set; }

        /// <summary>
        /// Gets or sets the date and time of the last rotation
        /// </summary>
        public DateTime LastRotationDateUtc { get; set; }

        /// <summary>
        /// Gets or sets the total number of rotations performed for this province
        /// Used for statistics and ensuring fair distribution over time
        /// </summary>
        public int RotationCount { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this rotation state was created
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the date and time when this rotation state was last updated
        /// </summary>
        public DateTime UpdatedOnUtc { get; set; }
    }
}