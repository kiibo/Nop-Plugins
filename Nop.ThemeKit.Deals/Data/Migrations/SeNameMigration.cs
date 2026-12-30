using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// 5.00.4 → 5.00.5: adds the SEO slug column to existing installations.
/// <para>
/// Fresh installations already create the column through the entity builder
/// (this migration is marked as applied on install). Existing installations run it
/// automatically after the plugin files are updated (nopCommerce detects the new
/// plugin version on application start and applies Update migrations).
/// Existing rows are backfilled lazily: every deal gets its slug generated and saved
/// the first time it is read by the collector / publisher services or requested through
/// its legacy /deal/{id} URL, so no cross-database data migration is required here.
/// </para>
/// </summary>
[NopMigration("2026-12-30 12:00:00", "ThemeKit.Deals SEO slug", MigrationProcessType.Update)]
public class SeNameMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(Deal));

        if (!Schema.Table(tableName).Column(nameof(Deal.SeName)).Exists())
        {
            Alter.Table(tableName).AddColumn(nameof(Deal.SeName)).AsString(400).Nullable().WithDefaultValue("");
            Update.Table(tableName).Set(new { SeName = string.Empty }).AllRows();
        }

        if (!Schema.Table(tableName).Index("IX_TK_Deals_Deal_SeName").Exists())
            Create.Index("IX_TK_Deals_Deal_SeName").OnTable(tableName).OnColumn(nameof(Deal.SeName)).Ascending();
    }

    public override void Down()
    {
    }
}
