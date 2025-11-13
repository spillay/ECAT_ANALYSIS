using FluentMigrator;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.SITA.Core.Domain;

namespace Nop.Plugin.SITA.Core.Data.Migrations;

[NopMigration("2025/10/13 12:00:00:0000000", "SITA Core Preferential Goal Types schema", MigrationProcessType.Installation)]
public class PreferentialGoalTypesSchemaMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(PreferentialGoalType));
        if (!Schema.Table("PreferentialGoalType").Exists())
        {
            // Create the PreferentialGoalTypes table
            Create.TableFor<PreferentialGoalType>();

            // Insert the default preferential goal types
            InsertDefaultGoalTypes();
        }
    }

    private void InsertDefaultGoalTypes()
    {
        var goalTypes = new[]
        {
            new { GoalKey = "local-products-rsa", DisplayName = "Local products-RSA", DisplayOrder = 1 },
            new { GoalKey = "local-products-list-regions", DisplayName = "Local products-list of regions-(other option)", DisplayOrder = 2 },
            new { GoalKey = "enterprise-specific-provinces", DisplayName = "Enterprise in specific provinces", DisplayOrder = 3 },
            new { GoalKey = "enterprise-specific-regions", DisplayName = "Enterprise in specific regions (list of regions)-other option", DisplayOrder = 4 },
            new { GoalKey = "hdi-smme-youth", DisplayName = "HDI (Historically disadvantaged individuals), SMME and Youth", DisplayOrder = 5 },
            new { GoalKey = "new-jobs-labor-absorption", DisplayName = "New jobs/intensification of labor absorption", DisplayOrder = 6 },
            new { GoalKey = "eme-qse-black-owned", DisplayName = "EME (Exempted Micro Enterprise) or QSE (Qualifying Small Enterprise) which is at least 51% owned by black people", DisplayOrder = 7 },
            new { GoalKey = "eme-qse-black-youth", DisplayName = "EME or QSE which is at least 51% owned by black youth", DisplayOrder = 8 },
            new { GoalKey = "eme-qse-black-women", DisplayName = "EME or QSE which is at least 51% owned by black women", DisplayOrder = 9 },
            new { GoalKey = "eme-qse-black-disability", DisplayName = "EME or QSE which is at least 51% owned by black people with disability", DisplayOrder = 10 },
            new { GoalKey = "eme-qse-black-other", DisplayName = "EME or QSE which is at least 51% owned by black people (other categories)", DisplayOrder = 11 },
            new { GoalKey = "other-goal", DisplayName = "Other Goal", DisplayOrder = 12 }
        };

        var now = DateTime.UtcNow;

        foreach (var goalType in goalTypes)
        {
            // Use lowercase table name to match MySQL's case handling
            Insert.IntoTable("PreferentialGoalType")
                .Row(new
                {
                    GoalKey = goalType.GoalKey,
                    DisplayName = goalType.DisplayName,
                    Description = (string)null,
                    IsActive = true,
                    IsSystemDefined = true,
                    DisplayOrder = goalType.DisplayOrder,
                    CreatedOnUtc = now,
                    UpdatedOnUtc = now,
                    CreatedByCustomerId = (int?)null
                });
        }
    }

    public override void Down()
    {

        var tableName = NameCompatibilityManager.GetTableName(typeof(PreferentialGoalType));
        if (Schema.Table("PreferentialGoalType").Exists())
        {
            // Drop the PreferentialGoalTypes table
            Delete.Table("preferentialgoaltype");
        }
    }
}