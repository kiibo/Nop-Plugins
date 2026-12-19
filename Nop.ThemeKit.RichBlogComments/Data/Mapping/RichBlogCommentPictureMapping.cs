using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Data.Mapping;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(RichBlogCommentPicture)] = RichBlogCommentDefaults.PicturesTableName
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class RichBlogCommentPictureBuilder : NopEntityBuilder<RichBlogCommentPicture>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RichBlogCommentPicture.BlogCommentId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichBlogCommentPicture.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichBlogCommentPicture.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichBlogCommentPicture.IsApproved)).AsBoolean().NotNullable()
            .WithColumn(nameof(RichBlogCommentPicture.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
