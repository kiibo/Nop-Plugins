using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.RichComment.Domain;

namespace Nop.Plugin.ThemeKit.RichComment.Data.Migrations;

/// <summary>Creates the picture link table on installation.</summary>
[NopMigration("2026-12-17 00:00:00", "ThemeKit.RichComment schema", MigrationProcessType.Installation)]
public class SchemaMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<RichCommentPicture>();

        var tableName = NameCompatibilityManager.GetTableName(typeof(RichCommentPicture));

        if (!Schema.Table(tableName).Index("IX_TK_RC_CommentPicture_Comment").Exists())
        {
            Create.Index("IX_TK_RC_CommentPicture_Comment").OnTable(tableName)
                .OnColumn(nameof(RichCommentPicture.CommentType)).Ascending()
                .OnColumn(nameof(RichCommentPicture.CommentId)).Ascending();
        }

        if (!Schema.Table(tableName).Index("IX_TK_RC_CommentPicture_Customer").Exists())
        {
            Create.Index("IX_TK_RC_CommentPicture_Customer").OnTable(tableName)
                .OnColumn(nameof(RichCommentPicture.CustomerId)).Ascending();
        }
    }

    public override void Down()
    {
    }
}
