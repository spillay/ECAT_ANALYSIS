namespace Nop.Plugin.SITA.Core.Domain
{
    /// <summary>
    /// Represents RFQ status enumeration
    /// </summary>
    public enum RfqStatus
    {
        /// <summary>
        /// Draft status - RFQ is being created but not yet saved
        /// </summary>
        Draft = 10,

        /// <summary>
        /// Pending approval status - RFQ submitted to manager for approval
        /// </summary>
        PendingApproval = 15,

        /// <summary>
        /// Prepared status - RFQ approved by manager and ready to publish
        /// </summary>
        Prepared = 20,

        /// <summary>
        /// Rejected status - RFQ rejected by manager
        /// </summary>
        Rejected = 25,

        /// <summary>
        /// Published status - RFQ is live and accepting supplier bids
        /// </summary>
        Published = 30,

        /// <summary>
        /// Pending evaluation status - RFQ closed and awaiting evaluation
        /// </summary>
        PendingEvaluation = 40,

        /// <summary>
        /// Evaluation in progress status - RFQ is being evaluated
        /// </summary>
        EvaluationInProgress = 50,

        /// <summary>
        /// Evaluated status - RFQ evaluation completed
        /// </summary>
        Evaluated = 60,

        /// <summary>
        /// Canceled status - RFQ canceled by buyer
        /// </summary>
        Canceled = 70,

        /// <summary>
        /// Closed status - RFQ closed without award
        /// </summary>
        Closed = 80,

        /// <summary>
        /// Awarded status - RFQ awarded to supplier
        /// </summary>
        Awarded = 90,

        /// <summary>
        /// Saved status - RFQ saved without checkout
        /// Used for RFQs that are saved but not yet submitted to workflow (OrderId = 0)
        /// </summary>
        Saved = 100,

        /// <summary>
        /// Edited status - Previously saved RFQ that was edited (subsequent saves without checkout)
        /// Used to track that changes were made to a saved RFQ (OrderId = 0)
        /// </summary>
        Edited = 110
    }
}
