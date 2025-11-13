using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.EvaluationPortal.Domain;

namespace Nop.Plugin.SITA.EvaluationPortal.Data
{
    /// <summary>
    /// Represents a bid evaluation entity mapping configuration
    /// </summary>
    public partial class BidEvaluationBuilder : NopEntityBuilder<BidEvaluation>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(BidEvaluation.BidSubmissionId)).AsInt32().NotNullable()
                .WithColumn(nameof(BidEvaluation.EvaluatorId)).AsInt32().NotNullable()
                .WithColumn(nameof(BidEvaluation.PricingScore)).AsInt32().Nullable()
                .WithColumn(nameof(BidEvaluation.PreferentialGoalsScore)).AsInt32().Nullable()
                .WithColumn(nameof(BidEvaluation.FinalScore)).AsInt32().Nullable()
                .WithColumn(nameof(BidEvaluation.Rank)).AsInt32().Nullable()
                .WithColumn(nameof(BidEvaluation.CSDStatus)).AsString(100).Nullable()
                .WithColumn(nameof(BidEvaluation.IsSbdDeclarationsCorrect)).AsBoolean().NotNullable()
                .WithColumn(nameof(BidEvaluation.EvaluationStatusId)).AsInt32().NotNullable()
                .WithColumn(nameof(BidEvaluation.ComplyWithClauses)).AsString(500).Nullable()
                .WithColumn(nameof(BidEvaluation.Comments)).AsString(2000).Nullable()
                .WithColumn(nameof(BidEvaluation.CreatedOnUtc)).AsDateTime2().NotNullable()
                .WithColumn(nameof(BidEvaluation.UpdatedOnUtc)).AsDateTime2().Nullable()
                // Administrative Evaluation Fields
                .WithColumn(nameof(BidEvaluation.CsdEvaluationResults)).AsString(4000).Nullable()
                .WithColumn(nameof(BidEvaluation.IsCsdRegistered)).AsBoolean().Nullable()
                .WithColumn(nameof(BidEvaluation.IsTaxCompliant)).AsBoolean().Nullable()
                .WithColumn(nameof(BidEvaluation.TaxComplianceStatus)).AsString(200).Nullable()
                .WithColumn(nameof(BidEvaluation.HasValidBeeCertificate)).AsBoolean().Nullable()
                .WithColumn(nameof(BidEvaluation.IsRestricted)).AsBoolean().Nullable()
                .WithColumn(nameof(BidEvaluation.HasValidBankAccount)).AsBoolean().Nullable()
                .WithColumn(nameof(BidEvaluation.AdministrativeEvaluationDate)).AsDateTime2().Nullable()
                .WithColumn(nameof(BidEvaluation.TechnicalEvaluationDate)).AsDateTime2().Nullable()
                .WithColumn(nameof(BidEvaluation.ContractVerificationDate)).AsDateTime2().Nullable()
                .WithColumn(nameof(BidEvaluation.PricingEvaluationDate)).AsDateTime2().Nullable()
                .WithColumn(nameof(BidEvaluation.AdminFailureReasons)).AsString(2000).Nullable()
                .WithColumn(nameof(BidEvaluation.TechnicalFailureReasons)).AsString(2000).Nullable()
                .WithColumn(nameof(BidEvaluation.ContractFailureReasons)).AsString(2000).Nullable();
        }

        #endregion
    }
}
