using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents an RFQ question option mapping configuration
    /// </summary>
    public partial class RFQQuestionOptionBuilder : NopEntityBuilder<RFQQuestionOption>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(RFQQuestionOption.OptionValue)).AsString(100).NotNullable()
                .WithColumn(nameof(RFQQuestionOption.OptionText)).AsString(300).NotNullable()
                .WithColumn(nameof(RFQQuestionOption.TriggerAction)).AsString(500).Nullable()
                .WithColumn(nameof(RFQQuestionOption.RFQQuestionId)).AsInt32().ForeignKey<RFQQuestion>();
        }

        #endregion
    }
}
