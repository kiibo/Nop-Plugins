using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// 5.00.1 → 5.00.2: adds the product image column to existing installations.
/// <para>
/// Fresh installations already create the column through the entity builder
/// (this migration is marked as applied on install). Existing installations run it
/// automatically after the plugin files are updated (nopCommerce detects the new
/// plugin version on application start and applies Update migrations).
/// </para>
/// </summary>
[NopMigration("2026-12-23 01:00:00", "ThemeKit.Deals product image", MigrationProcessType.Update)]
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
