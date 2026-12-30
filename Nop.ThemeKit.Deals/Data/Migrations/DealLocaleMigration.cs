using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// → 5.02.0: creates the per-language deal content table on existing installations.
/// NoMatter (runs on install and update) with Exists() guards — see the README notes
/// on database migrations.
/// </summary>
[NopMigration("2026-12-31 12:00:00", "ThemeKit.Deals deal locale table")]
public class DealLocaleMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(DealLocale));

        if (!Schema.Table(tableName).Exists())
        {
            Create.Table(tableName)
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()
                .WithColumn(nameof(DealLocale.DealId)).AsInt32().NotNullable()
                .WithColumn(nameof(DealLocale.LanguageId)).AsInt32().NotNullable()
                .WithColumn(nameof(DealLocale.ProductName)).AsString(400).NotNullable().WithDefaultValue("")
                .WithColumn(nameof(DealLocale.Description)).AsString(4000).NotNullable().WithDefaultValue("")
                .WithColumn(nameof(DealLocale.BuyButtonText)).AsString(100).NotNullable().WithDefaultValue("");
        }

        if (!Schema.Table(tableName).Index("IX_TK_Deals_DealLocale_DealId").Exists())
            Create.Index("IX_TK_Deals_DealLocale_DealId").OnTable(tableName)
                .OnColumn(nameof(DealLocale.DealId)).Ascending()
                .OnColumn(nameof(DealLocale.LanguageId)).Ascending();
    }

    public override void Down()
    {
    }
}
