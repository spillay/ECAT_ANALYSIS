using FluentMigrator;
using Nop.Data.Migrations;
using Nop.Plugin.Custom.VendorAwardLetter.Models;

namespace Nop.Plugin.Custom.VendorAwardLetter.Data
{
    [NopMigration("2025-02-23 00:00:00", "Vendor Award Letter Table", MigrationProcessType.Installation)]
    public class VendorAwardLetterMigration : AutoReversingMigration
    {
        public override void Up()
        {
            Create.Table(nameof(VendorAwardLetterRecord)) 
                .WithColumn("Id").AsInt32().PrimaryKey().Identity() 
                .WithColumn(nameof(VendorAwardLetterRecord.FileName)).AsString(255).NotNullable()
                .WithColumn(nameof(VendorAwardLetterRecord.FilePath)).AsString(500).NotNullable()
                .WithColumn(nameof(VendorAwardLetterRecord.ContentType)).AsString(255).NotNullable()
                .WithColumn(nameof(VendorAwardLetterRecord.UploadedOn)).AsDateTime().NotNullable()
                .WithColumn(nameof(VendorAwardLetterRecord.MaaaNumber)).AsString(45).NotNullable()
                .WithColumn(nameof(VendorAwardLetterRecord.Company)).AsString(1000).NotNullable();
        }
    }
}
