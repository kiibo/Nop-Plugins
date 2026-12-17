using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.RichComment.Domain;

namespace Nop.Plugin.ThemeKit.RichComment.Data.Mapping;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(RichCommentPicture)] = RichCommentDefaults.PicturesTableName
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class RichCommentPictureBuilder : NopEntityBuilder<RichCommentPicture>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RichCommentPicture.CommentType)).AsInt32().NotNullable()
            .WithColumn(nameof(RichCommentPicture.CommentId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichCommentPicture.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichCommentPicture.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichCommentPicture.IsApproved)).AsBoolean().NotNullable()
            .WithColumn(nameof(RichCommentPicture.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
