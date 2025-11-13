using Nop.Web.Framework.Models;
using System.ComponentModel.DataAnnotations;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a bid evaluation model
    /// </summary>
    public partial record BidEvaluationModel : BaseNopModel
    {
        public int Id { get; set; }

        [Required]
        public int BidSubmissionId { get; set; }

        public int EvaluatorId { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Pricing score must be between 0 and 100")]
        public int PricingScore { get; set; }

        [Required]
        [Range(0, 100, ErrorMessage = "Preferential goals score must be between 0 and 100")]
        public int PreferentialGoalsScore { get; set; }

        public int FinalScore { get; set; }

        public int Rank { get; set; }

        [MaxLength(100)]
        public string CSDStatus { get; set; }

        public EvaluationStatus EvaluationStatus { get; set; }

        [MaxLength(2000)]
        public string ComplyWithClauses { get; set; }

        [MaxLength(2000)]
        public string Comments { get; set; }

        // Additional properties for display
        public string BidSubmissionReference { get; set; }
        public string SupplierName { get; set; }
        public string EvaluatorName { get; set; }
        public bool CanEdit { get; set; }
        public bool IsCompleted => EvaluationStatus == EvaluationStatus.Qualified;
    }
}
