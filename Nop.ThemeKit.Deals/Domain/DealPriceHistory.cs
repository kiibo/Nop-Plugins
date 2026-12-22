using Nop.Core;

namespace Nop.Plugin.ThemeKit.Deals.Domain;

/// <summary>
/// A price observation for a deal, written by the deal validator
/// (manual verification, store product match or a supplier / data source).
/// </summary>
public class DealPriceHistory : BaseEntity
{
    public int DealId { get; set; }

    /// <summary>Verified deal price.</summary>
    public decimal Price { get; set; }

    /// <summary>Original (list) price before the discount.</summary>
    public decimal OriginalPrice { get; set; }

    public DateTime RecordedOnUtc { get; set; } = DateTime.UtcNow;

    /// <summary>Who verified the price: "manual", "store-product", a supplier or data source name.</summary>
    public string VerificationSource { get; set; } = string.Empty;
}
