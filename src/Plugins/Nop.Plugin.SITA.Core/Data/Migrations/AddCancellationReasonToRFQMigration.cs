using FluentMigrator;
using Nop.Data.Migrations;

namespace Nop.Plugin.SITA.Core.Data.Migrations
{
    [NopMigration("2025/10/14 12:00:00:0000000", "SITA Core add CancellationReason to RFQ", MigrationProcessType.Installation)]
    public class AddCancellationReasonToRFQMigration : Migration
    {
        public override void Up()
        {
            if (!Schema.Table("SitaRFQ").Column(nameof(Domain.SitaRFQ.CancellationReason)).Exists())
            {
                Alter.Table("SitaRFQ")
                    .AddColumn(nameof(Domain.SitaRFQ.CancellationReason))
                    .AsString(int.MaxValue)
                    .Nullable();
            }
        }

        public override void Down()
        {
            if (Schema.Table("SitaRFQ").Column(nameof(Domain.SitaRFQ.CancellationReason)).Exists())
            {
                Delete.Column(nameof(Domain.SitaRFQ.CancellationReason))
                    .FromTable("SitaRFQ");
            }
        }
    }
}
