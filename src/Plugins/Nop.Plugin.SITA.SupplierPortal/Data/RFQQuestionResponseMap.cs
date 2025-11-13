using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Core.Domain.Media;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents an RFQ question response mapping configuration
    /// </summary>
    public partial class RFQQuestionResponseBuilder : NopEntityBuilder<RFQQuestionResponse>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(RFQQuestionResponse.ContextType)).AsString(50).NotNullable()
                .WithColumn(nameof(RFQQuestionResponse.ResponseText)).AsString(int.MaxValue).Nullable()
                .WithColumn(nameof(RFQQuestionResponse.Notes)).AsString(1000).Nullable()
                .WithColumn(nameof(RFQQuestionResponse.RFQQuestionnaireId)).AsInt32().ForeignKey<RFQQuestionnaire>()
                .WithColumn(nameof(RFQQuestionResponse.RFQQuestionId)).AsInt32().ForeignKey<RFQQuestion>()
                .WithColumn(nameof(RFQQuestionResponse.FileDownloadId)).AsInt32().Nullable().ForeignKey<Download>()
                .WithColumn(nameof(RFQQuestionResponse.RespondedByCustomerId)).AsInt32().ForeignKey<Customer>();
        }

        #endregion
    }
}
