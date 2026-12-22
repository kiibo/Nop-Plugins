using Nop.Core.Domain.Catalog;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Module 2 — Deal Validator: product matching, ASIN checks, deal verification and
/// the validity management checks (start / expire date windows).
/// </summary>
public interface IDealValidationService
{
    /// <summary>Runs every check over the deal and returns the full checklist.</summary>
    Task<IList<ValidationCheckModel>> ValidateAsync(Deal deal);

    /// <summary>Product matching: finds store products matching the search term (name, SKU, MPN, ASIN).</summary>
    Task<IList<ProductMatchModel>> MatchProductsAsync(string? searchTerm, int count = 10);

    /// <summary>
    /// Records a price verification row for the deal from a matched store product
    /// (price / old price, verification source "store-product").
    /// </summary>
    Task<DealPriceHistory> RecordProductPriceAsync(Deal deal, Product product);
}
