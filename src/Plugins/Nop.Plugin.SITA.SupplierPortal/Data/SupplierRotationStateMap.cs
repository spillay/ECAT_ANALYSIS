using FluentMigrator.Builders.Create.Table;
using Nop.Core.Domain.Customers;
using Nop.Data.Extensions;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.SupplierPortal.Domain;

namespace Nop.Plugin.SITA.SupplierPortal.Data
{
    /// <summary>
    /// Represents a supplier rotation state mapping configuration
    /// </summary>
    public partial class SupplierRotationStateBuilder : NopEntityBuilder<SupplierRotationState>
    {
        #region Methods

        /// <summary>
        /// Apply entity configuration
        /// </summary>
        /// <param name="table">Create table expression builder</param>
        public override void MapEntity(CreateTableExpressionBuilder table)
        {
            table
                .WithColumn(nameof(SupplierRotationState.ProvinceId)).AsInt32().NotNullable().Unique()
                .WithColumn(nameof(SupplierRotationState.LastSelectedSupplierIds)).AsString(1000).Nullable()
                .WithColumn(nameof(SupplierRotationState.LastRotationDateUtc)).AsDateTime().NotNullable()
                .WithColumn(nameof(SupplierRotationState.RotationCount)).AsInt32().NotNullable()
                .WithColumn(nameof(SupplierRotationState.CreatedOnUtc)).AsDateTime().NotNullable()
                .WithColumn(nameof(SupplierRotationState.UpdatedOnUtc)).AsDateTime().NotNullable();
        }

        #endregion
    }
}