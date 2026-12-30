using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.Deals;

public class DealsSettings : ISettings
{
    /// <summary>Master switch. When disabled, no widget and no public deal pages are served.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Show the deals widget on the home page.</summary>
    public bool ShowOnHomePage { get; set; } = true;

    /// <summary>Home page display position (see <see cref="HomePagePosition"/>).</summary>
    public int HomePagePosition { get; set; } = (int)Nop.Plugin.ThemeKit.Deals.HomePagePosition.HomepageTop;

    /// <summary>How many deals the home page widget shows.</summary>
    public int NumberOfDeals { get; set; } = 6;

    /// <summary>Public page size of the deal listing page.</summary>
    public int ListPageSize { get; set; } = 12;

    /// <summary>Frontend title, e.g. "Discover Better Deals".</summary>
    public string WidgetTitle { get; set; } = "Discover Better Deals";

    /// <summary>Frontend subtitle, e.g. "Find useful products, real savings and smarter buying ideas".</summary>
    public string WidgetSubtitle { get; set; } = "Find useful products, real savings and smarter buying ideas";

    /// <summary>Caption of the outbound "buy" button on deal pages.</summary>
    public string BuyButtonText { get; set; } = "Get This Deal";

    /// <summary>Show the coupon code block on public deal pages.</summary>
    public bool ShowCouponCode { get; set; } = true;

    /// <summary>Accept deal submissions from authorized data sources / suppliers through the JSON API.</summary>
    public bool ApiEnabled { get; set; } = true;

    /// <summary>Access token required by the submission API (sent as the "X-Deals-Token" header or "token" field).</summary>
    public string ApiToken { get; set; } = string.Empty;

    /// <summary>Comma separated list of authorized data sources / suppliers. Empty = any source accepted.</summary>
    public string AuthorizedSources { get; set; } = string.Empty;

    /// <summary>Minutes between automatic expiry runs of the "Deal expiry" scheduled task.</summary>
    public int ExpiryCheckIntervalMinutes { get; set; } = 60;

    /// <summary>
    /// Restrict the public deal widget and deal pages to visitors from allowed countries
    /// (resolved from a CDN country header, Cloudflare's CF-IPCountry by default).
    /// The admin area and the submission API are never restricted.
    /// </summary>
    public bool GeoRestrictionEnabled { get; set; } = true;

    /// <summary>Comma separated ISO 3166-1 alpha-2 country codes allowed to see the deals, e.g. "US,CA". Empty = worldwide.</summary>
    public string GeoAllowedCountries { get; set; } = "US,CA";

    /// <summary>Request header that carries the visitor's country code (Cloudflare sets CF-IPCountry on every request).</summary>
    public string GeoCountryHeader { get; set; } = "CF-IPCountry";

    /// <summary>Show the deals when the country cannot be determined (no header / unknown). Off = visitors with an unknown country do not see the deals.</summary>
    public bool GeoAllowUnknown { get; set; } = false;

    /// <summary>Show the Amazon Associates disclosure on deal pages (required by the Amazon Associates Operating Agreement on pages with affiliate links).</summary>
    public bool ShowAffiliateDisclaimer { get; set; } = true;

    /// <summary>Custom disclosure text; empty = the localized default wording.</summary>
    public string AffiliateDisclaimerText { get; set; } = string.Empty;
}

/// <summary>Where the widget is rendered on the home page.</summary>
public enum HomePagePosition
{
    /// <summary>Very top of the home page (home_page_top).</summary>
    HomepageTop = 0,

    /// <summary>Before the home page categories block (home_page_before_categories).</summary>
    HomepageBeforeCategories = 1,

    /// <summary>Before the best sellers block (home_page_before_best_sellers).</summary>
    HomepageBeforeBestSellers = 2,

    /// <summary>Before the products block (home_page_before_products).</summary>
    HomepageBeforeProducts = 3,

    /// <summary>Bottom of the home page (home_page_bottom).</summary>
    HomepageBottom = 4
}

/// <summary>How the deal price is reduced.</summary>
public enum DealDiscountType
{
    Other = 0,
    PercentOff = 1,
    FixedAmount = 2,
    CouponCode = 3,
    BuyOneGetOne = 4,
    FreeShipping = 5
}

/// <summary>Lifecycle of a deal.</summary>
public enum DealStatus
{
    /// <summary>Collected, waiting for the validator.</summary>
    Pending = 0,

    /// <summary>Verified and published on the storefront.</summary>
    Active = 1,

    /// <summary>Rejected by the validator.</summary>
    Rejected = 2,

    /// <summary>Expired (expire date reached).</summary>
    Expired = 3,

    /// <summary>Unpublished manually (kept for later).</summary>
    Disabled = 4
}

public static class DealsDefaults
{
    public const string SystemName = "ThemeKit.Deals";
    public const string FolderName = "ThemeKit.Deals";
    public const string CachePrefix = "themetkit.deals";

    public const string DealsTableName = "TK_Deals_Deal";
    public const string PriceHistoryTableName = "TK_Deals_PriceHistory";
    public const string ClicksTableName = "TK_Deals_Click";
    public const string DealLocaleTableName = "TK_Deals_DealLocale";

    /// <summary>Reserved <c>Campaign</c> value marking a plain page view row in TK_Deals_Click.</summary>
    public const string PageViewCampaign = "page-view";

    /// <summary>Campaign value used when a purchase click carries no campaign parameter.</summary>
    public const string DirectCampaign = "direct";

    /// <summary>Verification source label used when a price comes from a matched store product.</summary>
    public const string StoreProductVerificationSource = "store-product";

    /// <summary>Scheduled task type (assembly qualified) of the deal expiry task.</summary>
    public const string ExpiryTaskType = "Nop.Plugin.ThemeKit.Deals.Tasks.DealExpirationTask, Nop.ThemeKit.Deals";

    public const string ExpiryTaskName = "ThemeKit deals expiry check";

    /// <summary>Public route names.</summary>
    public const string ListRouteName = "ThemeKitDealsList";
    public const string CategoryRouteName = "ThemeKitDealsCategory";
    public const string DetailsRouteName = "ThemeKitDealDetails";
    public const string DetailsSeoRouteName = "ThemeKitDealDetailsSeo";
    public const string BuyRouteName = "ThemeKitDealBuy";
    public const string ApiRouteName = "ThemeKitDealsApiSubmit";
    public const string ApiExportRouteName = "ThemeKitDealsApiExport";
}
