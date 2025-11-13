using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.ManagerPortal.Models
{
    /// <summary>
    /// Represents the approve/reject model for RFQ actions
    /// </summary>
    public partial record ApproveRejectModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RfqId { get; set; }

        /// <summary>
        /// Gets or sets the rejection reason
        /// </summary>
        public string RejectionReason { get; set; }
    }
}