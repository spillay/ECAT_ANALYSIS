using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Data.Mapping
{
    /// <summary>
    /// Represents an entity builder for PreferentialGoalType entity
    /// </summary>
    public partial class PreferentialGoalTypeBuilder : NopEntityBuilder<PreferentialGoalType>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            // Use lowercase table name to match MySQL's case-insensitive behavior
            table.InSchema("dbo").WithColumn(nameof(PreferentialGoalType.GoalKey))
                .AsString(200).NotNullable()
            .WithColumn(nameof(PreferentialGoalType.DisplayName))
                .AsString(500).NotNullable()
            .WithColumn(nameof(PreferentialGoalType.Description))
                .AsString(1000).Nullable()
            .WithColumn(nameof(PreferentialGoalType.CreatedByCustomerId))
                .AsInt32().Nullable();
        }

        #endregion
    }
}
