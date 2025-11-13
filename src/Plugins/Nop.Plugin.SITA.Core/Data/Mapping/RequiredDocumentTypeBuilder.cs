using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Data.Mapping
{
    /// <summary>
    /// Represents an entity builder for RequiredDocumentType entity
    /// </summary>
    public partial class RequiredDocumentTypeBuilder : NopEntityBuilder<RequiredDocumentType>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            // Use lowercase table name to match MySQL's case-insensitive behavior
            table.InSchema("dbo").WithColumn(nameof(RequiredDocumentType.DocumentKey))
                .AsString(200).NotNullable()
            .WithColumn(nameof(RequiredDocumentType.DisplayName))
                .AsString(500).NotNullable()
            .WithColumn(nameof(RequiredDocumentType.Description))
                .AsString(1000).Nullable()
            .WithColumn(nameof(RequiredDocumentType.Category))
                .AsString(100).Nullable()
            .WithColumn(nameof(RequiredDocumentType.CreatedByCustomerId))
                .AsInt32().Nullable();
        }

        #endregion
    }
}
