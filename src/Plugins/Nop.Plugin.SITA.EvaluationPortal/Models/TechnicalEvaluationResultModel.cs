using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the technical evaluation result for a specific bid
    /// </summary>
    public partial record TechnicalEvaluationResultModel : BaseNopModel
    {
        public TechnicalEvaluationResultModel()
        {
            SbdDocumentResults = new List<SbdDocumentItemModel>();
            TechnicalRequirementResults = new List<TechnicalRequirementItemModel>();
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
        /// Gets or sets the overall technical status (Pass/Fail)
        /// </summary>
        public string TechnicalStatus { get; set; }

        /// <summary>
        /// Gets or sets the SBD document verification results
        /// </summary>
        public IList<SbdDocumentItemModel> SbdDocumentResults { get; set; }

        /// <summary>
        /// Gets or sets the technical requirements results
        /// </summary>
        public IList<TechnicalRequirementItemModel> TechnicalRequirementResults { get; set; }

        /// <summary>
        /// Gets or sets technical evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }
    }

    /// <summary>
    /// Represents an SBD document verification item
    /// </summary>
    public partial record SbdDocumentItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the document name
        /// </summary>
        public string DocumentName { get; set; }

        /// <summary>
        /// Gets or sets the document description
        /// </summary>
        public string DocumentDescription { get; set; }

        /// <summary>
        /// Gets or sets the verification status (Verified/Not Verified/Missing)
        /// </summary>
        public string VerificationStatus { get; set; }

        /// <summary>
        /// Gets or sets verification details or comments
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets whether this document is mandatory
        /// </summary>
        public bool IsMandatory { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }

    /// <summary>
    /// Represents a technical requirement verification item
    /// </summary>
    public partial record TechnicalRequirementItemModel : BaseNopModel
    {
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
        /// Gets or sets the evaluation score if applicable
        /// </summary>
        public decimal? Score { get; set; }

        /// <summary>
        /// Gets or sets the maximum possible score
        /// </summary>
        public decimal? MaxScore { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }
}