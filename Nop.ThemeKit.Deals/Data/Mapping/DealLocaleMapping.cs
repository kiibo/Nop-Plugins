using FluentMigrator.Builders.Create.Table;
using Nop.Data.Mapping;
using Nop.Data.Mapping.Builders;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Data.Mapping;

public class DealLocaleBuilder : NopEntityBuilder<DealLocale>
{
    public override void MapEntity(CreateTableExpressionBuilder table)
    {
        table
            .WithColumn(nameof(DealLocale.DealId)).AsInt32().NotNullable()
            .WithColumn(nameof(DealLocale.LanguageId)).AsInt32().NotNullable()
            .WithColumn(nameof(DealLocale.ProductName)).AsString(400).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(DealLocale.Description)).AsString(4000).NotNullable().WithDefaultValue("")
            .WithColumn(nameof(DealLocale.BuyButtonText)).AsString(100).NotNullable().WithDefaultValue("");
    }
}
