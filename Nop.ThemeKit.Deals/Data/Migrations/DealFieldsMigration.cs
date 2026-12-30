using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// 5.00.8 → 5.01.0: adds Price, OriginalPrice, CategoryName and BuyButtonText to existing
/// installations. Runs on install AND update (NoMatter) with Exists() guards — see the
/// "数据库迁移" notes in the README for why this must not be an Update-only migration.
/// </summary>
[NopMigration("2026-12-31 00:00:00", "ThemeKit.Deals price / category / button fields")]
public class DealFieldsMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(Deal));

        if (!Schema.Table(tableName).Column(nameof(Deal.Price)).Exists())
            Alter.Table(tableName).AddColumn(nameof(Deal.Price)).AsDecimal(18, 2).Nullable().WithDefaultValue(0);

        if (!Schema.Table(tableName).Column(nameof(Deal.OriginalPrice)).Exists())
            Alter.Table(tableName).AddColumn(nameof(Deal.OriginalPrice)).AsDecimal(18, 2).Nullable().WithDefaultValue(0);

        if (!Schema.Table(tableName).Column(nameof(Deal.CategoryName)).Exists())
        {
            Alter.Table(tableName).AddColumn(nameof(Deal.CategoryName)).AsString(100).Nullable().WithDefaultValue("");
            Update.Table(tableName).Set(new { CategoryName = string.Empty }).AllRows();
        }

        if (!Schema.Table(tableName).Column(nameof(Deal.BuyButtonText)).Exists())
        {
            Alter.Table(tableName).AddColumn(nameof(Deal.BuyButtonText)).AsString(100).Nullable().WithDefaultValue("");
            Update.Table(tableName).Set(new { BuyButtonText = string.Empty }).AllRows();
        }
    }

    public override void Down()
    {
    }
}
