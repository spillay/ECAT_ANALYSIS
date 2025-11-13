using System;
using System.Collections.Generic;
using Nop.Core;

namespace Nop.Plugin.SITA.SupplierPortal.Domain
{
    /// <summary>
    /// Represents an RFQ submission from a supplier
    /// </summary>
    public class RFQSubmission : BaseEntity
    {
        /// <summary>
        /// Initializes a new instance of the RFQSubmission class
        /// </summary>
        public RFQSubmission()
        {
            SubmissionItems = new List<RFQSubmissionItem>();
            SubmissionDocuments = new List<RFQSubmissionDocument>();
            DisclosureResponses = new List<RFQDisclosureResponse>();
            PreferentialGoalResponses = new List<RFQSubmissionPreferentialGoal>();
        }

        public int RFQId { get; set; }
        public int SupplierId { get; set; }
        public decimal TotalAmount { get; set; }
        public string SubmissionStatus { get; set; }
        public DateTime CreatedOnUtc { get; set; }

		///<summary>
		/// This is for the ROE value
		/// </summary>
		public string ForexDesc { get; set; }
		
        /// <summary>
		/// Gets or sets the auto-generated bid reference number
		/// </summary>
		public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a draft submission
        /// </summary>
        public bool IsDraft { get; set; }

        /// <summary>
        /// Gets or sets the actual submission date (when moved from draft to submitted)
        /// </summary>
        public DateTime? SubmittedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets the last modification date for draft tracking
        /// </summary>
        public DateTime LastModifiedOnUtc { get; set; }

        /// <summary>
        /// Gets or sets internal notes from the supplier
        /// </summary>
        public string InternalNotes { get; set; }

        /// <summary>
        /// Gets or sets the shipping cost
        /// </summary>
        public decimal? ShippingCost { get; set; }

        /// <summary>
        /// Gets or sets the tax amount
        /// </summary>
        public decimal? TaxAmount { get; set; }

        /// <summary>
        /// Gets or sets the currency code for multi-currency support
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// Gets or sets the bid validity period in days
        /// </summary>
        public int ValidityDays { get; set; }

        /// <summary>
        /// Gets or sets the contact person name for this bid
        /// </summary>
        public string ContactPersonName { get; set; }

        /// <summary>
        /// Gets or sets the contact email address
        /// </summary>
        public string ContactEmail { get; set; }

