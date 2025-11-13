using Nop.Web.Framework.Models;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents a bid evaluation summary model
    /// </summary>
    public partial record BidEvaluationSummaryModel : BaseNopModel
    {
        public BidEvaluationSummaryModel()
        {
            Evaluations = new List<BidEvaluationModel>();
        }

        public int BidSubmissionId { get; set; }
        public string BidSubmissionReference { get; set; }
        public string SupplierName { get; set; }

        public int TotalEvaluations { get; set; }
        public int CompletedEvaluations { get; set; }
        public int PendingEvaluations => TotalEvaluations - CompletedEvaluations;

        public double AveragePricingScore { get; set; }
        public double AveragePreferentialScore { get; set; }
        public double AverageFinalScore { get; set; }

        public int HighestScore { get; set; }
        public int LowestScore { get; set; }

        public bool AllEvaluationsCompleted => CompletedEvaluations == TotalEvaluations && TotalEvaluations > 0;

        public IList<BidEvaluationModel> Evaluations { get; set; }
    }
}
