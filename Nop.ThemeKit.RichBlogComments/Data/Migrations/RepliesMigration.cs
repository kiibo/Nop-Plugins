using FluentMigrator;
using Nop.Data.Extensions;
using Nop.Data.Mapping;
using Nop.Data.Migrations;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Data.Migrations;

/// <summary>Creates the reply table (comment replies).</summary>
[NopMigration("2026-12-20 01:00:00", "ThemeKit.RichBlogComments replies", MigrationProcessType.Installation)]
public class RepliesMigration : Migration
{
    public override void Up()
    {
        this.CreateTableIfNotExists<RichBlogCommentReply>();

        var tableName = NameCompatibilityManager.GetTableName(typeof(RichBlogCommentReply));

        if (!Schema.Table(tableName).Index("IX_TK_RBC_CommentReply_Comment").Exists())
        {
            Create.Index("IX_TK_RBC_CommentReply_Comment").OnTable(tableName)
                .OnColumn(nameof(RichBlogCommentReply.BlogCommentId)).Ascending();
        }

        if (!Schema.Table(tableName).Index("IX_TK_RBC_CommentReply_Approved").Exists())
        {
            Create.Index("IX_TK_RBC_CommentReply_Approved").OnTable(tableName)
                .OnColumn(nameof(RichBlogCommentReply.IsApproved)).Ascending();
        }
    }

    public override void Down()
    {
    }
}
