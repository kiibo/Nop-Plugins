using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// 5.00.1 → 5.00.2: adds the product image column to existing installations.
/// <para>
/// Marked as <see cref="MigrationProcessType.NoMatter"/> (runs on install AND update): the
/// uninstall keeps the data tables, so when the tables were created by a pre-5.00.2 version,
/// a re-install finds them in the old schema and <c>CreateTableIfNotExists</c> does not add
/// the column — this migration then adds it. Fresh installations already create the column
/// through the entity builder and the guards below turn this migration into a no-op.
/// </para>
/// </summary>
[NopMigration("2026-12-23 01:00:00", "ThemeKit.Deals product image")]
public class ImageUrlMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(Deal));

        if (!Schema.Table(tableName).Column(nameof(Deal.ImageUrl)).Exists())
        {
            Alter.Table(tableName).AddColumn(nameof(Deal.ImageUrl)).AsString(1000).Nullable();
            Update.Table(tableName).Set(new { ImageUrl = string.Empty }).AllRows();
        }
    }

    public override void Down()
    {
    }
}
