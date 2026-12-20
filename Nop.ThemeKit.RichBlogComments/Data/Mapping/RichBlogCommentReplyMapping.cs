using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Data.Mapping;

public class RichBlogCommentReplyCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(RichBlogCommentReply)] = RichBlogCommentDefaults.RepliesTableName
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class RichBlogCommentReplyBuilder : NopEntityBuilder<RichBlogCommentReply>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RichBlogCommentReply.BlogCommentId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.AuthorName)).AsString(256).NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.ReplyText)).AsString(2000).NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.IsAdminReply)).AsBoolean().NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.IsApproved)).AsBoolean().NotNullable()
            .WithColumn(nameof(RichBlogCommentReply.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
