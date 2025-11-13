using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Data.Migrations;

[NopMigration("2025/10/17 12:00:00:0000000", "SITA Core Required Document Types schema", MigrationProcessType.Installation)]
public class RequiredDocumentTypesSchemaMigration : Migration
{
    public override void Up()
    {

        var tableName = NameCompatibilityManager.GetTableName(typeof(RequiredDocumentType));
        if (!Schema.Table("RequiredDocumentType").Exists())
        {
            // Create the RequiredDocumentType table
            Create.TableFor<RequiredDocumentType>();

            // Insert the default required document types
            InsertDefaultDocumentTypes();
        }

    }

    private void InsertDefaultDocumentTypes()
    {
        var documentTypes = new[]
        {
            new { DocumentKey = "cipc-registration-documents", DisplayName = "CIPC Registration Documents", Category = "Business", IsCommonlyRequired = true, DisplayOrder = 1 },
            new { DocumentKey = "b-bbee-certificates-sworn-affidavit", DisplayName = "B-BBEE Certificates/Sworn Affidavit", Category = "Compliance", IsCommonlyRequired = true, DisplayOrder = 2 },
            new { DocumentKey = "south-african-identification-document", DisplayName = "South African Identification Document", Category = "Identity", IsCommonlyRequired = true, DisplayOrder = 3 },
            new { DocumentKey = "letter-doctor-confirming-disability", DisplayName = "Letter from the Doctor Confirming Disability", Category = "Special Requirements", IsCommonlyRequired = false, DisplayOrder = 4 },
            new { DocumentKey = "proof-residence-municipal-bill", DisplayName = "Proof of Residence in the form of a Municipal Bill", Category = "Identity", IsCommonlyRequired = true, DisplayOrder = 5 },
            new { DocumentKey = "letter-recognized-council-business-address", DisplayName = "Letter from the Recognized Council confirming the business address of the bidder", Category = "Business", IsCommonlyRequired = true, DisplayOrder = 6 },
            new { DocumentKey = "other-relevant-documents", DisplayName = "Other relevant Documents", Category = "Other", IsCommonlyRequired = false, DisplayOrder = 7 }
        };

        var now = DateTime.UtcNow;

        foreach (var docType in documentTypes)
        {
            // Use lowercase table name to match MySQL's case handling
            Insert.IntoTable("requireddocumenttype")
                .Row(new
                {
                    DocumentKey = docType.DocumentKey,
                    DisplayName = docType.DisplayName,
                    Description = (string)null,
                    IsActive = true,
                    IsSystemDefined = true,
                    DisplayOrder = docType.DisplayOrder,
                    Category = docType.Category,
                    IsCommonlyRequired = docType.IsCommonlyRequired,
                    CreatedOnUtc = now,
                    UpdatedOnUtc = now,
                    CreatedByCustomerId = (int?)null
                });
        }
    }

    public override void Down()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(RequiredDocumentType));
        if (Schema.Table("RequiredDocumentType").Exists())
        {
            // Drop the RequiredDocumentType table
            Delete.Table("RequiredDocumentType");
        }
    }
}
