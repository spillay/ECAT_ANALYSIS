namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents RFQ approval status enumeration
    /// </summary>
    public enum ApprovalStatus
    {
        /// <summary>
        /// Not yet submitted for approval
        /// </summary>
        NotSubmitted = 0,

        /// <summary>
        /// Pending manager approval
        /// </summary>
        Pending = 10,

        /// <summary>
        /// Approved by manager
        /// </summary>
        Approved = 20,

        /// <summary>
        /// Rejected by manager
        /// </summary>
        Rejected = 30
    }
}
