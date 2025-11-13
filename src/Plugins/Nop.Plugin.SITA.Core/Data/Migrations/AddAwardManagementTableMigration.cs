using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Data.Migrations
{
    [NopMigration("2025/10/31 12:00:00:0000000", "SITA Core create AwardManagement table", MigrationProcessType.Update)]
    public class AddAwardManagementTableMigration : Migration
    {
        public override void Up()
        {
            var tableName = NameCompatibilityManager.GetTableName(typeof(AwardManagement));
            var tableName1 = NameCompatibilityManager.GetTableName(typeof(RfqAwardNotification));

            if (!Schema.Table(tableName).Exists())
            {
                Create.TableFor<AwardManagement>();
                Alter.Table(tableName).AlterColumn("CreatedOnUtc").AsDateTime2().WithDefaultValue(SystemMethods.CurrentUTCDateTime);
            }

            if (!Schema.Table(tableName1).Exists())
            {
                Create.TableFor<RfqAwardNotification>();
            }
        }

        public override void Down()
        {
            var tableName = NameCompatibilityManager.GetTableName(typeof(AwardManagement));
            if (Schema.Table(tableName).Exists())
            {
                Delete.Table(tableName);
            }

            var tableName1 = NameCompatibilityManager.GetTableName(typeof(RfqAwardNotification));
            if (Schema.Table(tableName1).Exists())
            {
                Delete.Table(tableName1);
            }
        }
    }
}