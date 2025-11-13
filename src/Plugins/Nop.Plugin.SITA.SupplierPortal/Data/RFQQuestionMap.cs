using FluentMigrator.Builders.Create.Table;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents an RFQ question mapping configuration
    /// </summary>
    public partial class RFQQuestionBuilder : NopEntityBuilder<RFQQuestion>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(RFQQuestion.QuestionKey)).AsString(100).NotNullable()
                .WithColumn(nameof(RFQQuestion.QuestionText)).AsString(1000).NotNullable()
                .WithColumn(nameof(RFQQuestion.QuestionType)).AsString(50).NotNullable()
                .WithColumn(nameof(RFQQuestion.Category)).AsString(100).Nullable()
                .WithColumn(nameof(RFQQuestion.HelpText)).AsString(500).Nullable()
                .WithColumn(nameof(RFQQuestion.ValidationRules)).AsString(1000).Nullable()
                .WithColumn(nameof(RFQQuestion.ConditionalLogic)).AsString(1000).Nullable()
                .WithColumn(nameof(RFQQuestion.AcceptedFileTypes)).AsString(200).Nullable()
                .WithColumn(nameof(RFQQuestion.RFQQuestionnaireId)).AsInt32().ForeignKey<RFQQuestionnaire>();
        }

        #endregion
    }
}
