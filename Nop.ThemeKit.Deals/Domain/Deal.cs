using Nop.Core;

namespace Nop.Plugin.ThemeKit.Deals.Domain;

/// <summary>
/// A deal (offer) for an Amazon product — collected manually, from an authorized data
/// source or submitted by a supplier through the API.
/// </summary>
public class Deal : BaseEntity
{
    /// <summary>Amazon Standard Identification Number (10 chars, e.g. B01N5G5RNX).</summary>
    public string Asin { get; set; } = string.Empty;

    /// <summary>Product name shown on the generated deal page.</summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Current (deal) price, 0 = not set.</summary>
    public decimal Price { get; set; }

    /// <summary>Original (list) price, 0 = not set. Shown struck through next to the price.</summary>
    public decimal OriginalPrice { get; set; }

    /// <summary>Free-form category name ("大类") used to group deals on the listing page. Empty = Uncategorized.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Custom label of the outbound buy button (e.g. "Go to Woot!"); empty = the store default.</summary>
    public string BuyButtonText { get; set; } = string.Empty;

    /// <summary>
    /// SEO slug of the generated deal page ("{yyyy-MM-dd}-{platform}-{product-name}",
    /// e.g. "2026-12-30-amazon-baseus-picogo-power-bank-5000mah"). Generated once when the
    /// deal is saved and kept stable afterwards so indexed URLs never break.
    /// </summary>
    public string SeName { get; set; } = string.Empty;

    /// <summary>Product image URL (shown on the widget cards and deal pages).</summary>
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>English deal description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Store category used to group the deal on the listing page (0 = uncategorized).</summary>
    public int CategoryId { get; set; }

    /// <summary>DEPRECATED (kept only for old rows): the purchase link is <see cref="AffiliateUrl"/>, which may point to Amazon, Woot or any other store.</summary>
    public string AmazonUrl { get; set; } = string.Empty;

    /// <summary>Purchase link of the deal — an affiliate / tracking URL to Amazon, Woot or any other store.</summary>
    public string AffiliateUrl { get; set; } = string.Empty;

    /// <summary>Host of the site this deal was imported from (empty = created locally). Used to de-duplicate re-imports.</summary>
    public string SourceSite { get; set; } = string.Empty;

    /// <summary>Id the deal had on the source site (0 = created locally). Used together with SourceSite to de-duplicate re-imports.</summary>
    public int SourceDealId { get; set; }

    /// <summary>How the price is reduced, see <see cref="Deals.DealDiscountType"/>.</summary>
    public int DiscountType { get; set; }

    /// <summary>Discount in percent (0-100) when the type is percent off.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Coupon code the shopper has to enter (when the type is coupon).</summary>
    public string CouponCode { get; set; } = string.Empty;

    /// <summary>Where the deal came from: "manual", an authorized data source or a supplier name.</summary>
    public string Source { get; set; } = string.Empty;

    /// <summary>Lifecycle status, see <see cref="Deals.DealStatus"/>.</summary>
    public int Status { get; set; }

    /// <summary>The deal is only visible from this date on (UTC).</summary>
    public DateTime StartDate { get; set; }

    /// <summary>The deal expires at this date (UTC).</summary>
    public DateTime ExpireDate { get; set; }

    public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
}
