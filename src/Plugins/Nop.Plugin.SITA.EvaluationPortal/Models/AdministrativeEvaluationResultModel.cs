using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the administrative evaluation result for a specific bid
    /// </summary>
    public partial record AdministrativeEvaluationResultModel : BaseNopModel
    {
        public AdministrativeEvaluationResultModel()
        {
            CsdStatusResults = new List<CsdStatusItemModel>();
            ClausesResults = new List<ClauseComplianceItemModel>();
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
        /// Gets or sets the overall administrative status (Pass/Fail)
        /// </summary>
        public string AdministrativeStatus { get; set; }

        /// <summary>
        /// Gets or sets the CSD status results
        /// </summary>
        public IList<CsdStatusItemModel> CsdStatusResults { get; set; }

        /// <summary>
        /// Gets or sets the clauses compliance results
        /// </summary>
        public IList<ClauseComplianceItemModel> ClausesResults { get; set; }

        /// <summary>
        /// Gets or sets administrative evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }

        public decimal? BidAmount { get; set; }

        public string CSDStatus { get; set; }

        public string ComplyWithClauses { get; set; }
    }

    /// <summary>
    /// Represents a CSD status verification item
    /// </summary>
    public partial record CsdStatusItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the CSD requirement description
        /// </summary>
        public string RequirementDescription { get; set; }

        /// <summary>
        /// Gets or sets the status (Pass/Fail/Pending)
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets additional details or notes
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }

    /// <summary>
    /// Represents a clause compliance verification item
    /// </summary>
    public partial record ClauseComplianceItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the clause description
        /// </summary>
        public string ClauseDescription { get; set; }

        /// <summary>
        /// Gets or sets the compliance status (Compliant/Non-Compliant)
        /// </summary>
        public string ComplianceStatus { get; set; }

        /// <summary>
        /// Gets or sets compliance details or comments
        /// </summary>
        public string Details { get; set; }

        /// <summary>
        /// Gets or sets the verification date
        /// </summary>
        public DateTime? VerificationDate { get; set; }
    }
}