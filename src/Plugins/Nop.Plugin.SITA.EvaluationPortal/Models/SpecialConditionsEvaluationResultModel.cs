using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the special conditions evaluation result for a specific bid
    /// </summary>
    public partial record SpecialConditionsEvaluationResultModel : BaseNopModel
    {
        public SpecialConditionsEvaluationResultModel()
        {
            SpecialConditionItems = new List<SpecialConditionItemModel>();
            ContractRequirementItems = new List<ContractRequirementItemModel>();
        }

        /// <summary>
        /// Gets or sets the bid ID
        /// </summary>
        public int BidId { get; set; }

        /// <summary>
        /// Gets or sets the supplier name
        /// </summary>
        public string SupplierName { get; set; }

        /// <summary>
        /// Gets or sets the bid reference
        /// </summary>
        public string BidReference { get; set; }

        /// <summary>
        /// Gets or sets the overall special conditions status (Pass/Fail)
        /// </summary>
        public string SpecialConditionsStatus { get; set; }

        /// <summary>
        /// Gets or sets the rejection reason if special conditions were rejected
        /// </summary>
        public string RejectionReason { get; set; }

        /// <summary>
        /// Gets or sets the special conditions verification results
        /// </summary>
        public IList<SpecialConditionItemModel> SpecialConditionItems { get; set; }

        /// <summary>
        /// Gets or sets the contract requirements verification results
        /// </summary>
        public IList<ContractRequirementItemModel> ContractRequirementItems { get; set; }

        /// <summary>
        /// Gets or sets special conditions evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }
    }

    /// <summary>
    /// Represents a special condition verification item
    /// </summary>
    public partial record SpecialConditionItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the condition title
        /// </summary>
        public string ConditionTitle { get; set; }

        /// <summary>
        /// Gets or sets the condition description
        /// </summary>
        public string ConditionDescription { get; set; }

        /// <summary>
        /// Gets or sets the compliance status (Compliant/Non-Compliant/Partially Compliant)
        /// </summary>
        public string ComplianceStatus { get; set; }

        /// <summary>
        /// Gets or sets compliance details or comments
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets whether this condition is mandatory
        /// </summary>
        public bool IsMandatory { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }

    /// <summary>
    /// Represents a contract requirement verification item
    /// </summary>
    public partial record ContractRequirementItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the requirement title
        /// </summary>
        public string RequirementTitle { get; set; }

        /// <summary>
        /// Gets or sets the requirement description
        /// </summary>
        public string RequirementDescription { get; set; }

        /// <summary>
        /// Gets or sets the compliance status (Compliant/Non-Compliant/Partially Compliant)
        /// </summary>
        public string ComplianceStatus { get; set; }

        /// <summary>
        /// Gets or sets compliance details or comments
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets whether this requirement is mandatory
        /// </summary>
        public bool IsMandatory { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }
}