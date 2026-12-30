using FluentMigrator;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Migrations;

/// <summary>
/// → 5.03.2: the purchase link is unified into AffiliateUrl (it may point to Amazon,
/// Woot or any other store); AmazonUrl is deprecated but its column is kept for
/// compatibility. Moves the purchase link of legacy rows over so the buy button keeps
/// working. NoMatter (runs on install and update) and idempotent — the WHERE clause
/// only touches rows whose AffiliateUrl is still empty.
/// </summary>
[NopMigration("2026-12-31 18:00:00", "ThemeKit.Deals unify purchase link into AffiliateUrl")]
public class UrlConsolidationMigration : Migration
{
    public override void Up()
    {
        var tableName = NameCompatibilityManager.GetTableName(typeof(Deal));

        if (!Schema.Table(tableName).Column(nameof(Deal.AmazonUrl)).Exists()
            || !Schema.Table(tableName).Column(nameof(Deal.AffiliateUrl)).Exists())
            return;

        // identifier quoting differs per database — one statement per provider family
        IfDatabase("SqlServer", "SqlAzure").Execute.Sql(
            $"UPDATE [{tableName}] SET [AffiliateUrl] = [AmazonUrl] WHERE ([AffiliateUrl] IS NULL OR [AffiliateUrl] = '') AND [AmazonUrl] IS NOT NULL AND [AmazonUrl] <> ''");

        IfDatabase("MySql").Execute.Sql(
            $"UPDATE `{tableName}` SET `AffiliateUrl` = `AmazonUrl` WHERE (`AffiliateUrl` IS NULL OR `AffiliateUrl` = '') AND `AmazonUrl` IS NOT NULL AND `AmazonUrl` <> ''");

        IfDatabase("PostgreSQL").Execute.Sql(
            $"UPDATE \"{tableName}\" SET \"AffiliateUrl\" = \"AmazonUrl\" WHERE (\"AffiliateUrl\" IS NULL OR \"AffiliateUrl\" = '') AND \"AmazonUrl\" IS NOT NULL AND \"AmazonUrl\" <> ''");

        IfDatabase("SQLite").Execute.Sql(
            $"UPDATE [{tableName}] SET [AffiliateUrl] = [AmazonUrl] WHERE ([AffiliateUrl] IS NULL OR [AffiliateUrl] = '') AND [AmazonUrl] IS NOT NULL AND [AmazonUrl] <> ''");
    }

    public override void Down()
    {
    }
}
