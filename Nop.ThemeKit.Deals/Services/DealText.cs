using Nop.Core.Infrastructure;
using Nop.Services.Localization;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Frontend text of the deal module with localization support. Every string is looked up
/// in the nopCommerce locale resources (keys "Plugins.ThemeKit.Deals.Public.*") and falls
/// back to the built-in English default when no resource / no engine is available.
/// Resources for English and Spanish (Mexico) are installed with the plugin.
/// </summary>
public static class DealText
{
    public static string T(string key, string fallback)
    {
        try
        {
            var localizationService = EngineContext.Current.Resolve<ILocalizationService>();
            var value = localizationService?.GetResourceAsync(key).GetAwaiter().GetResult();
            return string.IsNullOrWhiteSpace(value) ? fallback : value;
        }
        catch
        {
            return fallback;
        }
    }

    //listing / widget
    public static string ViewAllDeals => T("Plugins.ThemeKit.Deals.Public.ViewAllDeals", "View all deals");
    public static string AllDeals => T("Plugins.ThemeKit.Deals.Public.AllDeals", "All deals");
    public static string NoDealsMatch => T("Plugins.ThemeKit.Deals.Public.NoDealsMatch", "No deals match your filter.");
    public static string NoLiveDeals => T("Plugins.ThemeKit.Deals.Public.NoLiveDeals", "No live deals right now — please check back soon.");
    public static string ShowAllDeals => T("Plugins.ThemeKit.Deals.Public.ShowAllDeals", "Show all deals");
    public static string Previous => T("Plugins.ThemeKit.Deals.Public.Previous", "Previous");
    public static string Next => T("Plugins.ThemeKit.Deals.Public.Next", "Next");
    public static string Page => T("Plugins.ThemeKit.Deals.Public.Page", "Page");

    //cards
    public static string GetThisDeal => T("Plugins.ThemeKit.Deals.Public.GetThisDeal", "Get this deal");
    public static string ClickToCopyCode => T("Plugins.ThemeKit.Deals.Public.ClickToCopyCode", "Click to copy code");
    public static string Copied => T("Plugins.ThemeKit.Deals.Public.Copied", "Copied!");
    public static string CopyCode => T("Plugins.ThemeKit.Deals.Public.CopyCode", "Copy code");

    //detail page
    public static string BackToDeals => T("Plugins.ThemeKit.Deals.Public.BackToDeals", "Back to deals");
    public static string Deals => T("Plugins.ThemeKit.Deals.Public.Deals", "Deals");
    public static string DealDetails => T("Plugins.ThemeKit.Deals.Public.DealDetails", "Deal details");
    public static string Discount => T("Plugins.ThemeKit.Deals.Public.Discount", "Discount");
    public static string Price => T("Plugins.ThemeKit.Deals.Public.Price", "Price");
    public static string OriginalPrice => T("Plugins.ThemeKit.Deals.Public.OriginalPrice", "Original price");
    public static string Starts => T("Plugins.ThemeKit.Deals.Public.Starts", "Starts");
    public static string Ends => T("Plugins.ThemeKit.Deals.Public.Ends", "Ends");
    public static string Asin => T("Plugins.ThemeKit.Deals.Public.Asin", "ASIN");
    public static string Source => T("Plugins.ThemeKit.Deals.Public.Source", "Source");
    public static string VerifiedPrice => T("Plugins.ThemeKit.Deals.Public.VerifiedPrice", "Verified price");
    public static string PromoCode => T("Plugins.ThemeKit.Deals.Public.PromoCode", "Promo code");
    public static string CouponHint => T("Plugins.ThemeKit.Deals.Public.CouponHint", "Enter this code at checkout to get the deal.");
    public static string AboutThisDeal => T("Plugins.ThemeKit.Deals.Public.AboutThisDeal", "About this deal");
    public static string PriceHistory => T("Plugins.ThemeKit.Deals.Public.PriceHistory", "Price verification history");
    public static string Recorded => T("Plugins.ThemeKit.Deals.Public.Recorded", "Recorded");
    public static string VerifiedBy => T("Plugins.ThemeKit.Deals.Public.VerifiedBy", "Verified by");
    public static string OtherDeals => T("Plugins.ThemeKit.Deals.Public.OtherDeals", "Other deals");
    public static string Share => T("Plugins.ThemeKit.Deals.Public.Share", "Share");
    public static string LinkCopied => T("Plugins.ThemeKit.Deals.Public.LinkCopied", "Link copied");
    public static string ViewProductDetails => T("Plugins.ThemeKit.Deals.Public.ViewProductDetails", "View product details on Amazon");

    //share
    public static string ShareDeal => T("Plugins.ThemeKit.Deals.Public.ShareDeal", "Share deal");
    public static string ShareSubtitle => T("Plugins.ThemeKit.Deals.Public.ShareSubtitle", "Copy the link or send it out fast.");
    public static string CopyLink => T("Plugins.ThemeKit.Deals.Public.CopyLink", "Copy link");
    public static string Facebook => T("Plugins.ThemeKit.Deals.Public.Facebook", "Facebook");

    //listing / widget heading (localized, falls back to the configured value)
    public static string Heading(string fallback) => T("Plugins.ThemeKit.Deals.Public.Heading", fallback);
    public static string SubHeading(string fallback) => T("Plugins.ThemeKit.Deals.Public.SubHeading", fallback);

    //amazon associates disclosure
    public static string AffiliateDisclaimer => T("Plugins.ThemeKit.Deals.Public.AffiliateDisclaimer",
        "As an Amazon Associate, we earn from qualifying purchases. This site is a participant in the Amazon Services LLC Associates Program, an affiliate advertising program designed to provide a means for sites to earn advertising fees by advertising and linking to Amazon.com. Prices and availability are subject to change — see Amazon for the current price.");
    public static string ExpiredAlert => T("Plugins.ThemeKit.Deals.Public.ExpiredAlert", "This deal has expired — the offer may no longer be available.");
    public static string StartsSoonAlert => T("Plugins.ThemeKit.Deals.Public.StartsSoonAlert", "This deal starts soon:");
    public static string Uncategorized => T("Plugins.ThemeKit.Deals.Public.Uncategorized", "Uncategorized");

    //labels generated by DealFormatter
    public static string EndsToday => T("Plugins.ThemeKit.Deals.Public.EndsToday", "Ends today");
    public static string EndsTomorrow => T("Plugins.ThemeKit.Deals.Public.EndsTomorrow", "Ends tomorrow");
    public static string EndsInDays(int days) => string.Format(T("Plugins.ThemeKit.Deals.Public.EndsInDays", "Ends in {0} days"), days);
    public static string Expired => T("Plugins.ThemeKit.Deals.Public.Expired", "Expired");
    public static string PercentOffLabel(string percent) => string.Format(T("Plugins.ThemeKit.Deals.Public.PercentOff", "{0}% off"), percent);
    public static string ReducedPrice => T("Plugins.ThemeKit.Deals.Public.ReducedPrice", "Reduced price");
    public static string CouponDeal => T("Plugins.ThemeKit.Deals.Public.CouponDeal", "Coupon deal");
    public static string BuyOneGetOne => T("Plugins.ThemeKit.Deals.Public.BuyOneGetOne", "Buy one get one");
    public static string FreeShipping => T("Plugins.ThemeKit.Deals.Public.FreeShipping", "Free shipping");
    public static string SpecialDeal => T("Plugins.ThemeKit.Deals.Public.SpecialDeal", "Special deal");
    public static string PercentOffFallback => T("Plugins.ThemeKit.Deals.Public.PercentOffFallback", "Percent off");
}
