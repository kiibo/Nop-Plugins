namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>Shared card of one deal (widget + listing + category pages).</summary>
public class DealCardModel
{
    public int Id { get; set; }
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;

    /// <summary>Product image URL (empty = placeholder).</summary>
    public string ImageUrl { get; set; } = string.Empty;

    public string ShortDescription { get; set; } = string.Empty;

    /// <summary>Numeric current price, 0 = not set (formatted in <see cref="PriceText"/>).</summary>
    public decimal Price { get; set; }

    /// <summary>Numeric original price, 0 = not set.</summary>
    public decimal OriginalPrice { get; set; }

    /// <summary>Formatted current price, e.g. "$9.99" (empty when no price).</summary>
    public string PriceText { get; set; } = string.Empty;

    /// <summary>Formatted original price, e.g. "$49.99" (empty when no original price).</summary>
    public string OriginalPriceText { get; set; } = string.Empty;

    /// <summary>Discount percent, e.g. 80 for "80% off" (0 = unknown).</summary>
    public int DiscountPercent { get; set; }

    /// <summary>Custom buy button label of the deal (e.g. "Go to Woot!").</summary>
    public string BuyButtonText { get; set; } = string.Empty;

    public string DiscountLabel { get; set; } = string.Empty;
    public string CouponCode { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>Store-relative URL of the generated deal page.</summary>
    public string PageUrl { get; set; } = string.Empty;

    /// <summary>Outbound purchase link (affiliate URL first, Amazon URL fallback).</summary>
    public string BuyUrl { get; set; } = string.Empty;

    public DateTime ExpireDate { get; set; }

    /// <summary>Human readable expiry, e.g. "Ends in 3 days" / "Ends today" / "Expired".</summary>
    public string ExpireLabel { get; set; } = string.Empty;

    /// <summary>Percentage badge text when the deal is percent off, e.g. "-25%".</summary>
    public string DiscountBadge { get; set; } = string.Empty;
}

/// <summary>Model of the home page widget.</summary>
public class DealsWidgetModel
{
    public string Heading { get; set; } = string.Empty;
    public string SubHeading { get; set; } = string.Empty;
    public string ViewAllUrl { get; set; } = string.Empty;
    public string ViewAllText { get; set; } = "View all deals";
    public IList<DealCardModel> Deals { get; set; } = new List<DealCardModel>();

    /// <summary>Amazon Associates disclosure text (empty = hidden).</summary>
    public string AffiliateDisclaimer { get; set; } = string.Empty;
}

/// <summary>Model of the public deal listing page (/deals).</summary>
public class DealsPageModel
{
    //SEO
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string MetaKeywords { get; set; } = string.Empty;
    public string CanonicalUrl { get; set; } = string.Empty;

    //page content
    public string Heading { get; set; } = string.Empty;
    public string SubHeading { get; set; } = string.Empty;
    public string? Search { get; set; }
    public int CategoryId { get; set; }

    public IList<DealCardModel> Deals { get; set; } = new List<DealCardModel>();
    public IList<DealCategoryModel> Categories { get; set; } = new List<DealCategoryModel>();

    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageIndex > 0;
    public bool HasNextPage => (PageIndex + 1) * PageSize < TotalCount;

    public string? CategoryName { get; set; }

    /// <summary>Slug of the active free-form category (null = all deals).</summary>
    public string? ActiveCategorySlug { get; set; }

    /// <summary>Amazon Associates disclosure text (empty = hidden).</summary>
    public string AffiliateDisclaimer { get; set; } = string.Empty;

    public bool IsFiltered => CategoryId > 0 || !string.IsNullOrWhiteSpace(Search) || !string.IsNullOrWhiteSpace(ActiveCategorySlug);
}

public class DealCategoryModel
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DealCount { get; set; }
    public string Url { get; set; } = string.Empty;
}

/// <summary>Model of the public deal detail page (/deal/{id}).</summary>
public class DealDetailsModel
{
    //SEO
    public string MetaTitle { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string MetaKeywords { get; set; } = string.Empty;
    public string CanonicalUrl { get; set; } = string.Empty;

    public int Id { get; set; }
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DiscountLabel { get; set; } = string.Empty;
    public string DiscountBadge { get; set; } = string.Empty;
    public string CouponCode { get; set; } = string.Empty;
    public bool ShowCouponCode { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryUrl { get; set; } = string.Empty;

    public string AmazonUrl { get; set; } = string.Empty;

    /// <summary>Tracked outbound link (/deal/{id}/buy).</summary>
    public string BuyUrl { get; set; } = string.Empty;

    public string BuyButtonText { get; set; } = "Get This Deal";

    /// <summary>Numeric current price, 0 = not set.</summary>
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public string PriceText { get; set; } = string.Empty;
    public string OriginalPriceText { get; set; } = string.Empty;
    public int DiscountPercent { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public string ExpireLabel { get; set; } = string.Empty;
    public string StartLabel { get; set; } = string.Empty;
    public bool IsExpired { get; set; }
    public bool IsNotYetActive { get; set; }

    public string Source { get; set; } = string.Empty;

    /// <summary>Latest verified price info (null when never verified).</summary>
    public DealPriceHistoryModel? LatestPrice { get; set; }

    /// <summary>Full verification history (latest first).</summary>
    public IList<DealPriceHistoryModel> PriceHistory { get; set; } = new List<DealPriceHistoryModel>();

    /// <summary>Related deals in the same category.</summary>
    public IList<DealCardModel> RelatedDeals { get; set; } = new List<DealCardModel>();

    public string ListingUrl { get; set; } = string.Empty;

    /// <summary>Amazon Associates disclosure text (empty = hidden).</summary>
    public string AffiliateDisclaimer { get; set; } = string.Empty;
}
