using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Data
{
    /// <summary>
    /// Represents an RFQ evaluation entity mapping configuration
    /// </summary>
    public partial class RFQEvaluationBuilder : NopEntityBuilder<RFQEvaluation>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(RFQEvaluation.RFQId)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.EvaluationPhase)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.EvaluationStatus)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.TotalSubmissions)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.AdminQualifiedCount)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.TechnicalQualifiedCount)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.ContractQualifiedCount)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.PricingCompletedCount)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.EvaluatorId)).AsInt32().NotNullable()
                .WithColumn(nameof(RFQEvaluation.AdminEvaluationStarted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.AdminEvaluationCompleted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.TechnicalEvaluationStarted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.TechnicalEvaluationCompleted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.ContractVerificationStarted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.ContractVerificationCompleted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.PricingEvaluationStarted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.PricingEvaluationCompleted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.EvaluationCompleted)).AsDateTime2().Nullable()
                .WithColumn(nameof(RFQEvaluation.RecommendedSubmissionId)).AsInt32().Nullable()
                .WithColumn(nameof(RFQEvaluation.EvaluationNotes)).AsString(4000).Nullable()
                .WithColumn(nameof(RFQEvaluation.CreatedOnUtc)).AsDateTime2().NotNullable()
                .WithColumn(nameof(RFQEvaluation.UpdatedOnUtc)).AsDateTime2().Nullable();
        }

        #endregion
    }
}
