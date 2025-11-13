using FluentMigrator;
using Nop.Data.Migrations;

namespace Nop.Plugin.SITA.Core.Data.Migrations
{
    [NopMigration("2025/10/25 12:00:00:0000000", "SITA Core remove supplier award tracking columns from Customer", MigrationProcessType.Update)]
    public class RemoveSupplierAwardColumnsMigration : Migration
    {
        public override void Up()
        {
            if (Schema.Table("Customer").Column("IsPreferredSupplier").Exists())
            {
                Delete.Column("IsPreferredSupplier")
                    .FromTable("Customer");
            }

            if (Schema.Table("Customer").Column("PerformanceRating").Exists())
            {
                Delete.Column("PerformanceRating")
                    .FromTable("Customer");
            }

            if (Schema.Table("Customer").Column("TotalAwardValue").Exists())
            {
                Delete.Column("TotalAwardValue")
                    .FromTable("Customer");
            }

            if (Schema.Table("Customer").Column("LastAwardDateUtc").Exists())
            {
                Delete.Column("LastAwardDateUtc")
                    .FromTable("Customer");
            }

            if (Schema.Table("Customer").Column("AwardCount").Exists())
            {
                Delete.Column("AwardCount")
                    .FromTable("Customer");
            }
        }

        public override void Down()
        {
            
        }
    }
}