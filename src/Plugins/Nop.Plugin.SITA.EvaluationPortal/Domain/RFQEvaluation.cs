using System;
using Nop.Core;

namespace Nop.Plugin.SITA.EvaluationPortal.Domain
{
    /// <summary>
    /// Represents the overall evaluation state for an RFQ
    /// </summary>
    public partial class RFQEvaluation : BaseEntity
    {
        /// <summary>
        /// Gets or sets the RFQ identifier
        /// </summary>
        public int RFQId { get; set; }

        /// <summary>
        /// Gets or sets the evaluation phase
        /// </summary>
        public RFQEvaluationPhase EvaluationPhase { get; set; }

        /// <summary>
        /// Gets or sets the evaluation status
        /// </summary>
        public RFQEvaluationStatus EvaluationStatus { get; set; }

        /// <summary>
        /// Gets or sets the total number of submissions
        /// </summary>
        public int TotalSubmissions { get; set; }

        /// <summary>
        /// Gets or sets the number of submissions that passed administrative evaluation
        /// </summary>
        public int AdminQualifiedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of submissions that passed technical evaluation
        /// </summary>
        public int TechnicalQualifiedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of submissions that passed contract verification
        /// </summary>
        public int ContractQualifiedCount { get; set; }

        /// <summary>
        /// Gets or sets the number of submissions that completed pricing evaluation
        /// </summary>
        public int PricingCompletedCount { get; set; }

        /// <summary>
        /// Gets or sets the evaluator user identifier
        /// </summary>
        public int EvaluatorId { get; set; }

        /// <summary>
        /// Gets or sets the administrative evaluation start date
        /// </summary>
        public DateTime? AdminEvaluationStarted { get; set; }

        /// <summary>
        /// Gets or sets the administrative evaluation completion date
        /// </summary>
        public DateTime? AdminEvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the technical evaluation start date
        /// </summary>
        public DateTime? TechnicalEvaluationStarted { get; set; }

        /// <summary>
        /// Gets or sets the technical evaluation completion date
        /// </summary>
        public DateTime? TechnicalEvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the contract verification start date
        /// </summary>
        public DateTime? ContractVerificationStarted { get; set; }

        /// <summary>
        /// Gets or sets the contract verification completion date
        /// </summary>
        public DateTime? ContractVerificationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the pricing evaluation start date
        /// </summary>
        public DateTime? PricingEvaluationStarted { get; set; }

        /// <summary>
        /// Gets or sets the pricing evaluation completion date
        /// </summary>
        public DateTime? PricingEvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the evaluation completion date
        /// </summary>
        public DateTime? EvaluationCompleted { get; set; }

        /// <summary>
        /// Gets or sets the recommended submission identifier
        /// </summary>
        public int? RecommendedSubmissionId { get; set; }

        /// <summary>
        /// Gets or sets evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the creation date
        /// </summary>
        public DateTime CreatedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the last update date
        /// </summary>
        public DateTime? UpdatedOnUtc { get; set; }
    }

    /// <summary>
    /// Evaluation phases for RFQ evaluation workflow
    /// </summary>
    public enum RFQEvaluationPhase
    {
        /// <summary>
        /// Evaluation not started
        /// </summary>
        NotStarted = 0,

        /// <summary>
        /// Administrative responsiveness evaluation
        /// </summary>
        Administrative = 1,

        /// <summary>
        /// Technical mandatory responsiveness evaluation
        /// </summary>
        Technical = 2,

        /// <summary>
        /// Special conditions of contract verification
        /// </summary>
        ContractVerification = 3,

        /// <summary>
        /// Price and Preference Goals calculation
        /// </summary>
        PricingCalculation = 4,

        /// <summary>
        /// Evaluation completed
        /// </summary>
        Completed = 5
    }

    /// <summary>
    /// Overall evaluation status for RFQ
    /// </summary>
    public enum RFQEvaluationStatus
    {
        /// <summary>
        /// Evaluation pending
        /// </summary>
        Pending = 0,

        /// <summary>
        /// Evaluation in progress
        /// </summary>
        InProgress = 1,

        /// <summary>
        /// Evaluation completed
        /// </summary>
        Completed = 2,

        /// <summary>
        /// Evaluation cancelled
        /// </summary>
        Cancelled = 3,

        /// <summary>
        /// Award recommended
        /// </summary>
        AwardRecommended = 4
    }
}
