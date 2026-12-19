using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.RichProductReview.Domain;

namespace Nop.Plugin.ThemeKit.RichProductReview.Data.Migrations;

/// <summary>Creates the picture link table on installation.</summary>
[NopMigration("2026-12-20 00:00:00", "ThemeKit.RichProductReview schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<RichProductReviewPicture>();

        var tableName = NameCompatibilityManager.GetTableName(typeof(RichProductReviewPicture));

        if (!Schema.Table(tableName).Index("IX_TK_RPR_ReviewPicture_Review").Exists())
        {
            Create.Index("IX_TK_RPR_ReviewPicture_Review").OnTable(tableName)
                .OnColumn(nameof(RichProductReviewPicture.ProductReviewId)).Ascending();
        }

        if (!Schema.Table(tableName).Index("IX_TK_RPR_ReviewPicture_Customer").Exists())
        {
            Create.Index("IX_TK_RPR_ReviewPicture_Customer").OnTable(tableName)
                .OnColumn(nameof(RichProductReviewPicture.CustomerId)).Ascending();
        }
    }

    public override void Down()
    {
    }
}
