namespace Nop.Plugin.SITA.EvaluationPortal.Domain
{
    /// <summary>
    /// Represents evaluation message type enumeration
    /// </summary>
    public enum EvaluationMessageType
    {
        /// <summary>
        /// Clarification request
        /// </summary>
        Clarification = 1,

        /// <summary>
        /// Technical query
        /// </summary>
        TechnicalQuery = 2,

        /// <summary>
        /// Compliance query
        /// </summary>
        ComplianceQuery = 3,

        /// <summary>
        /// General inquiry
        /// </summary>
        GeneralInquiry = 4,

        /// <summary>
        /// Administrative notice
        /// </summary>
        AdminNotice = 5,

        /// <summary>
        /// Document clarification
        /// </summary>
        DocumentClarification = 6,

        /// <summary>
        /// Pricing clarification
        /// </summary>
        PricingClarification = 7,

        /// <summary>
        /// SBD documents rejection
        /// </summary>
        SBDRejection = 8
    }
}
