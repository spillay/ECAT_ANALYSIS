using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Migrations;
using Nop.Plugin.SITA.BuyerManager.Domain;

namespace Nop.Plugin.SITA.BuyerManager.Migrations
{
	[NopMigration("2025/11/02 12:00:00", "SITA BuyerManager: Create SitaDepartments table", MigrationProcessType.Installation)]
	public class BuyerManagerMigration : AutoReversingMigration
	{
		public override void Up()
		{
			if (!Schema.Table(nameof(SitaDepartment)).Exists())
			{
				Create.TableFor<SitaDepartment>();
			}
		}
	}
}
