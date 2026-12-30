using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>Settings form of the configuration page (plus quick dashboard stats).</summary>
public class ConfigurationModel
{
    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Enabled")]
    public bool Enabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ShowOnHomePage")]
    public bool ShowOnHomePage { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.HomePagePosition")]
    public int HomePagePosition { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.NumberOfDeals")]
    public int NumberOfDeals { get; set; } = 6;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ListPageSize")]
    public int ListPageSize { get; set; } = 12;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.WidgetTitle")]
    public string? WidgetTitle { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.WidgetSubtitle")]
    public string? WidgetSubtitle { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.BuyButtonText")]
    public string? BuyButtonText { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.GeoRestrictionEnabled")]
    public bool GeoRestrictionEnabled { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.GeoAllowedCountries")]
    public string? GeoAllowedCountries { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.GeoCountryHeader")]
    public string? GeoCountryHeader { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.GeoAllowUnknown")]
    public bool GeoAllowUnknown { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ShowAffiliateDisclaimer")]
    public bool ShowAffiliateDisclaimer { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.AffiliateDisclaimerText")]
    public string? AffiliateDisclaimerText { get; set; }

    /// <summary>Per-language heading / subtitle of the widget and listing page.</summary>
    public IList<HeadingLocaleModel> HeadingLocales { get; set; } = new List<HeadingLocaleModel>();

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ShowCouponCode")]
    public bool ShowCouponCode { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ApiEnabled")]
    public bool ApiEnabled { get; set; } = true;

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ApiToken")]
    public string? ApiToken { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.AuthorizedSources")]
    public string? AuthorizedSources { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.ExpiryCheckIntervalMinutes")]
    public int ExpiryCheckIntervalMinutes { get; set; } = 60;

    public IList<SelectListItem> HomePagePositions { get; set; } = new List<SelectListItem>();

    //quick dashboard numbers
    public int TotalDeals { get; set; }
    public int ActiveDeals { get; set; }
    public int PendingDeals { get; set; }
    public int ExpiredDeals { get; set; }
    public int RejectedDeals { get; set; }
}

/// <summary>Localized frontend heading / subtitle for one language.</summary>
public class HeadingLocaleModel
{
    public int LanguageId { get; set; }
    public string LanguageName { get; set; } = string.Empty;
    public string? Heading { get; set; }
    public string? SubHeading { get; set; }
}
