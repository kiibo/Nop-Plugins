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

    public DealPublisherService(IDealService dealService,
        ISettingService settingService,
        ICategoryService categoryService,
        IWebHelper webHelper)
    {
        _dealService = dealService;
        _settingService = settingService;
        _categoryService = categoryService;
        _webHelper = webHelper;
    }

    #region SEO

    public virtual async Task<DealSeoModel> BuildSeoAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        var productName = DealFormatter.Sanitize(deal.ProductName, 400);
        var discount = DealFormatter.DiscountLabel(deal);
        var coupon = (deal.CouponCode ?? string.Empty).Trim();
        var categoryName = await GetCategoryNameAsync(deal.CategoryId);
        var validUntil = deal.ExpireDate.ToString("MMM d, yyyy");

        //title: "Product name - 25% off Deal" (avoid "…coupon deal Deal")
        var metaTitle = discount.Contains("deal", StringComparison.OrdinalIgnoreCase)
            ? $"{productName} - {discount}"
            : $"{productName} - {discount} Deal";
        if (!string.IsNullOrEmpty(categoryName))
            metaTitle = $"{metaTitle} | {categoryName}";
        metaTitle = Truncate(metaTitle, 70);

        //description: offer summary + validity + tagline
        var summary = DealFormatter.ShortDescription(deal.Description, 110);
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
        var deals = await _dealService.GetVisibleDealsAsync(count > 0 ? count : 6);
        var categoryNames = await GetCategoryNamesAsync(deals.Select(d => d.CategoryId));

        return new DealsWidgetModel
        {
            Heading = heading,
            SubHeading = subHeading,
            ViewAllUrl = GetListUrl(),
            Deals = deals.Select(d => BuildCard(d, categoryNames)).ToList()
        };
    }

    public virtual async Task<DealsPageModel> BuildDealsPageModelAsync(int categoryId, string? search, int pageIndex, int pageSize)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        //category navigation with live counts
        var allVisible = await _dealService.GetVisibleDealsAsync();
        var categoryNames = await GetCategoryNamesAsync(allVisible.Select(d => d.CategoryId));

        var categories = allVisible
            .GroupBy(d => d.CategoryId)
            .Select(g => new DealCategoryModel
            {
                CategoryId = g.Key,
                Name = categoryNames.TryGetValue(g.Key, out var name) ? name : "Uncategorized",
                DealCount = g.Count(),
                Url = g.Key > 0 ? GetCategoryUrl(g.Key) : GetListUrl()
            })
            .OrderBy(c => c.Name)
            .ToList();

        //visible deals of the requested category, optionally narrowed by the search term
        var deals = categoryId > 0
            ? allVisible.Where(d => d.CategoryId == categoryId).ToList()
            : allVisible;

        search = (search ?? string.Empty).Trim();
        if (search.Length > 0)
        {
            deals = deals.Where(d =>
                (d.ProductName ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || (d.Asin ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase)
                || (d.CouponCode ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        pageSize = pageSize > 0 ? pageSize : 12;
        pageIndex = Math.Max(0, pageIndex);
        var paged = deals.Skip(pageIndex * pageSize).Take(pageSize).ToList();

        //SEO
        var title = $"{settings.WidgetTitle} - {settings.WidgetSubtitle}";
        if (categoryId > 0 && categoryNames.TryGetValue(categoryId, out var currentCategory))
            title = $"{currentCategory} Deals - {settings.WidgetTitle}";
        else if (search.Length > 0)
            title = $"Search: {search} - {settings.WidgetTitle}";

        var metaDescription = $"{settings.WidgetTitle}: {settings.WidgetSubtitle}. "
            + $"{deals.Count} live deals with coupons, discounts and smarter buying ideas — updated regularly.";

        return new DealsPageModel
        {
            MetaTitle = Truncate(title, 70),
            MetaDescription = Truncate(metaDescription, 160),
            MetaKeywords = "deals, discounts, coupons, savings, amazon deals, smart buying",
            CanonicalUrl = categoryId > 0 ? GetCategoryUrl(categoryId) : GetListUrl(),
            Heading = settings.WidgetTitle,
            SubHeading = settings.WidgetSubtitle,
            Search = search,
            CategoryId = categoryId,
            CategoryName = categoryId > 0 && categoryNames.TryGetValue(categoryId, out var catName) ? catName : null,
            Deals = paged.Select(d => BuildCard(d, categoryNames)).ToList(),
            Categories = categories,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = deals.Count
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
        var categoryNames = await GetCategoryNamesAsync(new[] { deal.CategoryId });
        var latestPrice = await _dealService.GetLatestPriceAsync(deal.Id);
        var priceHistory = await _dealService.GetPriceHistoryAsync(deal.Id);

        var related = (await _dealService.GetVisibleDealsAsync(0, deal.CategoryId))
            .Where(d => d.Id != deal.Id)
            .Take(4)
            .ToList();
        var relatedNames = await GetCategoryNamesAsync(related.Select(d => d.CategoryId));

        return new DealDetailsModel
        {
            MetaTitle = seo.MetaTitle,
            MetaDescription = seo.MetaDescription,
            MetaKeywords = seo.MetaKeywords,
            CanonicalUrl = GetDealUrl(deal),
            Id = deal.Id,
            Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
            ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
            ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
            Description = DealFormatter.Sanitize(deal.Description, 4000),
            DiscountLabel = DealFormatter.DiscountLabel(deal),
            DiscountBadge = DealFormatter.DiscountBadge(deal),
            CouponCode = (deal.CouponCode ?? string.Empty).Trim(),
            ShowCouponCode = settings.ShowCouponCode,
            CategoryName = categoryNames.TryGetValue(deal.CategoryId, out var name) ? name : "Uncategorized",
            CategoryUrl = deal.CategoryId > 0 ? GetCategoryUrl(deal.CategoryId) : GetListUrl(),
            AmazonUrl = (deal.AmazonUrl ?? string.Empty).Trim(),
            BuyUrl = GetBuyUrl(deal.Id),
            BuyButtonText = string.IsNullOrWhiteSpace(settings.BuyButtonText) ? "Get This Deal" : settings.BuyButtonText.Trim(),
            StartDate = deal.StartDate,
            ExpireDate = deal.ExpireDate,
            ExpireLabel = DealFormatter.ExpireLabel(deal.ExpireDate),
            StartLabel = DealFormatter.StartLabel(deal.StartDate),
            IsExpired = deal.ExpireDate < DateTime.UtcNow,
            IsNotYetActive = deal.StartDate > DateTime.UtcNow,
            Source = DealFormatter.Sanitize(deal.Source, 100),
            LatestPrice = latestPrice == null ? null : BuildPriceRow(latestPrice),
            PriceHistory = priceHistory.Take(10).Select(BuildPriceRow).ToList(),
            RelatedDeals = related.Select(d => BuildCard(d, relatedNames)).ToList(),
            ListingUrl = GetListUrl()
        };
    }

    #endregion

    #region Admin publisher module

    public virtual async Task<PublisherModel> BuildPublisherModelAsync(int categoryId, int statusId)
    {
        var deals = await _dealService.SearchDealsAsync(null, statusId, categoryId, null, 0, 500);
        var categoryNames = await GetCategoryNamesAsync(deals.Select(d => d.CategoryId));

        var items = new List<PublisherItemModel>();
        foreach (var deal in deals)
        {
            var seo = await BuildSeoAsync(deal);
            items.Add(new PublisherItemModel
            {
                Id = deal.Id,
                ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
                CategoryName = categoryNames.TryGetValue(deal.CategoryId, out var name) ? name : "Uncategorized",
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
            .GroupBy(d => d.CategoryId)
            .Select(g => new PublisherCategoryModel
            {
                CategoryId = g.Key,
                Name = g.Key > 0 && categoryNames.TryGetValue(g.Key, out var n) ? n : "Uncategorized",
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

    protected virtual DealCardModel BuildCard(Deal deal, IDictionary<int, string> categoryNames)
    {
        return new DealCardModel
        {
            Id = deal.Id,
            Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
            ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
            ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
            ShortDescription = DealFormatter.ShortDescription(deal.Description),
            DiscountLabel = DealFormatter.DiscountLabel(deal),
            DiscountBadge = DealFormatter.DiscountBadge(deal),
            CouponCode = (deal.CouponCode ?? string.Empty).Trim(),
            CategoryName = categoryNames.TryGetValue(deal.CategoryId, out var name) ? name : "Uncategorized",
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

    protected virtual async Task<string> GetCategoryNameAsync(int categoryId)
    {
        if (categoryId <= 0)
            return string.Empty;

        var category = await _categoryService.GetCategoryByIdAsync(categoryId);
        return category?.Name ?? string.Empty;
    }

    protected virtual async Task<IDictionary<int, string>> GetCategoryNamesAsync(IEnumerable<int> categoryIds)
    {
        var names = new Dictionary<int, string>();
        foreach (var id in categoryIds.Where(id => id > 0).Distinct())
        {
            names[id] = await GetCategoryNameAsync(id);
        }
        return names;
    }

    protected static string Truncate(string value, int maxLength) =>
        string.IsNullOrEmpty(value) || value.Length <= maxLength
            ? value
            : value[..maxLength].TrimEnd() + "…";

    #endregion
}
