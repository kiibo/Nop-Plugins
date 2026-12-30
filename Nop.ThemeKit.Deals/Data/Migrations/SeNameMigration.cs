using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// → 5.00.5: adds the SEO slug column (SeName) to existing installations.
/// <para>
/// Marked as <see cref="MigrationProcessType.NoMatter"/> on purpose: the plugin uninstall
/// keeps the data tables, so on a re-install the tables already exist in the OLD schema and
/// <c>CreateTableIfNotExists</c> does not add new columns — an install-only schema migration
/// would then crash on the SeName index ("Key column 'SeName' doesn't exist") and Update
/// migrations are normally marked as applied WITHOUT running during installation. Running in
/// both processes keeps every path correct (fresh install: the column already exists and
/// everything is skipped; re-install / update: the column and index are added here).
/// Existing rows are backfilled lazily: every deal gets its slug generated and saved the
/// first time it is read by the collector / publisher services or requested through its
/// legacy /deal/{id} URL, so no cross-database data migration is required.
/// </para>
/// </summary>
[NopMigration("2026-12-30 12:00:00", "ThemeKit.Deals SEO slug")]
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
