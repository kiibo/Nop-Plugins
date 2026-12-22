using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Mapping;

public class DealPriceHistoryBuilder : NopEntityBuilder<DealPriceHistory>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DealPriceHistory.DealId)).AsInt32().NotNullable()
            .WithColumn(nameof(DealPriceHistory.Price)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(DealPriceHistory.OriginalPrice)).AsDecimal(18, 4).NotNullable()
            .WithColumn(nameof(DealPriceHistory.RecordedOnUtc)).AsDateTime().NotNullable()
            .WithColumn(nameof(DealPriceHistory.VerificationSource)).AsString(100).NotNullable();
    }
}