        /// <summary>
        /// Gets or sets the contact phone number
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether terms and conditions are accepted
        /// </summary>
        public bool AcceptTermsConditions { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether all special conditions are accepted
        /// </summary>
        public bool AcceptAllSpecialConditions { get; set; }

        /// <summary>
        /// Gets or sets the special conditions that are not accepted
        /// </summary>
        public string NonAcceptedConditions { get; set; }

        /// <summary>
        /// Gets or sets the alternative solution proposed by the supplier
        /// </summary>
        public string AlternativeSolution { get; set; }

        /// <summary>
        /// Gets or sets the delivery timeframe
        /// </summary>
        public string DeliveryTimeframe { get; set; }

        /// <summary>
        /// Gets or sets the rejection reason if the bid was rejected
        /// </summary>
        public string RejectionReason { get; set; }

        /// <summary>
        /// Gets or sets the submission deadline date
        /// </summary>
        public DateTime? DeadlineDate { get; set; }

        /// <summary>
        /// Gets a value indicating whether the disclosure step is completed based on submission status
        /// </summary>
        public bool IsDisclosureCompleted =>
            SubmissionStatus != SubmissionStatusConstants.Draft;

        /// <summary>
        /// Gets a value indicating whether the clauses step is completed based on submission status
        /// </summary>
        public bool IsClausesCompleted =>
            SubmissionStatus == SubmissionStatusConstants.ClausesCompleted ||
            SubmissionStatus == SubmissionStatusConstants.SpecialConditionsCompleted ||
            SubmissionStatus == SubmissionStatusConstants.PricingCompleted ||
            SubmissionStatus == SubmissionStatusConstants.DocumentsCompleted ||
            SubmissionStatusConstants.IsCompleted(SubmissionStatus);

        /// <summary>
        /// Gets a value indicating whether the special conditions step is completed based on submission status
        /// </summary>
        public bool IsSpecialConditionsCompleted =>
            SubmissionStatus == SubmissionStatusConstants.SpecialConditionsCompleted ||
            SubmissionStatus == SubmissionStatusConstants.PricingCompleted ||
            SubmissionStatus == SubmissionStatusConstants.DocumentsCompleted ||
            SubmissionStatusConstants.IsCompleted(SubmissionStatus);

        /// <summary>
        /// Gets a value indicating whether the pricing step is completed based on submission status
        /// </summary>
        public bool IsPricingCompleted =>
            SubmissionStatus == SubmissionStatusConstants.PricingCompleted ||
            SubmissionStatus == SubmissionStatusConstants.DocumentsCompleted ||
            SubmissionStatusConstants.IsCompleted(SubmissionStatus);

        /// <summary>
        /// Gets a value indicating whether the document upload step is completed based on submission status
        /// </summary>
        public bool IsDocumentUploadCompleted =>
            SubmissionStatus == SubmissionStatusConstants.DocumentsCompleted ||
            SubmissionStatusConstants.IsCompleted(SubmissionStatus);

        /// <summary>
        /// Gets or sets the collection of submission items
        /// </summary>
        public virtual ICollection<RFQSubmissionItem> SubmissionItems { get; set; }

        /// <summary>
        /// Gets or sets the collection of submission documents
        /// </summary>
        public virtual ICollection<RFQSubmissionDocument> SubmissionDocuments { get; set; }

        /// <summary>
        /// Gets or sets the collection of disclosure responses
        /// </summary>
        public virtual ICollection<RFQDisclosureResponse> DisclosureResponses { get; set; }

        /// <summary>
        /// Gets or sets the collection of preferential goal responses
        /// </summary>
        public virtual ICollection<RFQSubmissionPreferentialGoal> PreferentialGoalResponses { get; set; }

        #region Helper Methods

        /// <summary>
        /// Gets the current wizard step based on completion status
        /// </summary>
        /// <returns>Current wizard step (1-7)</returns>
        public int GetCurrentWizardStep()
        {
            if (!IsDisclosureCompleted) return 1;
            if (!IsClausesCompleted) return 2;
            if (!IsSpecialConditionsCompleted) return 3;
            // TODO: Add Preferential Goals completion check when domain is extended
            // if (!IsPreferentialGoalsCompleted) return 4;
            if (!IsPricingCompleted) return 5;
            if (!IsDocumentUploadCompleted) return 6;
            return 7;
        }

        /// <summary>
        /// Checks if a specific wizard step is completed
        /// </summary>
        /// <param name="step">Wizard step (1-7)</param>
        /// <returns>True if step is completed, false otherwise</returns>
        public bool IsStepCompleted(int step)
        {
            return step switch
            {
                1 => IsDisclosureCompleted,
                2 => IsClausesCompleted,
                3 => IsSpecialConditionsCompleted,
                4 => true, // TODO: Add proper Preferential Goals completion check when domain is extended
                5 => IsPricingCompleted,
                6 => IsDocumentUploadCompleted,
                7 => SubmissionStatus == SubmissionStatusConstants.Submitted || SubmissionStatusConstants.IsCompleted(SubmissionStatus),
                _ => false
            };
        }

        /// <summary>
        /// Marks a wizard step as completed and updates submission status accordingly
        /// </summary>
        /// <param name="step">Wizard step to complete (1-7)</param>
        /// <returns>True if step was successfully completed, false otherwise</returns>
        public bool CompleteStep(int step)
        {
            Console.WriteLine($"CompleteStep - {step}");
            switch (step)
            {
                case 1: // Complete Disclosure step
                    SubmissionStatus = SubmissionStatusConstants.DisclosureCompleted;
                    return true;
                case 2: // Complete Clauses step
                    if (!IsDisclosureCompleted) return false; // Must complete disclosure first
                    SubmissionStatus = SubmissionStatusConstants.ClausesCompleted;
                    return true;
                case 3: // Complete Special Conditions step
                    if (!IsClausesCompleted) return false; // Must complete clauses first
                    SubmissionStatus = SubmissionStatusConstants.SpecialConditionsCompleted;
                    return true;
                case 4: // Complete Preferential Goals step
                    if (!IsSpecialConditionsCompleted) return false; // Must complete special conditions first
                    // TODO: Add PreferentialGoalsCompleted status when domain is extended
                    // SubmissionStatus = SubmissionStatusConstants.PreferentialGoalsCompleted;
                    return true;
                case 5: // Complete Pricing step
                    if (!IsSpecialConditionsCompleted) return false; // Must complete special conditions (and preferential goals) first
                    SubmissionStatus = SubmissionStatusConstants.PricingCompleted;
                    return true;
                case 6: // Complete Documents step
                    if (!IsPricingCompleted) return false; // Must complete pricing first
                    SubmissionStatus = SubmissionStatusConstants.DocumentsCompleted;
                    return true;
                case 7: // Complete final submission
                    if (!IsDocumentUploadCompleted) return false; // Must complete documents first
                    SubmissionStatus = SubmissionStatusConstants.Submitted;
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Validates if progression to a target step is allowed
        /// </summary>
        /// <param name="targetStep">Target wizard step (1-7)</param>
        /// <returns>True if progression is allowed, false otherwise</returns>
        public bool CanProgressToStep(int targetStep)
        {
            if (targetStep < 1 || targetStep > 7) return false;

            // Can always go back to earlier steps
            var currentStep = GetCurrentWizardStep();
            if (targetStep <= currentStep) return true;

            // Can only progress one step at a time
            return targetStep == currentStep + 1;
        }

        /// <summary>
        /// Validates if status transition is allowed based on current state
        /// </summary>
        /// <param name="newStatus">Target status</param>
        /// <returns>True if transition is allowed, false otherwise</returns>
        public bool CanTransitionToStatus(string newStatus)
        {
            if (!SubmissionStatusConstants.IsValid(newStatus)) return false;
            return SubmissionStatusConstants.IsTransitionAllowed(SubmissionStatus, newStatus);
        }

        /// <summary>
        /// Gets completion percentage (0-100) based on completed steps
        /// </summary>
        /// <returns>Completion percentage</returns>
        public int GetCompletionPercentage()
        {
            var completedSteps = 0;
            if (IsDisclosureCompleted) completedSteps++;
            if (IsClausesCompleted) completedSteps++;
            if (IsSpecialConditionsCompleted) completedSteps++;
            if (IsPricingCompleted) completedSteps++;
            if (IsDocumentUploadCompleted) completedSteps++;
            if (Domain.SubmissionStatusConstants.IsCompleted(SubmissionStatus)) completedSteps++;

            return (completedSteps * 100) / 6;
        }

        #endregion
    }
}
