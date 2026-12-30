using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// → 5.04.0: adds SourceSite / SourceDealId used by the site-to-site deal sync to
/// de-duplicate imported deals. NoMatter + Exists() guards (see README migration notes).
/// </summary>
[NopMigration("2027-01-01 00:00:00", "ThemeKit.Deals site sync fields")]
public class SyncFieldsMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(Deal));

        if (!Schema.Table(tableName).Column(nameof(Deal.SourceSite)).Exists())
        {
            Alter.Table(tableName).AddColumn(nameof(Deal.SourceSite)).AsString(200).Nullable().WithDefaultValue("");
            Update.Table(tableName).Set(new { SourceSite = string.Empty }).AllRows();
        }

        if (!Schema.Table(tableName).Column(nameof(Deal.SourceDealId)).Exists())
            Alter.Table(tableName).AddColumn(nameof(Deal.SourceDealId)).AsInt32().Nullable().WithDefaultValue(0);
    }

    public override void Down()
    {
    }
}
