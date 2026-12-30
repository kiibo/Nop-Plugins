using System.Text.RegularExpressions;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>Formatting / sanitizing helpers shared by services, controllers and views.</summary>
public static partial class DealFormatter
{
    /// <summary>Human readable discount label, e.g. "25% off", "Coupon deal", "Free shipping".</summary>
    public static string DiscountLabel(Deal? deal)
    {
        if (deal == null)
            return "Special deal";

        switch ((DealDiscountType)deal.DiscountType)
        {
            case DealDiscountType.PercentOff:
                return deal.DiscountPercent > 0 ? DealText.PercentOffLabel($"{deal.DiscountPercent:0.##}") : DealText.PercentOffFallback;
            case DealDiscountType.FixedAmount:
                return DealText.ReducedPrice;
            case DealDiscountType.CouponCode:
                return DealText.CouponDeal;
            case DealDiscountType.BuyOneGetOne:
                return DealText.BuyOneGetOne;
            case DealDiscountType.FreeShipping:
                return DealText.FreeShipping;
            default:
                return DealText.SpecialDeal;
        }
    }

    /// <summary>Short badge for the deal card, e.g. "-25%".</summary>
    public static string DiscountBadge(Deal? deal)
    {
        if (deal == null)
            return string.Empty;

        return (DealDiscountType)deal.DiscountType switch
        {
            DealDiscountType.PercentOff when deal.DiscountPercent > 0 => $"-{deal.DiscountPercent:0.##}%",
            DealDiscountType.CouponCode when !string.IsNullOrWhiteSpace(deal.CouponCode) => "COUPON",
            DealDiscountType.FreeShipping => "FREE SHIP",
            DealDiscountType.BuyOneGetOne => "BOGO",
            _ => "DEAL"
        };
    }

    /// <summary>Human readable validity label, e.g. "Ends in 3 days" / "Ends today" / "Expired".</summary>
    public static string ExpireLabel(DateTime expireDateUtc)
    {
        var now = DateTime.UtcNow;
        if (expireDateUtc < now)
            return DealText.Expired;

        var days = (expireDateUtc.Date - now.Date).Days;
        return days switch
        {
            0 => DealText.EndsToday,
            1 => DealText.EndsTomorrow,
            _ => DealText.EndsInDays(days)
        };
    }

    public static string StartLabel(DateTime startDateUtc)
    {
        var now = DateTime.UtcNow;
        return startDateUtc > now ? $"Starts {startDateUtc:MMM d, yyyy}" : $"Started {startDateUtc:MMM d, yyyy}";
    }

    /// <summary>English label of a deal status.</summary>
    public static string StatusLabel(int status) => (DealStatus)status switch
    {
        DealStatus.Pending => "Pending",
        DealStatus.Active => "Active",
        DealStatus.Rejected => "Rejected",
        DealStatus.Expired => "Expired",
        DealStatus.Disabled => "Disabled",
        _ => "Unknown"
    };

    /// <summary>English label of a discount type.</summary>
    public static string DiscountTypeLabel(int type) => (DealDiscountType)type switch
    {
        DealDiscountType.PercentOff => "Percent off",
        DealDiscountType.FixedAmount => "Reduced price",
        DealDiscountType.CouponCode => "Coupon code",
        DealDiscountType.BuyOneGetOne => "Buy one get one",
        DealDiscountType.FreeShipping => "Free shipping",
        _ => "Other"
    };

    /// <summary>Short description used on cards (single line, bounded).</summary>
    public static string ShortDescription(string? description, int maxLength = 140)
    {
        var text = StripHtml(description);
        text = Regex.Replace(text, @"\s+", " ").Trim();
        return text.Length <= maxLength ? text : text[..maxLength].TrimEnd() + "…";
    }

    /// <summary>Removes every HTML tag and control character from untrusted text.</summary>
    public static string StripHtml(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var text = Regex.Replace(value, "<[^>]*>", " ");
        text = text.Replace("&nbsp;", " ");
        return new string(text.Where(c => !char.IsControl(c) || c == '\n' || c == '\r' || c == '\t').ToArray());
    }

    /// <summary>Sanitizes and bounds untrusted text before it is stored.</summary>
    public static string Sanitize(string? value, int maxLength)
    {
        var text = StripHtml(value).Trim();
        return text.Length <= maxLength ? text : text[..maxLength];
    }

