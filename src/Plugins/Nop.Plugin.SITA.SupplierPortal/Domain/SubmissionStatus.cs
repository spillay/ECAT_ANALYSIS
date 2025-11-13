using System.Linq;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Submission status constants for RFQ submissions
    /// </summary>
    public static class SubmissionStatusConstants
    {
        /// <summary>
        /// Draft status - initial state when submission is created
        /// </summary>
        public const string Draft = "Draft";

        /// <summary>
        /// Disclosure completed status - when disclosure questionnaire is completed
        /// </summary>
        public const string DisclosureCompleted = "DisclosureCompleted";

        /// <summary>
        /// Clauses completed status - when clauses questionnaire is completed
        /// </summary>
        public const string ClausesCompleted = "ClausesCompleted";

        /// <summary>
        /// Special conditions completed status - when special conditions step is completed
        /// </summary>
        public const string SpecialConditionsCompleted = "SpecialConditionsCompleted";

        /// <summary>
        /// Pricing completed status - when pricing step is completed
        /// </summary>
        public const string PricingCompleted = "PricingCompleted";

        /// <summary>
        /// Documents completed status - when document upload step is completed
        /// </summary>
        public const string DocumentsCompleted = "DocumentsCompleted";

        /// <summary>
        /// Submitted status - when final submission is completed
        /// </summary>
        public const string Submitted = "Submitted";

        /// <summary>
        /// Under review status - when submission is being evaluated
        /// </summary>
        public const string UnderReview = "UnderReview";

        /// <summary>
        /// Accepted status - when submission is accepted
        /// </summary>
        public const string Accepted = "Accepted";

        /// <summary>
        /// Rejected status - when submission is rejected
        /// </summary>
        public const string Rejected = "Rejected";

        /// <summary>
        /// Gets all available statuses
        /// </summary>
        public static readonly string[] AllStatuses = {
            Draft, DisclosureCompleted, ClausesCompleted, SpecialConditionsCompleted, PricingCompleted,
            DocumentsCompleted, Submitted, UnderReview, Accepted, Rejected
        };

        /// <summary>
        /// Gets statuses that represent active submissions (not final states)
        /// </summary>
        public static readonly string[] ActiveStatuses = {
            Draft, DisclosureCompleted, ClausesCompleted, SpecialConditionsCompleted, PricingCompleted, DocumentsCompleted, UnderReview
        };

        /// <summary>
        /// Gets statuses that represent completed submissions
        /// </summary>
        public static readonly string[] CompletedStatuses = {
            Submitted, UnderReview, Accepted, Rejected
        };

        /// <summary>
        /// Gets statuses that represent final states (no further action needed)
        /// </summary>
        public static readonly string[] FinalStatuses = {
            Accepted, Rejected
        };

        /// <summary>
        /// Validates if a status is valid
        /// </summary>
        /// <param name="status">Status to validate</param>
        /// <returns>True if valid, false otherwise</returns>
        public static bool IsValid(string status) => AllStatuses.Contains(status);

        /// <summary>
        /// Checks if status represents an active submission
        /// </summary>
        /// <param name="status">Status to check</param>
        /// <returns>True if active, false otherwise</returns>
        public static bool IsActive(string status) => ActiveStatuses.Contains(status);

        /// <summary>
        /// Checks if status represents a completed submission
        /// </summary>
        /// <param name="status">Status to check</param>
        /// <returns>True if completed, false otherwise</returns>
        public static bool IsCompleted(string status) => CompletedStatuses.Contains(status);

        /// <summary>
        /// Checks if status represents a final state
        /// </summary>
        /// <param name="status">Status to check</param>
        /// <returns>True if final, false otherwise</returns>
        public static bool IsFinal(string status) => FinalStatuses.Contains(status);

        /// <summary>
        /// Gets the next status in the wizard workflow
        /// </summary>
        /// <param name="currentStatus">Current status</param>
        /// <returns>Next status or null if no next status</returns>
        public static string GetNextStatus(string currentStatus)
        {
            return currentStatus switch
            {
                Draft => DisclosureCompleted,
                DisclosureCompleted => PricingCompleted,
                PricingCompleted => DocumentsCompleted,
                DocumentsCompleted => Submitted,
                Submitted => UnderReview,
                _ => null
            };
        }

        /// <summary>
        /// Gets the wizard step number for a status
        /// </summary>
        /// <param name="status">Status</param>
        /// <returns>Step number (1-6) or 0 if not a wizard step</returns>
        public static int GetWizardStepForStatus(string status)
        {
            return status switch
            {
                Draft => 1,
                DisclosureCompleted => 2,
                ClausesCompleted => 3,
                SpecialConditionsCompleted => 4,
                PricingCompleted => 5,
                DocumentsCompleted => 6,
                _ => 0
            };
        }

        /// <summary>
        /// Gets the status for a wizard step
        /// </summary>
        /// <param name="step">Wizard step (1-6)</param>
        /// <returns>Status for the step</returns>
        public static string GetStatusForWizardStep(int step)
        {
            return step switch
            {
                1 => Draft,
                2 => DisclosureCompleted,
                3 => ClausesCompleted,
                4 => SpecialConditionsCompleted,
                5 => PricingCompleted,
                6 => DocumentsCompleted,
                _ => Draft
            };
        }

        /// <summary>
        /// Validates if status transition is allowed
        /// </summary>
        /// <param name="fromStatus">Current status</param>
        /// <param name="toStatus">Target status</param>
        /// <returns>True if transition is allowed, false otherwise</returns>
        public static bool IsTransitionAllowed(string fromStatus, string toStatus)
        {
            // Can always go back to draft
            if (toStatus == Draft)
                return true;

            // Can't transition from final states
            if (IsFinal(fromStatus))
                return false;

            // Allow progression through workflow steps
            var fromStep = GetWizardStepForStatus(fromStatus);
            var toStep = GetWizardStepForStatus(toStatus);

            if (fromStep > 0 && toStep > 0)
            {
                // Allow forward or backward within wizard steps
                return Math.Abs(toStep - fromStep) <= 1;
            }

            // Special transitions
            return (fromStatus, toStatus) switch
            {
                (DocumentsCompleted, Submitted) => true,
                (Submitted, UnderReview) => true,
                (UnderReview, Accepted) => true,
                (UnderReview, Rejected) => true,
                _ => false
            };
        }
    }
}
