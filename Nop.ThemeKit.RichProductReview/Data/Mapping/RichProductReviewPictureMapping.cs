using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.RichProductReview.Domain;

namespace Nop.Plugin.ThemeKit.RichProductReview.Data.Mapping;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(RichProductReviewPicture)] = RichProductReviewDefaults.PicturesTableName
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class RichProductReviewPictureBuilder : NopEntityBuilder<RichProductReviewPicture>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(RichProductReviewPicture.ProductReviewId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichProductReviewPicture.CustomerId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichProductReviewPicture.PictureId)).AsInt32().NotNullable()
            .WithColumn(nameof(RichProductReviewPicture.IsApproved)).AsBoolean().NotNullable()
            .WithColumn(nameof(RichProductReviewPicture.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
