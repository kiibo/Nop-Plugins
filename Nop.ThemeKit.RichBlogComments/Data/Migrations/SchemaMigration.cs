using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Data.Migrations;

/// <summary>Creates the picture link table on installation.</summary>
[NopMigration("2026-12-19 00:00:00", "ThemeKit.RichBlogComments schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<RichBlogCommentPicture>();

        var tableName = NameCompatibilityManager.GetTableName(typeof(RichBlogCommentPicture));

        if (!Schema.Table(tableName).Index("IX_TK_RBC_CommentPicture_Comment").Exists())
        {
            Create.Index("IX_TK_RBC_CommentPicture_Comment").OnTable(tableName)
                .OnColumn(nameof(RichBlogCommentPicture.BlogCommentId)).Ascending();
        }

        if (!Schema.Table(tableName).Index("IX_TK_RBC_CommentPicture_Customer").Exists())
        {
            Create.Index("IX_TK_RBC_CommentPicture_Customer").OnTable(tableName)
                .OnColumn(nameof(RichBlogCommentPicture.CustomerId)).Ascending();
        }
    }

    public override void Down()
    {
    }
}
