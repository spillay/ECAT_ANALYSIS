using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents an RFQ questionnaire mapping configuration
    /// </summary>
    public partial class RFQQuestionnaireBuilder : NopEntityBuilder<RFQQuestionnaire>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(RFQQuestionnaire.Name)).AsString(200).NotNullable()
                .WithColumn(nameof(RFQQuestionnaire.Description)).AsString(1000).Nullable()
                .WithColumn(nameof(RFQQuestionnaire.QuestionnaireType)).AsString(50).NotNullable()
                .WithColumn(nameof(RFQQuestionnaire.Version)).AsString(20).NotNullable()
                .WithColumn(nameof(RFQQuestionnaire.Instructions)).AsString(int.MaxValue).Nullable()
                .WithColumn(nameof(RFQQuestionnaire.CategoryTags)).AsString(500).Nullable()
                .WithColumn(nameof(RFQQuestionnaire.CreatedByCustomerId)).AsInt32().ForeignKey<Customer>();
        }

        #endregion
    }
}