    /// <summary>
    /// Current UTC time with <see cref="DateTimeKind.Unspecified"/>.
    /// nopCommerce stores UTC values in "timestamp without time zone" columns — passing
    /// a Kind=UTC DateTime as a query parameter makes strict providers (e.g. Npgsql on
    /// PostgreSQL) reject it, so all values crossing the query / persistence boundary
    /// are normalized here (no effect on SQL Server / MySQL).
    /// </summary>
    public static DateTime UtcNow => DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified);

    /// <summary>Normalizes a date to Unspecified kind (UTC values pass through unchanged).</summary>
    public static DateTime Unspecified(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => DateTime.SpecifyKind(value, DateTimeKind.Unspecified),
        DateTimeKind.Local => DateTime.SpecifyKind(value.ToUniversalTime(), DateTimeKind.Unspecified),
        _ => value
    };

    /// <summary>ASINs are 10 upper-case alphanumeric characters (ISBN-13 book ASINs have 13 digits).</summary>
    public static bool IsValidAsin(string? asin)
    {
        if (string.IsNullOrWhiteSpace(asin))
            return false;

        asin = asin.Trim();
        return AsinRegex().IsMatch(asin) || IsbnRegex().IsMatch(asin);
    }

    /// <summary>True when the URL is an absolute http(s) URL.</summary>
    public static bool IsValidUrl(string? url)
    {
        return !string.IsNullOrWhiteSpace(url)
            && Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    /// <summary>Sanitized product image URL (empty when the URL is not a safe http(s) URL).</summary>
    public static string SafeImageUrl(string? url)
    {
        url = Sanitize(url, 1000);
        return IsValidUrl(url) ? url : string.Empty;
    }

    /// <summary>
    /// URL slug of arbitrary text: lower-case ASCII letters and digits separated by single
    /// hyphens, bounded to <paramref name="maxLength"/> characters (cut at a word boundary).
    /// </summary>
    public static string Slugify(string? value, int maxLength = 70)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;

        var text = value.Trim().ToLowerInvariant().Replace("&", " and ");
        text = Regex.Replace(text, @"[^a-z0-9]+", "-").Trim('-');

        if (text.Length > maxLength)
        {
            text = text[..maxLength];
            var lastDash = text.LastIndexOf('-');
            if (lastDash > maxLength / 2)
                text = text[..lastDash];
            text = text.Trim('-');
        }

        return text;
    }

    /// <summary>
    /// Platform part of the deal URL slug, derived from the purchase link:
    /// "amazon" for Amazon links, "woot" for Woot links, otherwise the main label of
    /// the domain (bestbuy.com → "bestbuy"); falls back to the slugified source name
    /// (ignored when it is just "manual") and finally to "online".
    /// </summary>
    public static string PlatformSlug(string? source, string? purchaseUrl)
    {
        if (IsValidUrl(purchaseUrl) && Uri.TryCreate(purchaseUrl!.Trim(), UriKind.Absolute, out var uri))
        {
            var host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www.")) host = host[4..];

            if (host.Contains("amazon.")) return "amazon";
            if (host.EndsWith("woot.com") || host.Contains(".woot.com")) return "woot";

            //main label of the domain, e.g. "bestbuy" for www.bestbuy.com
            var parts = host.Split('.', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                var label = parts[^2];
                var slug = Slugify(label, 30);
                if (!string.IsNullOrEmpty(slug) && slug != "manual")
                    return slug;
            }
        }

        var sourceSlug = Slugify(source, 30);
        return string.IsNullOrEmpty(sourceSlug) || sourceSlug == "manual" ? "online" : sourceSlug;
    }

    /// <summary>
    /// SEO slug of a deal page: "{yyyy-MM-dd}-{platform}-{product-name}",
    /// e.g. "2026-12-30-amazon-baseus-picogo-power-bank-5000mah".
    /// </summary>
    public static string BuildDealSlug(DateTime createdOnUtc, string? source, string? purchaseUrl,
        string? productName)
    {
        var date = Unspecified(createdOnUtc).ToString("yyyy-MM-dd");
        var platform = PlatformSlug(source, purchaseUrl);
        var name = Slugify(productName, 70);

        var slug = string.Join("-", new[] { date, platform, name }.Where(p => !string.IsNullOrEmpty(p)));
        slug = Regex.Replace(slug, @"-+", "-").Trim('-');
        return string.IsNullOrEmpty(slug) ? "deal" : slug;
    }

    /// <summary>SEO slug of a deal page, see <see cref="BuildDealSlug(DateTime, string?, string?, string?, string?)"/>.</summary>
    public static string BuildDealSlug(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        var purchaseUrl = !string.IsNullOrWhiteSpace(deal.AffiliateUrl) ? deal.AffiliateUrl : deal.AmazonUrl;
        return BuildDealSlug(deal.CreatedOnUtc, deal.Source, purchaseUrl, deal.ProductName);
    }

    /// <summary>
    /// Discount percent derived from the prices (80 when $9.99 down from $49.99),
    /// falling back to the stored percent discount. 0 = no percent known.
    /// </summary>
    public static int EffectiveDiscountPercent(Deal? deal)
    {
        if (deal == null)
            return 0;

        if (deal.Price > 0 && deal.OriginalPrice > deal.Price)
            return (int)Math.Round((1 - deal.Price / deal.OriginalPrice) * 100, MidpointRounding.AwayFromZero);

        return deal.DiscountType == (int)DealDiscountType.PercentOff && deal.DiscountPercent > 0
            ? (int)Math.Round(deal.DiscountPercent)
            : 0;
    }

    /// <summary>True when the deal has a numeric current price to display.</summary>
    public static bool HasPrice(Deal? deal) => deal != null && deal.Price > 0;

    [GeneratedRegex("^[A-Z0-9]{10}$")]
    private static partial Regex AsinRegex();

    [GeneratedRegex("^[0-9]{13}$")]
    private static partial Regex IsbnRegex();
}
