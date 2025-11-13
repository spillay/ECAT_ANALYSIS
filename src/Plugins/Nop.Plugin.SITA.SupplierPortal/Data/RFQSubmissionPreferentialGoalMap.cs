using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents a RFQSubmissionPreferentialGoal mapping configuration
    /// </summary>
    public partial class RFQSubmissionPreferentialGoalBuilder : NopEntityBuilder<RFQSubmissionPreferentialGoal>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            // Set table name and columns
            table.WithColumn(nameof(RFQSubmissionPreferentialGoal.Id))
                .AsInt32()
                .PrimaryKey()
                .Identity()

            // Foreign key to RFQSubmission
            .WithColumn(nameof(RFQSubmissionPreferentialGoal.RFQSubmissionId))
                .AsInt32()
                .NotNullable()

            // Foreign key to PreferentialGoal
            .WithColumn(nameof(RFQSubmissionPreferentialGoal.PreferentialGoalId))
                .AsInt32()
                .NotNullable()

            // Claimed points
            .WithColumn(nameof(RFQSubmissionPreferentialGoal.ClaimedPoints))
                .AsInt32()
                .NotNullable()

            // Optional evidence file
            .WithColumn(nameof(RFQSubmissionPreferentialGoal.DownloadId))
                .AsInt32()
                .Nullable()

            // Submission timestamp
            .WithColumn(nameof(RFQSubmissionPreferentialGoal.SubmittedOnUtc))
                .AsDateTime2()
                .NotNullable();
        }

        #endregion
    }
}
