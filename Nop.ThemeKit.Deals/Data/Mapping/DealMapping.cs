using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Mapping;

public class NameCompatibility : INameCompatibility
{
    public Dictionary<Type, string> TableNames => new()
    {
        [typeof(Deal)] = DealsDefaults.DealsTableName,
        [typeof(DealPriceHistory)] = DealsDefaults.PriceHistoryTableName,
        [typeof(DealClick)] = DealsDefaults.ClicksTableName,
        [typeof(DealLocale)] = DealsDefaults.DealLocaleTableName
    };

    public Dictionary<(Type, string), string> ColumnName => new();
}

public class DealBuilder : NopEntityBuilder<Deal>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(Deal.Asin)).AsString(16).NotNullable()
            .WithColumn(nameof(Deal.ProductName)).AsString(400).NotNullable()
            .WithColumn(nameof(Deal.Price)).AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn(nameof(Deal.OriginalPrice)).AsDecimal(18, 2).NotNullable().WithDefaultValue(0)
            .WithColumn(nameof(Deal.CategoryName)).AsString(100).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(Deal.BuyButtonText)).AsString(100).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(Deal.SourceSite)).AsString(200).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(Deal.SourceDealId)).AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn(nameof(Deal.SeName)).AsString(400).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(Deal.ImageUrl)).AsString(1000).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(Deal.Description)).AsString(4000).NotNullable()
            .WithColumn(nameof(Deal.CategoryId)).AsInt32().NotNullable()
            .WithColumn(nameof(Deal.AmazonUrl)).AsString(1000).NotNullable()
            .WithColumn(nameof(Deal.AffiliateUrl)).AsString(1000).NotNullable()
            .WithColumn(nameof(Deal.DiscountType)).AsInt32().NotNullable()
            .WithColumn(nameof(Deal.DiscountPercent)).AsDecimal(5, 2).NotNullable()
            .WithColumn(nameof(Deal.CouponCode)).AsString(100).NotNullable()
            .WithColumn(nameof(Deal.Source)).AsString(100).NotNullable()
            .WithColumn(nameof(Deal.Status)).AsInt32().NotNullable()
            .WithColumn(nameof(Deal.StartDate)).AsDateTime().NotNullable()
            .WithColumn(nameof(Deal.ExpireDate)).AsDateTime().NotNullable()
            .WithColumn(nameof(Deal.CreatedOnUtc)).AsDateTime().NotNullable();
    }
}
