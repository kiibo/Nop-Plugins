using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Domain;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Data.Mapping;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(AmazonProductLink)] = "TK_BA_ProductLink"
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class AmazonProductLinkBuilder : NopEntityBuilder<AmazonProductLink>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(AmazonProductLink.ProductId)).AsInt32().NotNullable()
            .WithColumn(nameof(AmazonProductLink.Url)).AsString(1000).NotNullable()
            .WithColumn(nameof(AmazonProductLink.UpdatedOnUtc)).AsDateTime().NotNullable();
    }
}
