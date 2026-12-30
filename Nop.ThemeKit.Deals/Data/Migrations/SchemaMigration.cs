using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>Creates the three core deal tables on installation.</summary>
[NopMigration("2026-12-22 00:00:00", "ThemeKit.Deals schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        //1. Deal
        this.CreateTableIfNotExists<Deal>();
        var dealTable = NameCompatibilityManager.GetTableName(typeof(Deal));

        CreateDealIndex(dealTable, "IX_TK_Deals_Deal_Asin", nameof(Deal.Asin));

        //the SeName column may be missing when the tables were created by an older plugin
        //version (uninstall keeps the data tables) — the column itself is added by the
        //SeNameMigration (NoMatter, runs on install and update), so only index it when present
        if (Schema.Table(dealTable).Column(nameof(Deal.SeName)).Exists())
            CreateDealIndex(dealTable, "IX_TK_Deals_Deal_SeName", nameof(Deal.SeName));
        CreateDealIndex(dealTable, "IX_TK_Deals_Deal_Status_ExpireDate", nameof(Deal.Status), nameof(Deal.ExpireDate));
        CreateDealIndex(dealTable, "IX_TK_Deals_Deal_CategoryId", nameof(Deal.CategoryId));

        //2. DealPriceHistory
        this.CreateTableIfNotExists<DealPriceHistory>();
        var priceTable = NameCompatibilityManager.GetTableName(typeof(DealPriceHistory));
        CreateDealIndex(priceTable, "IX_TK_Deals_PriceHistory_DealId", nameof(DealPriceHistory.DealId));

        //3. DealClick
        this.CreateTableIfNotExists<DealClick>();
        var clickTable = NameCompatibilityManager.GetTableName(typeof(DealClick));
        CreateDealIndex(clickTable, "IX_TK_Deals_Click_DealId", nameof(DealClick.DealId), nameof(DealClick.ClickedOnUtc));

        //4. DealLocale (per-language deal content)
        this.CreateTableIfNotExists<DealLocale>();
        var localeTable = NameCompatibilityManager.GetTableName(typeof(DealLocale));
        CreateDealIndex(localeTable, "IX_TK_Deals_DealLocale_DealId", nameof(DealLocale.DealId), nameof(DealLocale.LanguageId));
    }

    public override void Down()
    {
    }

    protected virtual void CreateDealIndex(string tableName, string indexName, params string[] columns)
    {
        if (Schema.Table(tableName).Index(indexName).Exists())
            return;

        var expression = Create.Index(indexName).OnTable(tableName).OnColumn(columns[0]).Ascending();
        for (var i = 1; i < columns.Length; i++)
        {
            expression = expression.OnColumn(columns[i]).Ascending();
        }
    }
}
