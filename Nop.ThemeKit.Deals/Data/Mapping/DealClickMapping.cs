using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Mapping;

public class DealClickBuilder : NopEntityBuilder<DealClick>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DealClick.DealId)).AsInt32().NotNullable()
            .WithColumn(nameof(DealClick.ClickedOnUtc)).AsDateTime().NotNullable()
            .WithColumn(nameof(DealClick.Referrer)).AsString(1000).NotNullable()
            .WithColumn(nameof(DealClick.Campaign)).AsString(200).NotNullable();
    }
}
