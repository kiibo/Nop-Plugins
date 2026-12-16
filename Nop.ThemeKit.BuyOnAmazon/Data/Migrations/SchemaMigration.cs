using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Domain;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Data.Migrations;

/// <summary>Creates the TK_BA_ProductLink table on installation.</summary>
[NopMigration("2026-11-02 00:00:00", "ThemeKit.BuyOnAmazon schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<AmazonProductLink>();

        if (!Schema.Table(NameCompatibilityManager.GetTableName(typeof(AmazonProductLink))).Index("IX_TK_BA_ProductLink_ProductId").Exists())
        {
            Create.Index("IX_TK_BA_ProductLink_ProductId").OnTable(NameCompatibilityManager.GetTableName(typeof(AmazonProductLink)))
                .OnColumn(nameof(AmazonProductLink.ProductId)).Ascending().WithOptions().Unique();
        }
    }

    public override void Down()
    {
    }
}
