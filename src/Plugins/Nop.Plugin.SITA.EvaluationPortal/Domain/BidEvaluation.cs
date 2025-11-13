using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Domain
{
    public partial class BidEvaluation : BaseEntity
    {
        public int BidSubmissionId { get; set; }
        public int EvaluatorId { get; set; }
        public int PricingScore { get; set; }
        public int PreferentialGoalsScore { get; set; }
        public int FinalScore { get; set; }
        public int Rank { get; set; }
        public string CSDStatus { get; set; }
        public bool IsSbdDeclarationsCorrect { get; set; }
        public int EvaluationStatusId { get; set; }
        public EvaluationStatus EvaluationStatus
        {
            get => (EvaluationStatus)EvaluationStatusId;
            set => EvaluationStatusId = (int)value;
        }
        public string ComplyWithClauses { get; set; }
        public string Comments { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? UpdatedOnUtc { get; set; }

        #region Administrative Evaluation Fields

        /// <summary>
        /// Gets or sets the CSD evaluation results in JSON format
        /// </summary>
        public string CsdEvaluationResults { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier is registered and active in CSD
        /// </summary>
        public bool? IsCsdRegistered { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier is tax compliant
        /// </summary>
        public bool? IsTaxCompliant { get; set; }

        /// <summary>
        /// Gets or sets the tax compliance status description
        /// </summary>
        public string TaxComplianceStatus { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier has a valid BEE certificate
        /// </summary>
        public bool? HasValidBeeCertificate { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier is restricted/blacklisted
        /// </summary>
        public bool? IsRestricted { get; set; }

        /// <summary>
        /// Gets or sets whether the supplier has valid banking details
        /// </summary>
        public bool? HasValidBankAccount { get; set; }

        /// <summary>
        /// Gets or sets the administrative evaluation completion date
        /// </summary>
        public DateTime? AdministrativeEvaluationDate { get; set; }

        /// <summary>
        /// Gets or sets the technical evaluation completion date
        /// </summary>
        public DateTime? TechnicalEvaluationDate { get; set; }

        /// <summary>
        /// Gets or sets the contract verification completion date
        /// </summary>
        public DateTime? ContractVerificationDate { get; set; }

        /// <summary>
        /// Gets or sets the pricing evaluation completion date
        /// </summary>
        public DateTime? PricingEvaluationDate { get; set; }

        /// <summary>
        /// Gets or sets administrative evaluation failure reasons
        /// </summary>
        public string AdminFailureReasons { get; set; }

        /// <summary>
        /// Gets or sets technical evaluation failure reasons
        /// </summary>
        public string TechnicalFailureReasons { get; set; }

        /// <summary>
        /// Gets or sets contract verification failure reasons
        /// </summary>
        public string ContractFailureReasons { get; set; }

        /// <summary>
        /// Gets or sets whether special conditions were accepted/rejected
        /// </summary>
        public bool? SpecialConditionsAccepted { get; set; }
        public string? SpecialConditionsRejectionReason { get; set; }
        public DateTime? SpecialConditionsEvaluationDate { get; set; }
        public DateTime? PreferentialGoalsEvaluationDate { get; set; }

        #endregion
    }
}