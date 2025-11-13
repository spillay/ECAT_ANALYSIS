using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.SITA.BuyerManager.Models;

namespace Nop.Plugin.SITA.BuyerManager.Data
{
	public class BuyerManagerMappingBuilder : NopEntityBuilder<BuyerManagerMapping>
	{
		public override void MapEntity(CreateTableExpressionBuilder table)
		{
			table
				.WithColumn(nameof(BuyerManagerMapping.BuyerId)).AsInt32().NotNullable()
				.WithColumn(nameof(BuyerManagerMapping.ManagerId)).AsInt32().Nullable()
				.WithColumn(nameof(BuyerManagerMapping.DepartmentId)).AsInt32().NotNullable();
		}
	}
}
