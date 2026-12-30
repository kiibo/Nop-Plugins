using Nop.Core.Domain.Catalog;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Helpers;

namespace Nop.Plugin.ThemeKit.Deals.Services;

public class DealPublisherService : IDealPublisherService
{
    protected readonly IDealService _dealService;
    protected readonly ISettingService _settingService;
    protected readonly ICategoryService _categoryService;
    protected readonly IWebHelper _webHelper;
    protected readonly Nop.Core.IWorkContext _workContext;

    public DealPublisherService(IDealService dealService,
        ISettingService settingService,
        ICategoryService categoryService,
        IWebHelper webHelper,
        Nop.Core.IWorkContext workContext)
    {
        _dealService = dealService;
        _settingService = settingService;
        _categoryService = categoryService;
        _webHelper = webHelper;
        _workContext = workContext;
    }

    #region Localization helpers

    /// <summary>Id of the current storefront language (0 when unavailable).</summary>
    protected virtual async Task<int> CurrentLanguageIdAsync()
    {
        try
        {
            var language = await _workContext.GetWorkingLanguageAsync();
            return language?.Id ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>Amazon Associates disclosure text for public pages (empty = hidden).</summary>
    protected virtual async Task<string> AffiliateDisclaimerAsync()
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.ShowAffiliateDisclaimer)
            return string.Empty;

        return string.IsNullOrWhiteSpace(settings.AffiliateDisclaimerText)
            ? DealText.AffiliateDisclaimer
            : DealFormatter.Sanitize(settings.AffiliateDisclaimerText, 1000);
    }

    /// <summary>Localized value for the language, falling back to the base (entered) value.</summary>
    protected static string Localized(IList<DealLocale>? locales, int languageId, Func<DealLocale, string> selector, string fallback)
    {
        if (locales == null || languageId <= 0)
            return fallback;

        var row = locales.FirstOrDefault(l => l.LanguageId == languageId);
        var value = row != null ? selector(row) : string.Empty;
        return string.IsNullOrWhiteSpace(value) ? fallback : value;
    }

    #endregion

    #region SEO

    public virtual async Task<DealSeoModel> BuildSeoAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        var languageId = await CurrentLanguageIdAsync();
        var locales = await _dealService.GetDealLocalesAsync(deal.Id);
        var productName = DealFormatter.Sanitize(Localized(locales, languageId, l => l.ProductName, deal.ProductName), 400);
        var discount = DealFormatter.DiscountLabel(deal);
        var coupon = (deal.CouponCode ?? string.Empty).Trim();
        var categoryName = (deal.CategoryName ?? string.Empty).Trim();
        var validUntil = deal.ExpireDate.ToString("MMM d, yyyy");

        //title: "Product name - 25% off Deal" (avoid "…coupon deal Deal")
        var metaTitle = discount.Contains("deal", StringComparison.OrdinalIgnoreCase)
            ? $"{productName} - {discount}"
            : $"{productName} - {discount} Deal";
        if (!string.IsNullOrEmpty(categoryName))
            metaTitle = $"{metaTitle} | {categoryName}";
        metaTitle = Truncate(metaTitle, 70);

        //description: offer summary + validity + tagline
        var summary = DealFormatter.ShortDescription(Localized(locales, languageId, l => l.Description, deal.Description), 110);
        var metaDescription = $"{productName}: {discount}.";
        if (!string.IsNullOrEmpty(coupon))
            metaDescription += $" Use coupon {coupon}.";
        if (!string.IsNullOrEmpty(summary))
            metaDescription += $" {summary}";
        metaDescription += $" Deal valid until {validUntil}.";
        metaDescription = Truncate(metaDescription, 160);

