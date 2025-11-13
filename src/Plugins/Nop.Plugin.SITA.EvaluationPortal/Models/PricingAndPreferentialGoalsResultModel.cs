using Nop.Web.Framework.Models;
using System;
using System.Collections.Generic;

namespace Nop.Plugin.SITA.EvaluationPortal.Models
{
    /// <summary>
    /// Represents the pricing evaluation result for a specific bid
    /// </summary>
    public partial record PricingEvaluationResultModel : BaseNopModel
    {
        public PricingEvaluationResultModel()
        {
            PriceAnalysisItems = new List<PriceAnalysisItemModel>();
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
        /// Gets or sets the total bid amount
        /// </summary>
        public decimal TotalBidAmount { get; set; }

        /// <summary>
        /// Gets or sets the pricing score (out of maximum possible)
        /// </summary>
        public decimal PricingScore { get; set; }

        /// <summary>
        /// Gets or sets the maximum possible pricing score
        /// </summary>
        public decimal MaxPricingScore { get; set; }

        /// <summary>
        /// Gets or sets the pricing percentage score (0-100)
        /// </summary>
        public decimal PricingPercentageScore { get; set; }

        /// <summary>
        /// Gets or sets the price analysis items
        /// </summary>
        public IList<PriceAnalysisItemModel> PriceAnalysisItems { get; set; }

        /// <summary>
        /// Gets or sets pricing evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }

        /// <summary>
        /// Gets or sets the bid ranking based on pricing
        /// </summary>
        public int PriceRanking { get; set; }

        /// <summary>
        /// Gets or sets the preferential goal score from BidEvaluation.PreferentialGoalScore
        /// </summary>
        public decimal? PreferentialGoalScore { get; set; }

        /// <summary>
        /// Gets or sets the final ranking from BidEvaluation.Rank
        /// </summary>
        public int? Rank { get; set; }

        /// <summary>
        /// Gets or sets the final score from BidEvaluation.FinalScore
        /// </summary>
        public decimal? FinalScore { get; set; }
    }

    /// <summary>
    /// Represents a price analysis item for detailed pricing breakdown
    /// </summary>
    public partial record PriceAnalysisItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the item description
        /// </summary>
        public string ItemDescription { get; set; }

        /// <summary>
        /// Gets or sets the quoted price
        /// </summary>
        public decimal QuotedPrice { get; set; }

        /// <summary>
        /// Gets or sets the market/benchmark price if available
        /// </summary>
        public decimal? MarketPrice { get; set; }

        /// <summary>
        /// Gets or sets the price variance from market/benchmark
        /// </summary>
        public decimal? PriceVariance { get; set; }

        /// <summary>
        /// Gets or sets the price variance percentage
        /// </summary>
        public decimal? VariancePercentage { get; set; }

        /// <summary>
        /// Gets or sets the score for this price item
        /// </summary>
        public decimal ItemScore { get; set; }

        /// <summary>
        /// Gets or sets the maximum possible score for this item
        /// </summary>
        public decimal MaxItemScore { get; set; }

        /// <summary>
        /// Gets or sets price analysis comments
        /// </summary>
        public string Comments { get; set; }
    }

    /// <summary>
    /// Represents the preferential goals evaluation result for a specific bid
    /// </summary>
    public partial record PreferentialGoalsEvaluationResultModel : BaseNopModel
    {
        public PreferentialGoalsEvaluationResultModel()
        {
            PreferentialGoalItems = new List<PreferentialGoalItemModel>();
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
        /// Gets or sets the total awarded points from preferential goals
        /// </summary>
        public decimal TotalAwardedPoints { get; set; }

        /// <summary>
        /// Gets or sets the maximum possible preferential points
        /// </summary>
        public decimal MaxPreferentialPoints { get; set; }

        /// <summary>
        /// Gets or sets the preferential goals percentage (0-100)
        /// </summary>
        public decimal PreferentialPercentage { get; set; }

        /// <summary>
        /// Gets or sets the preferential goal evaluation items
        /// </summary>
        public IList<PreferentialGoalItemModel> PreferentialGoalItems { get; set; }

        /// <summary>
        /// Gets or sets the final combined score (Pricing Score + Awarded Points)
        /// </summary>
        public decimal FinalCombinedScore { get; set; }

        /// <summary>
        /// Gets or sets the final ranking after preferential goals
        /// </summary>
        public int FinalRanking { get; set; }

        /// <summary>
        /// Gets or sets preferential goals evaluation notes
        /// </summary>
        public string EvaluationNotes { get; set; }

        /// <summary>
        /// Gets or sets the evaluation date
        /// </summary>
        public DateTime? EvaluationDate { get; set; }
    }

    /// <summary>
    /// Represents a preferential goal category and its scoring
    /// </summary>
    public partial record PreferentialGoalItemModel : BaseNopModel
    {
        /// <summary>
        /// Gets or sets the goal category name (e.g., "Black Ownership", "Black Women Ownership")
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// Gets or sets the goal category description
        /// </summary>
        public string CategoryDescription { get; set; }

        /// <summary>
        /// Gets or sets the target percentage for this category
        /// </summary>
        public decimal TargetPercentage { get; set; }

        /// <summary>
        /// Gets or sets the achieved percentage for this category
        /// </summary>
        public decimal AchievedPercentage { get; set; }

        /// <summary>
        /// Gets or sets the points awarded for this category
        /// </summary>
        public decimal PointsAwarded { get; set; }

        /// <summary>
        /// Gets or sets the maximum possible points for this category
        /// </summary>
        public decimal MaxPoints { get; set; }

        /// <summary>
        /// Gets or sets additional details or verification notes
        /// </summary>
        public string Details { get; set; }
    }
}