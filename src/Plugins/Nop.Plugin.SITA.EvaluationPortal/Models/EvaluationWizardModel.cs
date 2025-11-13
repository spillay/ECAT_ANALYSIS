using Nop.Web.Framework.Models;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the main evaluation wizard model
    /// </summary>
    public partial record EvaluationWizardModel : BaseNopModel
    {
        public EvaluationWizardModel()
        {
            AllBids = new List<BidEvaluationItemModel>();
            StepBids = new List<BidEvaluationItemModel>();
        }

        /// <summary>
        /// Gets or sets the RFQ ID
        /// </summary>
        public int RFQId { get; set; }

        public int OrderId { get; set; } //todo: remove this once RFQId vs OrderId is solved

        /// <summary>
        /// Gets or sets the current step (1-4)
        /// </summary>
        public int CurrentStep { get; set; } = 1;

        /// <summary>
        /// Gets or sets the RFQ title
        /// </summary>
        public string RFQTitle { get; set; }

        /// <summary>
        /// Gets or sets the RFQ reference
        /// </summary>
        public string RFQReference { get; set; }

        /// <summary>
        /// Gets or sets the closing date
        /// </summary>
        public DateTime ClosingDate { get; set; }

        /// <summary>
        /// Gets or sets the Department
        /// </summary>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the projected budget
        /// </summary>
        public decimal ProjectedBudget { get; set; }

        // Step completion tracking (intentional naming for clarity)
        /// <summary>
        /// Gets or sets whether the Administrative Responsiveness step is complete
        /// </summary>
        public bool IsAdministrativeStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the Technical Mandatory Responsiveness step is complete
        /// </summary>
        public bool IsTechnicalStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the Special Conditions Verification step is complete
        /// </summary>
        public bool IsSpecialConditionsStepComplete { get; set; }

        /// <summary>
        /// Gets or sets whether the Pricing Calculation step is complete
        /// </summary>
        public bool IsPricingCalculationStepComplete { get; set; }

        // Current step data
        /// <summary>
        /// Gets or sets all bids for this RFQ
        /// </summary>
        public List<BidEvaluationItemModel> AllBids { get; set; }

        /// <summary>
        /// Gets or sets the filtered bids for the current step
        /// </summary>
        public List<BidEvaluationItemModel> StepBids { get; set; }

        /// <summary>
        /// Gets or sets the current step-specific model (AdministrativeStepModel, TechnicalStepModel, etc.)
        /// </summary>
        public BaseNopModel CurrentStepModel { get; set; }

        // Step-specific properties
        /// <summary>
        /// Gets or sets the current step title
        /// </summary>
        public string StepTitle { get; set; }

        /// <summary>
        /// Gets or sets the current step description
        /// </summary>
        public string StepDescription { get; set; }

        /// <summary>
        /// Gets or sets the current step icon
        /// </summary>
        public string StepIcon { get; set; }

        // Navigation properties
        /// <summary>
        /// Gets or sets whether the user can proceed to the next step
        /// </summary>
        public bool CanGoNext { get; set; }

        /// <summary>
        /// Gets whether the user can go to the previous step
        /// </summary>
        public bool CanGoPrevious => CurrentStep > 1;

        /// <summary>
        /// Gets whether this is the last step
        /// </summary>
        public bool IsLastStep => CurrentStep >= 4;

        /// <summary>
        /// Gets or sets whether to show the Cancel button
        /// </summary>
        public bool ShouldCancel { get; set; } = true;

        /// <summary>
        /// Gets or sets whether to show the wizard button (for parallel development)
        /// </summary>
        public bool ShowWizardButton { get; set; }

        // Summary information
        /// <summary>
        /// Gets or sets the total number of bids received
        /// </summary>
        public int TotalBids { get; set; }

        /// <summary>
        /// Gets or sets the number of qualified bids
        /// </summary>
        public int QualifiedBids { get; set; }

        /// <summary>
        /// Gets or sets the number of disqualified bids
        /// </summary>
        public int DisqualifiedBids { get; set; }

        /// <summary>
        /// Gets the step progress as a percentage (0-100)
        /// </summary>
        public int ProgressPercentage
        {
            get
            {
                var completedSteps = 0;
                if (IsAdministrativeStepComplete) completedSteps++;
                if (IsTechnicalStepComplete) completedSteps++;
                if (IsSpecialConditionsStepComplete) completedSteps++;
                if (IsPricingCalculationStepComplete) completedSteps++;

                return (int)Math.Round((double)completedSteps / 4 * 100);
            }
        }

        /// <summary>
        /// Gets the list of step information for progress display
        /// </summary>
        public List<WizardStepInfo> Steps => new List<WizardStepInfo>
        {
            new WizardStepInfo
            {
                StepNumber = 1,
                Title = "Administrative",
                Description = "Evaluation ",
                Icon = "fas fa-clipboard-check",
                IsComplete = IsAdministrativeStepComplete,
                IsCurrent = CurrentStep == 1
            },
            new WizardStepInfo
            {
                StepNumber = 2,
                Title = "Technical",
               Description = "Evaluation - RFQ Clauses",
                Icon = "fas fa-tools",
                IsComplete = IsTechnicalStepComplete,
                IsCurrent = CurrentStep == 2
            },
            new WizardStepInfo
            {
                StepNumber = 3,
                Title = "Special Conditions",
                Description = "of Contract Verification",
                Icon = "fas fa-file-contract",
                IsComplete = IsSpecialConditionsStepComplete,
                IsCurrent = CurrentStep == 3
            },
            new WizardStepInfo
            {
                StepNumber = 4,
                Title = "Pricing",
                 Description = "& Preferential Goals",
                Icon = "fas fa-calculator",
                IsComplete = IsPricingCalculationStepComplete,
                IsCurrent = CurrentStep == 4
            }
        };
    }

    /// <summary>
    /// Represents information about a wizard step for progress display
    /// </summary>
    public partial record WizardStepInfo : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the step number (1-4)
        /// </summary>
        public int StepNumber { get; set; }

        /// <summary>
        /// Gets or sets the step title
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Gets or sets the step description
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Gets or sets the step icon CSS class
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// Gets or sets whether this step is complete
        /// </summary>
        public bool IsComplete { get; set; }

        /// <summary>
        /// Gets or sets whether this is the current step
        /// </summary>
        public bool IsCurrent { get; set; }

        /// <summary>
        /// Gets whether this step is accessible (current or completed previous steps)
        /// </summary>
        public bool IsAccessible { get; set; }
    }
}