        //keywords: product words + category + deal words
        var keywords = new List<string>();
        keywords.AddRange(productName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => w.Length > 2)
            .Take(6)
            .Select(w => w.Trim(',', '.', '-', ':')));
        keywords.Add("deal");
        keywords.Add("discount");
        if (!string.IsNullOrEmpty(coupon))
            keywords.Add("coupon");
        if (!string.IsNullOrEmpty(categoryName))
            keywords.Add(categoryName.ToLowerInvariant());

        return new DealSeoModel
        {
            MetaTitle = metaTitle,
            MetaDescription = metaDescription,
            MetaKeywords = string.Join(", ", keywords.Distinct(StringComparer.OrdinalIgnoreCase)),
            Heading = productName,
            SubHeading = $"{discount} · Valid until {validUntil}"
        };
    }

    #endregion

    #region Public pages

    public virtual async Task<DealsWidgetModel> BuildWidgetModelAsync(string heading, string subHeading, int count)
    {
        //localized heading / subtitle (fall back to the configured values)
        heading = DealText.Heading(heading);
        subHeading = DealText.SubHeading(subHeading);

        var deals = await _dealService.GetVisibleDealsAsync(count > 0 ? count : 6);
        var languageId = await CurrentLanguageIdAsync();
        var locales = await _dealService.GetDealLocalesByDealIdsAsync(deals.Select(d => d.Id).ToList());

        return new DealsWidgetModel
        {
            Heading = heading,
            SubHeading = subHeading,
            ViewAllUrl = GetListUrl(),
            Deals = deals.Select(d => BuildCard(d, locales.TryGetValue(d.Id, out var l) ? l : null, languageId)).ToList(),
            AffiliateDisclaimer = await AffiliateDisclaimerAsync()
        };
    }

    public virtual async Task<DealsPageModel> BuildDealsPageModelAsync(int categoryId, string? search, int pageIndex, int pageSize, string? categoryName = null)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        var heading = DealText.Heading(settings.WidgetTitle);
        var subHeading = DealText.SubHeading(settings.WidgetSubtitle);

        //category navigation with live counts — grouped by the free-form CategoryName ("大类")
        var allVisible = await _dealService.GetVisibleDealsAsync();

        string CategoryOf(Deal d) => string.IsNullOrWhiteSpace(d.CategoryName) ? DealText.Uncategorized : d.CategoryName.Trim();

        var categories = allVisible
            .GroupBy(d => CategoryOf(d), StringComparer.OrdinalIgnoreCase)
            .Select(g => new DealCategoryModel
            {
                CategoryId = 0,
                Name = g.Key,
                DealCount = g.Count(),
                Url = $"{GetListUrl()}?category={Uri.EscapeDataString(g.Key)}"
            })
            .OrderBy(c => c.Name)
            .ToList();

        //active category: by free-form name (?category=Cooling, slug-tolerant) or legacy categoryId
        categoryName = (categoryName ?? string.Empty).Trim();
        var activeCategory = string.IsNullOrEmpty(categoryName)
            ? null
            : categories.FirstOrDefault(c =>
                string.Equals(c.Name, categoryName, StringComparison.OrdinalIgnoreCase)
                || string.Equals(DealFormatter.Slugify(c.Name, 60), DealFormatter.Slugify(categoryName, 60), StringComparison.OrdinalIgnoreCase));

        var deals = allVisible.AsEnumerable();
        if (activeCategory != null)
            deals = deals.Where(d => string.Equals(CategoryOf(d), activeCategory.Name, StringComparison.OrdinalIgnoreCase));
        else if (categoryId > 0)
            deals = deals.Where(d => d.CategoryId == categoryId);

        var list = deals.ToList();

        pageSize = pageSize > 0 ? pageSize : 12;
        pageIndex = Math.Max(0, pageIndex);
        var paged = list.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        var languageId = await CurrentLanguageIdAsync();
        var locales = await _dealService.GetDealLocalesByDealIdsAsync(paged.Select(d => d.Id).ToList());

        //SEO
        var title = $"{heading} - {subHeading}";
        if (activeCategory != null)
            title = $"{activeCategory.Name} Deals - {heading}";

        var metaDescription = $"{heading}: {subHeading}. "
            + $"{list.Count} live deals with coupons, discounts and smarter buying ideas — updated regularly.";

        return new DealsPageModel
        {
            MetaTitle = Truncate(title, 70),
            MetaDescription = Truncate(metaDescription, 160),
            MetaKeywords = "deals, discounts, coupons, savings, amazon deals, smart buying",
            CanonicalUrl = activeCategory != null ? activeCategory.Url : GetListUrl(),
            Heading = heading,
            SubHeading = subHeading,
            Search = null,
            CategoryId = categoryId,
            CategoryName = activeCategory?.Name,
            ActiveCategorySlug = activeCategory != null ? DealFormatter.Slugify(activeCategory.Name, 60) : null,
            Deals = paged.Select(d => BuildCard(d, locales.TryGetValue(d.Id, out var l) ? l : null, languageId)).ToList(),
            Categories = categories,
            AffiliateDisclaimer = await AffiliateDisclaimerAsync(),
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = list.Count
        };
    }

    public virtual async Task<DealDetailsModel?> BuildDealDetailsModelAsync(int dealId, bool includeHidden = false)
    {
        var deal = await _dealService.GetDealByIdAsync(dealId);
        if (deal == null)
            return null;

        if (!includeHidden && !IsVisible(deal))
            return null;

        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        var seo = await BuildSeoAsync(deal);
        var latestPrice = await _dealService.GetLatestPriceAsync(deal.Id);
        var priceHistory = await _dealService.GetPriceHistoryAsync(deal.Id);
        var languageId = await CurrentLanguageIdAsync();
        var locales = await _dealService.GetDealLocalesAsync(deal.Id);

        //related: same free-form category first, then any other visible deal
        var allVisible = await _dealService.GetVisibleDealsAsync();
        var myCategory = (deal.CategoryName ?? string.Empty).Trim();
        var related = allVisible
            .Where(d => d.Id != deal.Id)
            .OrderByDescending(d => !string.IsNullOrEmpty(myCategory)
                && string.Equals((d.CategoryName ?? string.Empty).Trim(), myCategory, StringComparison.OrdinalIgnoreCase))
            .Take(4)
            .ToList();

        return new DealDetailsModel
        {
            MetaTitle = seo.MetaTitle,
            MetaDescription = seo.MetaDescription,
            MetaKeywords = seo.MetaKeywords,
            CanonicalUrl = GetDealUrl(deal),
            Id = deal.Id,
            Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
            ProductName = DealFormatter.Sanitize(Localized(locales, languageId, l => l.ProductName, deal.ProductName), 400),
            ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
            Description = DealFormatter.Sanitize(Localized(locales, languageId, l => l.Description, deal.Description), 4000),
            DiscountLabel = DealFormatter.DiscountLabel(deal),
            DiscountBadge = DealFormatter.DiscountBadge(deal),
            Price = deal.Price,
            OriginalPrice = deal.OriginalPrice,
            PriceText = DealFormatter.HasPrice(deal) ? $"${deal.Price:0.00}" : string.Empty,
            OriginalPriceText = deal.OriginalPrice > 0 && deal.OriginalPrice > deal.Price ? $"${deal.OriginalPrice:0.00}" : string.Empty,
            DiscountPercent = DealFormatter.EffectiveDiscountPercent(deal),
            CouponCode = (deal.CouponCode ?? string.Empty).Trim(),
            ShowCouponCode = settings.ShowCouponCode,
            CategoryName = string.IsNullOrWhiteSpace(deal.CategoryName) ? DealText.Uncategorized : deal.CategoryName.Trim(),
            CategoryUrl = !string.IsNullOrWhiteSpace(deal.CategoryName)
                ? $"{GetListUrl()}?category={Uri.EscapeDataString(deal.CategoryName.Trim())}"
                : GetListUrl(),
            AmazonUrl = (deal.AmazonUrl ?? string.Empty).Trim(),
            BuyUrl = GetBuyUrl(deal.Id),
            BuyButtonText = Localized(locales, languageId, l => l.BuyButtonText,
                !string.IsNullOrWhiteSpace(deal.BuyButtonText)
                    ? deal.BuyButtonText.Trim()
                    : (string.IsNullOrWhiteSpace(settings.BuyButtonText) ? DealText.GetThisDeal : settings.BuyButtonText.Trim())),
            StartDate = deal.StartDate,
            ExpireDate = deal.ExpireDate,
            ExpireLabel = DealFormatter.ExpireLabel(deal.ExpireDate),
            StartLabel = DealFormatter.StartLabel(deal.StartDate),
            IsExpired = deal.ExpireDate < DateTime.UtcNow,
            IsNotYetActive = deal.StartDate > DateTime.UtcNow,
            Source = DealFormatter.Sanitize(deal.Source, 100),
            LatestPrice = latestPrice == null ? null : BuildPriceRow(latestPrice),
            PriceHistory = priceHistory.Take(10).Select(BuildPriceRow).ToList(),
            RelatedDeals = await BuildCardsAsync(related),
            ListingUrl = GetListUrl(),
            AffiliateDisclaimer = await AffiliateDisclaimerAsync()
        };
    }

    #endregion

    #region Admin publisher module

    public virtual async Task<PublisherModel> BuildPublisherModelAsync(int categoryId, int statusId)
    {
        var deals = await _dealService.SearchDealsAsync(null, statusId, categoryId, null, 0, 500);
        var adminLanguageId = await CurrentLanguageIdAsync();
        var adminLocales = await _dealService.GetDealLocalesByDealIdsAsync(deals.Select(d => d.Id).ToList());

        var items = new List<PublisherItemModel>();
        foreach (var deal in deals)
        {
            var seo = await BuildSeoAsync(deal);
            items.Add(new PublisherItemModel
            {
                Id = deal.Id,
                ProductName = DealFormatter.Sanitize(Localized(adminLocales.TryGetValue(deal.Id, out var al) ? al : null, adminLanguageId, l => l.ProductName, deal.ProductName), 400),
                CategoryName = string.IsNullOrWhiteSpace(deal.CategoryName) ? DealText.Uncategorized : deal.CategoryName.Trim(),
                DiscountLabel = DealFormatter.DiscountLabel(deal),
                PageUrl = GetDealUrl(deal),
                IsPublished = IsVisible(deal),
                Status = deal.Status,
                StatusLabel = DealFormatter.StatusLabel(deal.Status),
                ExpireDate = deal.ExpireDate,
                MetaTitle = seo.MetaTitle,
                MetaDescription = seo.MetaDescription,
                MetaKeywords = seo.MetaKeywords
            });
        }

        var allDeals = await _dealService.SearchDealsAsync(null, -1, 0, null, 0, int.MaxValue);
        var categories = allDeals
            .GroupBy(d => string.IsNullOrWhiteSpace(d.CategoryName) ? DealText.Uncategorized : d.CategoryName.Trim(), StringComparer.OrdinalIgnoreCase)
            .Select(g => new PublisherCategoryModel
            {
                CategoryId = 0,
                Name = g.Key,
                DealCount = g.Count()
            })
            .OrderBy(c => c.Name)
            .ToList();

        return new PublisherModel
        {
            Items = items,
            CategoryId = categoryId,
            StatusId = statusId,
            Categories = categories,
            PublishedCount = items.Count(i => i.IsPublished),
            UnpublishedCount = items.Count(i => !i.IsPublished)
        };
    }

    public virtual async Task PublishAsync(Deal deal) =>
        await _dealService.SetStatusAsync(deal, DealStatus.Active);

    public virtual async Task UnpublishAsync(Deal deal) =>
        await _dealService.SetStatusAsync(deal, DealStatus.Disabled);

    #endregion

    #region URLs

    public virtual string GetListUrl() => $"{_webHelper.GetStoreLocation()}deals";

    public virtual string GetCategoryUrl(int categoryId) => $"{_webHelper.GetStoreLocation()}deals/category/{categoryId}";

    public virtual string GetDealUrl(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        //SEO URL: /deal/{yyyy-MM-dd}-{platform}-{product-name}; the legacy /deal/{id}
        //fallback only applies while a legacy row has not been backfilled yet (the
        //request is then 301-redirected to the slug URL by the controller)
        return string.IsNullOrWhiteSpace(deal.SeName)
            ? $"{_webHelper.GetStoreLocation()}deal/{deal.Id}"
            : $"{_webHelper.GetStoreLocation()}deal/{deal.SeName}";
    }

    public virtual string GetBuyUrl(int dealId, string? campaign = null)
    {
        var url = $"{_webHelper.GetStoreLocation()}deal/{dealId}/buy";
        return string.IsNullOrWhiteSpace(campaign)
            ? url
            : $"{url}?campaign={Uri.EscapeDataString(campaign.Trim())}";
    }

    #endregion

    #region Helpers

    /// <summary>A deal is publicly visible while it is Active and inside its validity window.</summary>
    protected virtual bool IsVisible(Deal deal)
    {
        var now = DealFormatter.UtcNow;
        return deal.Status == (int)DealStatus.Active
            && deal.StartDate <= now
            && deal.ExpireDate >= now;
    }

    protected virtual async Task<IList<DealCardModel>> BuildCardsAsync(IList<Deal> deals)
    {
        var languageId = await CurrentLanguageIdAsync();
        var locales = await _dealService.GetDealLocalesByDealIdsAsync(deals.Select(d => d.Id).ToList());
        return deals.Select(d => BuildCard(d, locales.TryGetValue(d.Id, out var l) ? l : null, languageId)).ToList();
    }

    protected virtual DealCardModel BuildCard(Deal deal) => BuildCard(deal, null, 0);

    protected virtual DealCardModel BuildCard(Deal deal, IList<DealLocale>? locales, int languageId)
    {
        var settings = _settingService.LoadSettingAsync<DealsSettings>().GetAwaiter().GetResult();
        return new DealCardModel
        {
            Id = deal.Id,
            Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
            ProductName = DealFormatter.Sanitize(Localized(locales, languageId, l => l.ProductName, deal.ProductName), 400),
            ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
            ShortDescription = DealFormatter.ShortDescription(Localized(locales, languageId, l => l.Description, deal.Description)),
            DiscountLabel = DealFormatter.DiscountLabel(deal),
            DiscountBadge = DealFormatter.DiscountBadge(deal),
            Price = deal.Price,
            OriginalPrice = deal.OriginalPrice,
            PriceText = DealFormatter.HasPrice(deal) ? $"${deal.Price:0.00}" : string.Empty,
            OriginalPriceText = deal.OriginalPrice > 0 && deal.OriginalPrice > deal.Price ? $"${deal.OriginalPrice:0.00}" : string.Empty,
            DiscountPercent = DealFormatter.EffectiveDiscountPercent(deal),
            BuyButtonText = Localized(locales, languageId, l => l.BuyButtonText,
                !string.IsNullOrWhiteSpace(deal.BuyButtonText)
                    ? deal.BuyButtonText.Trim()
                    : (string.IsNullOrWhiteSpace(settings.BuyButtonText) ? DealText.GetThisDeal : settings.BuyButtonText.Trim())),
            CouponCode = (deal.CouponCode ?? string.Empty).Trim(),
            CategoryName = string.IsNullOrWhiteSpace(deal.CategoryName) ? DealText.Uncategorized : deal.CategoryName.Trim(),
            PageUrl = GetDealUrl(deal),
            BuyUrl = GetBuyUrl(deal.Id),
            ExpireDate = deal.ExpireDate,
            ExpireLabel = DealFormatter.ExpireLabel(deal.ExpireDate)
        };
    }

    protected virtual DealPriceHistoryModel BuildPriceRow(DealPriceHistory row) => new()
    {
        Id = row.Id,
        DealId = row.DealId,
        Price = row.Price,
        OriginalPrice = row.OriginalPrice,
        RecordedOnUtc = row.RecordedOnUtc,
        VerificationSource = row.VerificationSource
    };

    protected static string Truncate(string value, int maxLength) =>
        string.IsNullOrEmpty(value) || value.Length <= maxLength
            ? value
            : value[..maxLength].TrimEnd() + "…";

    #endregion
}
