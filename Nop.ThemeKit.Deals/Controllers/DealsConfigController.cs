using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;
using Nop.Plugin.ThemeKit.Deals.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.ScheduleTasks;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.Deals.Controllers;

/// <summary>
/// Admin area of ThemeKit Deals — four modules on one configuration surface:
/// 1. Deal Collector  (settings, manual entry, deal list, submission API info)
/// 2. Deal Validator  (product matching, ASIN checks, deal verification, validity management)
/// 3. Deal Publisher  (generated English pages, categories, SEO metadata)
/// 4. Deal Analytics  (page views, purchase clicks, expired deal ratio)
/// </summary>
[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class DealsConfigController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;
    protected readonly IDealService _dealService;
    protected readonly IDealValidationService _validationService;
    protected readonly IDealPublisherService _publisherService;
    protected readonly IDealAnalyticsService _analyticsService;
    protected readonly ICategoryService _categoryService;
    protected readonly IProductService _productService;
    protected readonly IScheduleTaskService _scheduleTaskService;
    protected readonly Nop.Services.Localization.ILanguageService _languageService;
    protected readonly IDealLinkScraper _linkScraper;
    protected readonly IDealSyncService _syncService;

    public DealsConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IDealService dealService,
        IDealValidationService validationService,
        IDealPublisherService publisherService,
        IDealAnalyticsService analyticsService,
        ICategoryService categoryService,
        IProductService productService,
        IScheduleTaskService scheduleTaskService,
        Nop.Services.Localization.ILanguageService languageService,
        IDealLinkScraper linkScraper,
        IDealSyncService syncService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _dealService = dealService;
        _validationService = validationService;
        _publisherService = publisherService;
        _analyticsService = analyticsService;
        _categoryService = categoryService;
        _productService = productService;
        _scheduleTaskService = scheduleTaskService;
        _languageService = languageService;
        _linkScraper = linkScraper;
        _syncService = syncService;
    }

    #region Settings (Deal Collector — configuration)

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();

        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            ShowOnHomePage = settings.ShowOnHomePage,
            HomePagePosition = settings.HomePagePosition,
            NumberOfDeals = settings.NumberOfDeals,
            ListPageSize = settings.ListPageSize,
            WidgetTitle = settings.WidgetTitle,
            WidgetSubtitle = settings.WidgetSubtitle,
            BuyButtonText = settings.BuyButtonText,
            ShowCouponCode = settings.ShowCouponCode,
            ApiEnabled = settings.ApiEnabled,
            ApiToken = settings.ApiToken,
            AuthorizedSources = settings.AuthorizedSources,
            ExpiryCheckIntervalMinutes = settings.ExpiryCheckIntervalMinutes,
            GeoRestrictionEnabled = settings.GeoRestrictionEnabled,
            GeoAllowedCountries = settings.GeoAllowedCountries,
            GeoCountryHeader = settings.GeoCountryHeader,
            GeoAllowUnknown = settings.GeoAllowUnknown,
            ShowAffiliateDisclaimer = settings.ShowAffiliateDisclaimer,
            AffiliateDisclaimerText = settings.AffiliateDisclaimerText,
            HomePagePositions = BuildPositionList()
        };

        //per-language heading / subtitle (resource value, falling back to the configured default)
        var languages = await _languageService.GetAllLanguagesAsync(false);
        foreach (var language in languages)
        {
            var heading = await _localizationService.GetResourceAsync("Plugins.ThemeKit.Deals.Public.Heading",
                language.Id, logIfNotFound: false, defaultValue: string.Empty, returnEmptyIfNotFound: true);
            var subHeading = await _localizationService.GetResourceAsync("Plugins.ThemeKit.Deals.Public.SubHeading",
                language.Id, logIfNotFound: false, defaultValue: string.Empty, returnEmptyIfNotFound: true);
            model.HeadingLocales.Add(new HeadingLocaleModel
            {
                LanguageId = language.Id,
                LanguageName = language.Name,
                Heading = string.IsNullOrWhiteSpace(heading) ? settings.WidgetTitle : heading,
                SubHeading = string.IsNullOrWhiteSpace(subHeading) ? settings.WidgetSubtitle : subHeading
            });
        }

        model.TotalDeals = await _dealService.GetTotalCountAsync();
        model.ActiveDeals = await _dealService.GetCountByStatusAsync(DealStatus.Active);
        model.PendingDeals = await _dealService.GetCountByStatusAsync(DealStatus.Pending);
        model.ExpiredDeals = await _dealService.GetCountByStatusAsync(DealStatus.Expired);
        model.RejectedDeals = await _dealService.GetCountByStatusAsync(DealStatus.Rejected);

        return View("~/Plugins/ThemeKit.Deals/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        settings.Enabled = model.Enabled;
        settings.ShowOnHomePage = model.ShowOnHomePage;
        settings.HomePagePosition = Enum.IsDefined(typeof(HomePagePosition), model.HomePagePosition)
            ? model.HomePagePosition
            : (int)HomePagePosition.HomepageTop;
        settings.NumberOfDeals = Math.Max(1, Math.Min(24, model.NumberOfDeals));
        settings.ListPageSize = Math.Max(1, Math.Min(48, model.ListPageSize));
        settings.WidgetTitle = DealFormatter.Sanitize(model.WidgetTitle, 200);
        if (string.IsNullOrWhiteSpace(settings.WidgetTitle))
            settings.WidgetTitle = "Discover Better Deals";
        settings.WidgetSubtitle = DealFormatter.Sanitize(model.WidgetSubtitle, 300);
        if (string.IsNullOrWhiteSpace(settings.WidgetSubtitle))
            settings.WidgetSubtitle = "Find useful products, real savings and smarter buying ideas";
        settings.BuyButtonText = DealFormatter.Sanitize(model.BuyButtonText, 100);
        if (string.IsNullOrWhiteSpace(settings.BuyButtonText))
            settings.BuyButtonText = "Get This Deal";
        settings.ShowCouponCode = model.ShowCouponCode;
        settings.ApiEnabled = model.ApiEnabled;
        settings.ApiToken = (model.ApiToken ?? string.Empty).Trim();
        settings.AuthorizedSources = DealFormatter.Sanitize(model.AuthorizedSources, 2000);
        settings.ExpiryCheckIntervalMinutes = Math.Max(5, Math.Min(1440, model.ExpiryCheckIntervalMinutes));
        settings.GeoRestrictionEnabled = model.GeoRestrictionEnabled;
        settings.GeoAllowedCountries = DealFormatter.Sanitize(model.GeoAllowedCountries, 200);
        settings.GeoCountryHeader = DealFormatter.Sanitize(model.GeoCountryHeader, 100);
        if (string.IsNullOrWhiteSpace(settings.GeoCountryHeader))
            settings.GeoCountryHeader = "CF-IPCountry";
        settings.GeoAllowUnknown = model.GeoAllowUnknown;
        settings.ShowAffiliateDisclaimer = model.ShowAffiliateDisclaimer;
        settings.AffiliateDisclaimerText = DealFormatter.Sanitize(model.AffiliateDisclaimerText, 1000);

        await _settingService.SaveSettingAsync(settings);

        //per-language heading / subtitle saved as locale resources
        if (model.HeadingLocales != null)
        {
            foreach (var row in model.HeadingLocales.Where(l => l.LanguageId > 0))
            {
                var heading = DealFormatter.Sanitize(row.Heading, 200);
                var subHeading = DealFormatter.Sanitize(row.SubHeading, 300);
                if (!string.IsNullOrWhiteSpace(heading))
                    await _localizationService.AddOrUpdateLocaleResourceAsync(
                        new Dictionary<string, string> { ["Plugins.ThemeKit.Deals.Public.Heading"] = heading }, row.LanguageId);
                if (!string.IsNullOrWhiteSpace(subHeading))
                    await _localizationService.AddOrUpdateLocaleResourceAsync(
                        new Dictionary<string, string> { ["Plugins.ThemeKit.Deals.Public.SubHeading"] = subHeading }, row.LanguageId);
            }
        }

        //keep the scheduled expiry task in sync with the interval
        var task = await _scheduleTaskService.GetTaskByTypeAsync(DealsDefaults.ExpiryTaskType);
        if (task != null)
        {
            task.Seconds = settings.ExpiryCheckIntervalMinutes * 60;
            await _scheduleTaskService.UpdateTaskAsync(task);
        }

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction(nameof(Configure));
    }

    #endregion

    #region Module 1 — Deal Collector

    [HttpGet]
    public async Task<IActionResult> Collector(string? search = null, int statusId = -1, string? categoryName = null,
        string? source = null, int pageIndex = 0)
    {
        await EnsureHintResourcesAsync();

        const int pageSize = 20;
        var deals = await _dealService.SearchDealsAsync(search, statusId, 0, source, 0, int.MaxValue);
        if (!string.IsNullOrWhiteSpace(categoryName))
            deals = deals.Where(d => string.Equals((d.CategoryName ?? string.Empty).Trim(), categoryName.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        var total = deals.Count;
        deals = deals.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        var ids = deals.Select(d => d.Id).ToList();
        var views = await _analyticsService.GetPageViewsByDealAsync(ids);
        var clicks = await _analyticsService.GetPurchaseClicksByDealAsync(ids);
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        var model = new CollectorModel
        {
            Search = search,
            StatusId = statusId,
            CategoryName = categoryName,
            Source = source,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = total,
            Statuses = BuildStatusList(),
            Categories = await BuildCategoryNameListAsync(),
            Sources = await _dealService.GetDistinctSourcesAsync(),
            ApiEnabled = settings.ApiEnabled,
            ApiConfigured = !string.IsNullOrWhiteSpace(settings.ApiToken)
        };

        foreach (var deal in deals)
        {
            model.Deals.Add(new DealListItemModel
            {
                Id = deal.Id,
                Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
                ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
                ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
                CategoryName = string.IsNullOrWhiteSpace(deal.CategoryName) ? DealText.Uncategorized : deal.CategoryName.Trim(),
                DiscountLabel = DealFormatter.DiscountLabel(deal),
                Source = DealFormatter.Sanitize(deal.Source, 100),
                Status = deal.Status,
                StatusLabel = DealFormatter.StatusLabel(deal.Status),
                StartDate = deal.StartDate,
                ExpireDate = deal.ExpireDate,
                CreatedOnUtc = deal.CreatedOnUtc,
                PageViews = views.TryGetValue(deal.Id, out var v) ? v : 0,
                PurchaseClicks = clicks.TryGetValue(deal.Id, out var c) ? c : 0,
                IsPublished = deal.Status == (int)DealStatus.Active
            });
        }

        return View("~/Plugins/ThemeKit.Deals/Views/Collector.cshtml", model);
    }

    [HttpGet]
    public async Task<IActionResult> DealEdit(int id = 0)
    {
        await EnsureHintResourcesAsync();

        var model = new DealModel
        {
            Status = (int)DealStatus.Pending,
            StartDate = DateTime.UtcNow,
            ExpireDate = DateTime.UtcNow.AddDays(30)
        };

        if (id > 0)
        {
            var deal = await _dealService.GetDealByIdAsync(id);
            if (deal == null)
                return RedirectToAction(nameof(Collector));

            model = MapDealModel(deal);
        }

        await FillDealSelectListsAsync(model);
        await FillDealLocalesAsync(model);
        return View("~/Plugins/ThemeKit.Deals/Views/DealEdit.cshtml", model);
    }

    /// <summary>AJAX: fetches title / description / image from a product link for the deal form.</summary>
    [HttpPost]
    public async Task<IActionResult> ScrapeLink(string url)
    {
        var result = await _linkScraper.ScrapeAsync(url);
        return Json(new
        {
            success = result.Success,
            error = result.Error,
            finalUrl = result.FinalUrl,
            title = result.Title,
            description = result.Description,
            imageUrl = result.ImageUrl
        });
    }

    /// <summary>Site-to-site sync: import deals from another store running this plugin.</summary>
    public async Task<IActionResult> Import()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.Deals/Views/Import.cshtml", new ImportModel());
    }

    /// <summary>AJAX: fetches the deal list of the source site.</summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> FetchRemote([FromBody] ImportModel model)
    {
        var result = await _syncService.FetchRemoteDealsAsync(model?.SourceUrl ?? string.Empty, model?.Token ?? string.Empty);
        if (!result.Success)
            return Json(new { success = false, error = result.Error });

        //flag deals that were already imported from this site
        var site = new Uri(result.Site!.StartsWith("http") ? result.Site : "https://" + result.Site).Host.ToLowerInvariant();
        var rows = new List<object>();
        foreach (var d in result.Deals)
        {
            var existing = await _dealService.GetDealBySourceAsync(site, d.Id);
            rows.Add(new
            {
                id = d.Id,
                productName = d.ProductName,
                imageUrl = d.ImageUrl,
                price = d.Price > 0 ? $"${d.Price:0.00}" : "",
                originalPrice = d.OriginalPrice > 0 && d.OriginalPrice > d.Price ? $"${d.OriginalPrice:0.00}" : "",
                categoryName = d.CategoryName,
                expireDate = d.ExpireDate.ToString("yyyy-MM-dd"),
                status = d.Status,
                alreadyImported = existing != null
            });
        }

        return Json(new { success = true, site = result.Site, deals = rows, raw = result.Deals });
    }

    /// <summary>AJAX: imports the selected deals.</summary>
    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> ImportSelected([FromBody] ImportSelectedRequest request)
    {
        if (request?.Deals == null || request.Deals.Count == 0)
            return Json(new { success = false, error = "No deals selected." });

        var site = (request.SourceSite ?? string.Empty).Trim();
        var result = await _syncService.ImportDealsAsync(site, request.Deals, request.Publish, request.UpdateExisting);
        return Json(new
        {
            success = true,
            imported = result.Imported,
            updated = result.Updated,
            skipped = result.Skipped,
            errors = result.Errors
        });
    }

    [HttpPost]
    public async Task<IActionResult> DealEdit(DealModel model)
    {
        var deal = model.Id > 0 ? await _dealService.GetDealByIdAsync(model.Id) : new Deal();
        if (deal == null)
            return RedirectToAction(nameof(Collector));

        //manual entry = collector input, sanitized like the API submissions
        deal.Asin = (model.Asin ?? string.Empty).Trim().ToUpperInvariant();
        deal.ProductName = DealFormatter.Sanitize(model.ProductName, 400);
        deal.ImageUrl = DealFormatter.Sanitize(model.ImageUrl, 1000);
        deal.Description = DealFormatter.Sanitize(model.Description, 4000);
        deal.CategoryId = 0;
        deal.CategoryName = DealFormatter.Sanitize(model.CategoryName, 100);
        deal.Price = Math.Max(0, model.Price);
        deal.OriginalPrice = Math.Max(0, model.OriginalPrice);
        deal.BuyButtonText = DealFormatter.Sanitize(model.BuyButtonText, 100);
        deal.AffiliateUrl = DealFormatter.Sanitize(model.AffiliateUrl, 1000);
        deal.DiscountType = Enum.IsDefined(typeof(DealDiscountType), model.DiscountType)
            ? model.DiscountType
            : (int)DealDiscountType.Other;
        deal.DiscountPercent = Math.Max(0, Math.Min(100, model.DiscountPercent));
        deal.CouponCode = DealFormatter.Sanitize(model.CouponCode, 100);
        deal.Source = string.IsNullOrWhiteSpace(DealFormatter.Sanitize(model.Source, 100))
            ? "manual"
            : DealFormatter.Sanitize(model.Source, 100);
        deal.StartDate = model.StartDate ?? DateTime.UtcNow;
        deal.ExpireDate = model.ExpireDate ?? DateTime.UtcNow.AddDays(30);

        if (model.Id > 0)
        {
            deal.Status = Enum.IsDefined(typeof(DealStatus), model.Status) ? model.Status : deal.Status;
            await _dealService.UpdateDealAsync(deal);
            _notificationService.SuccessNotification("Deal updated");
        }
        else
        {
            deal.Status = (int)DealStatus.Pending;
            await _dealService.InsertDealAsync(deal);
            _notificationService.SuccessNotification("Deal added — it is pending validation");
        }

        return RedirectToAction(nameof(Collector));
    }

    [HttpGet]
    public async Task<IActionResult> DealDelete(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null)
        {
            await _dealService.DeleteDealAsync(deal);
            _notificationService.SuccessNotification("Deal deleted");
        }

        return RedirectToAction(nameof(Collector));
    }

    #endregion

    #region Module 2 — Deal Validator

    [HttpGet]
    public async Task<IActionResult> Validator(int? dealId = null, string? matchSearch = null)
    {
        await EnsureHintResourcesAsync();

        var model = new ValidatorModel();

        //queue: pending deals first, then everything else (newest first), capped for speed
        var deals = await _dealService.SearchDealsAsync(null, -1, 0, null, 0, 20);
        deals = deals
            .OrderBy(d => d.Status == (int)DealStatus.Pending ? 0 : 1)
            .ThenByDescending(d => d.CreatedOnUtc)
            .ToList();

        foreach (var deal in deals)
        {
            var checks = await _validationService.ValidateAsync(deal);
            model.Queue.Add(new ValidatorQueueItemModel
            {
                Id = deal.Id,
                Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
                ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
                Source = DealFormatter.Sanitize(deal.Source, 100),
                Status = deal.Status,
                StatusLabel = DealFormatter.StatusLabel(deal.Status),
                StartDate = deal.StartDate,
                ExpireDate = deal.ExpireDate,
                ErrorCount = checks.Count(c => c.IsError),
                WarningCount = checks.Count(c => c.IsWarning),
                CanPublish = checks.All(c => !c.IsError) && deal.ExpireDate >= DateTime.UtcNow
            });
        }

        if (dealId.HasValue && dealId.Value > 0)
        {
            var deal = await _dealService.GetDealByIdAsync(dealId.Value);
            if (deal != null)
            {
                var checks = await _validationService.ValidateAsync(deal);
                var priceHistory = await _dealService.GetPriceHistoryAsync(deal.Id);
                var term = string.IsNullOrWhiteSpace(matchSearch) ? deal.ProductName : matchSearch;

                model.Detail = new ValidatorDetailModel
                {
                    Id = deal.Id,
                    Asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant(),
                    ProductName = DealFormatter.Sanitize(deal.ProductName, 400),
                    ImageUrl = DealFormatter.SafeImageUrl(deal.ImageUrl),
                    Description = DealFormatter.Sanitize(deal.Description, 4000),
                    CategoryName = string.IsNullOrWhiteSpace(deal.CategoryName) ? DealText.Uncategorized : deal.CategoryName.Trim(),
                    AffiliateUrl = (deal.AffiliateUrl ?? string.Empty).Trim(),
                    DiscountLabel = DealFormatter.DiscountLabel(deal),
                    CouponCode = (deal.CouponCode ?? string.Empty).Trim(),
                    Source = DealFormatter.Sanitize(deal.Source, 100),
                    Status = deal.Status,
                    StatusLabel = DealFormatter.StatusLabel(deal.Status),
                    StartDate = deal.StartDate,
                    ExpireDate = deal.ExpireDate,
                    CreatedOnUtc = deal.CreatedOnUtc,
                    IsPublished = deal.Status == (int)DealStatus.Active,
                    Checks = checks,
                    ProductMatches = await _validationService.MatchProductsAsync(term),
                    MatchSearch = term,
                    PriceHistory = priceHistory.Select(p => new DealPriceHistoryModel
                    {
                        Id = p.Id,
                        DealId = p.DealId,
                        Price = p.Price,
                        OriginalPrice = p.OriginalPrice,
                        RecordedOnUtc = p.RecordedOnUtc,
                        VerificationSource = p.VerificationSource
                    }).ToList(),
                    Categories = await BuildCategoryNameListAsync()
                };
            }
        }

        return View("~/Plugins/ThemeKit.Deals/Views/Validator.cshtml", model);
    }

    /// <summary>Runs the full check suite over one deal (no state change).</summary>
    [HttpPost]
    public async Task<IActionResult> ValidateDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal == null)
            return RedirectToAction(nameof(Validator));

        var checks = await _validationService.ValidateAsync(deal);
        var errors = checks.Count(c => c.IsError);
        var warnings = checks.Count(c => c.IsWarning);

        if (errors > 0)
            _notificationService.ErrorNotification($"Validation found {errors} error(s) and {warnings} warning(s).");
        else if (warnings > 0)
            _notificationService.WarningNotification($"Validation passed with {warnings} warning(s).");
        else
            _notificationService.SuccessNotification("Validation passed — all checks are green.");

        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    /// <summary>Publishes the deal after successful verification (module 2 → module 3).</summary>
    [HttpPost]
    public async Task<IActionResult> ApproveDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal == null)
            return RedirectToAction(nameof(Validator));

        var checks = await _validationService.ValidateAsync(deal);
        var errors = checks.Count(c => c.IsError);
        if (errors > 0)
        {
            _notificationService.ErrorNotification($"Cannot publish: fix {errors} validation error(s) first.");
            return RedirectToAction(nameof(Validator), new { dealId = id });
        }

        if (deal.ExpireDate < DateTime.UtcNow)
        {
            _notificationService.ErrorNotification("Cannot publish: the deal is expired. Extend the expire date first.");
            return RedirectToAction(nameof(Validator), new { dealId = id });
        }

        await _publisherService.PublishAsync(deal);
        _notificationService.SuccessNotification("Deal verified and published");
        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    [HttpPost]
    public async Task<IActionResult> RejectDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null)
        {
            await _dealService.SetStatusAsync(deal, DealStatus.Rejected);
            _notificationService.SuccessNotification("Deal rejected");
        }

        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    /// <summary>Product matching: records a price verification from a matched store product.</summary>
    [HttpPost]
    public async Task<IActionResult> RecordProductPrice(int id, int productId)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        var product = await _productService.GetProductByIdAsync(productId);

        if (deal != null && product != null)
        {
            await _validationService.RecordProductPriceAsync(deal, product);
            _notificationService.SuccessNotification($"Price of '{product.Name}' recorded as verified price.");
        }

        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    /// <summary>Validity management: extends the expire date.</summary>
    [HttpPost]
    public async Task<IActionResult> ExtendDeal(int id, int days)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null && days > 0)
        {
            await _dealService.ExtendDealAsync(deal, days);
            _notificationService.SuccessNotification($"Validity extended by {days} day(s)");
        }

        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    /// <summary>Validity management: ends the deal now.</summary>
    [HttpPost]
    public async Task<IActionResult> ExpireDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null)
        {
            await _dealService.ExpireNowAsync(deal);
            _notificationService.SuccessNotification("Deal marked as expired");
        }

        return RedirectToAction(nameof(Validator), new { dealId = id });
    }

    /// <summary>Admin preview of the generated page (works before publishing).</summary>
    [HttpGet]
    public async Task<IActionResult> PreviewDeal(int id)
    {
        var model = await _publisherService.BuildDealDetailsModelAsync(id, includeHidden: true);
        if (model == null)
            return RedirectToAction(nameof(Publisher));

        return View("~/Plugins/ThemeKit.Deals/Views/DealDetailsPage.cshtml", model);
    }

    #endregion

    #region Module 3 — Deal Publisher

    [HttpGet]
    public async Task<IActionResult> Publisher(int categoryId = 0, int statusId = -1)
    {
        await EnsureHintResourcesAsync();
        var model = await _publisherService.BuildPublisherModelAsync(categoryId, statusId);
        return View("~/Plugins/ThemeKit.Deals/Views/Publisher.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> PublishDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null)
        {
            if (deal.ExpireDate < DateTime.UtcNow)
                _notificationService.ErrorNotification("Cannot publish an expired deal — extend the expire date first.");
            else
            {
                await _publisherService.PublishAsync(deal);
                _notificationService.SuccessNotification("Deal published");
            }
        }

        return RedirectToAction(nameof(Publisher));
    }

    [HttpPost]
    public async Task<IActionResult> UnpublishDeal(int id)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal != null)
        {
            await _publisherService.UnpublishAsync(deal);
            _notificationService.SuccessNotification("Deal unpublished");
        }

        return RedirectToAction(nameof(Publisher));
    }

    #endregion

    #region Module 4 — Deal Analytics

    [HttpGet]
    public async Task<IActionResult> Analytics()
    {
        await EnsureHintResourcesAsync();
        var model = await _analyticsService.GetStatsAsync();
        return View("~/Plugins/ThemeKit.Deals/Views/Analytics.cshtml", model);
    }

    /// <summary>Runs the expiry maintenance now (same as the scheduled task).</summary>
    [HttpPost]
    public async Task<IActionResult> RunMaintenance()
    {
        var count = await _dealService.RunValidityMaintenanceAsync();
        _notificationService.SuccessNotification(count > 0
            ? $"{count} deal(s) moved to the expired status"
            : "Nothing to do — no deal reached its expire date");

        return RedirectToAction(nameof(Analytics));
    }

    #endregion

    #region Helpers

    protected virtual DealModel MapDealModel(Deal deal) => new()
    {
        Id = deal.Id,
        Asin = deal.Asin,
        ProductName = deal.ProductName,
        ImageUrl = deal.ImageUrl,
        Description = deal.Description,
        CategoryName = deal.CategoryName,
        Price = deal.Price,
        OriginalPrice = deal.OriginalPrice,
        BuyButtonText = deal.BuyButtonText,
        AffiliateUrl = deal.AffiliateUrl,
        DiscountType = deal.DiscountType,
        DiscountPercent = deal.DiscountPercent,
        CouponCode = deal.CouponCode,
        Source = deal.Source,
        Status = deal.Status,
        StartDate = deal.StartDate,
        ExpireDate = deal.ExpireDate,
        CreatedOnUtc = deal.CreatedOnUtc
    };

    protected virtual async Task FillDealLocalesAsync(DealModel model)
    {
        var languages = await _languageService.GetAllLanguagesAsync(false);
        var existing = model.Id > 0
            ? await _dealService.GetDealLocalesAsync(model.Id)
            : new List<Domain.DealLocale>();

        model.Locales = languages.Select(language =>
        {
            var row = existing.FirstOrDefault(l => l.LanguageId == language.Id);
            return new DealLocaleModel
            {
                LanguageId = language.Id,
                LanguageName = language.Name,
                ProductName = row?.ProductName,
                Description = row?.Description,
                BuyButtonText = row?.BuyButtonText
            };
        }).ToList();
    }

    protected virtual async Task FillDealSelectListsAsync(DealModel model)
    {
        model.CategorySuggestions = (await _dealService.GetDistinctCategoryNamesAsync()).ToList();
        model.DiscountTypes = Enum.GetValues<DealDiscountType>()
            .Select(t => new SelectListItem
            {
                Value = ((int)t).ToString(),
                Text = DealFormatter.DiscountTypeLabel((int)t),
                Selected = (int)t == model.DiscountType
            })
            .ToList();
        model.Statuses = BuildStatusList();
    }

    protected virtual async Task<IList<SelectListItem>> BuildCategoryNameListAsync()
    {
        var items = new List<SelectListItem>
        {
            new() { Value = "", Text = "All categories" }
        };

        foreach (var name in await _dealService.GetDistinctCategoryNamesAsync())
            items.Add(new SelectListItem { Value = name, Text = name });

        return items;
    }

    protected virtual IList<SelectListItem> BuildStatusList()
    {
        var items = new List<SelectListItem>
        {
            new() { Value = "-1", Text = "All statuses" }
        };

        items.AddRange(Enum.GetValues<DealStatus>()
            .Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = DealFormatter.StatusLabel((int)s)
            }));

        return items;
    }

    protected virtual IList<SelectListItem> BuildPositionList() => new List<SelectListItem>
    {
        new() { Value = "0", Text = "Top of the home page" },
        new() { Value = "1", Text = "Before the categories block" },
        new() { Value = "2", Text = "Before the best sellers block" },
        new() { Value = "3", Text = "Before the products block" },
        new() { Value = "4", Text = "Bottom of the home page" }
    };

    /// <summary>
    /// nop-native label + hint resources (the ? tooltip on admin labels).
    /// Idempotent — also covers upgrades where InstallAsync did not run again.
    /// </summary>
    [NonAction]
    public static async Task EnsureHintResourcesAsync(ILocalizationService localizationService)
    {
        var resources = new Dictionary<string, string>
        {
            //settings
            ["Plugins.ThemeKit.Deals.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.Deals.Enabled.Hint"] = "Master switch. When disabled, no widget and no public deal pages are served.",
            ["Plugins.ThemeKit.Deals.ShowOnHomePage"] = "Show on home page",
            ["Plugins.ThemeKit.Deals.ShowOnHomePage.Hint"] = "Show the \"Discover Better Deals\" widget on the home page.",
            ["Plugins.ThemeKit.Deals.HomePagePosition"] = "Home page position",
            ["Plugins.ThemeKit.Deals.HomePagePosition.Hint"] = "Where the widget is rendered on the home page.",
            ["Plugins.ThemeKit.Deals.NumberOfDeals"] = "Deals in the widget",
            ["Plugins.ThemeKit.Deals.NumberOfDeals.Hint"] = "How many deals the home page widget shows.",
            ["Plugins.ThemeKit.Deals.ListPageSize"] = "Listing page size",
            ["Plugins.ThemeKit.Deals.ListPageSize.Hint"] = "How many deals per page the public listing (/deals) shows.",
            ["Plugins.ThemeKit.Deals.WidgetTitle"] = "Frontend title",
            ["Plugins.ThemeKit.Deals.WidgetTitle.Hint"] = "Public heading of the widget and the listing page, e.g. \"Discover Better Deals\".",
            ["Plugins.ThemeKit.Deals.WidgetSubtitle"] = "Frontend subtitle",
            ["Plugins.ThemeKit.Deals.WidgetSubtitle.Hint"] = "Public sub-heading, e.g. \"Find useful products, real savings and smarter buying ideas\". The browser title is built as \"title - subtitle\".",
            ["Plugins.ThemeKit.Deals.BuyButtonText"] = "Buy button text",
            ["Plugins.ThemeKit.Deals.BuyButtonText.Hint"] = "Caption of the outbound purchase button on the generated deal pages.",
            ["Plugins.ThemeKit.Deals.ShowCouponCode"] = "Show coupon codes",
            ["Plugins.ThemeKit.Deals.ShowCouponCode.Hint"] = "Show the coupon code block on the generated deal pages.",
            ["Plugins.ThemeKit.Deals.ApiEnabled"] = "Submission API enabled",
            ["Plugins.ThemeKit.Deals.ApiEnabled.Hint"] = "Accept deals submitted by authorized data sources and suppliers through POST /deals-api/submit.",
            ["Plugins.ThemeKit.Deals.ApiToken"] = "Submission API token",
            ["Plugins.ThemeKit.Deals.ApiToken.Hint"] = "Access token required by the submission API (sent in the X-Deals-Token header). Leave empty to disable submissions even when the API is enabled.",
            ["Plugins.ThemeKit.Deals.AuthorizedSources"] = "Authorized sources",
            ["Plugins.ThemeKit.Deals.AuthorizedSources.Hint"] = "Comma separated list of authorized data source / supplier names. Empty = any source accepted. Submissions from other sources are rejected.",
            ["Plugins.ThemeKit.Deals.ExpiryCheckIntervalMinutes"] = "Expiry check interval (minutes)",
            ["Plugins.ThemeKit.Deals.ExpiryCheckIntervalMinutes.Hint"] = "How often the \"Deal expiry check\" scheduled task moves expired deals to the expired status.",

            //deal fields
            ["Plugins.ThemeKit.Deals.Deal.Asin"] = "ASIN",
            ["Plugins.ThemeKit.Deals.Deal.Asin.Hint"] = "Optional — Amazon Standard Identification Number, 10 alphanumeric characters (e.g. B01N5G5RNX). Only Amazon deals have one; leave empty for Woot and other stores.",
            ["Plugins.ThemeKit.Deals.Deal.ProductName"] = "Product name",
            ["Plugins.ThemeKit.Deals.Deal.ProductName.Hint"] = "Product name shown on the generated deal page and used for the SEO title.",
            ["Plugins.ThemeKit.Deals.Deal.ImageUrl"] = "Product image URL",
            ["Plugins.ThemeKit.Deals.Deal.ImageUrl.Hint"] = "Absolute http(s) URL of the product photo shown on the home page widget cards and deal pages (e.g. the Amazon image or your CDN). Leave empty for the neutral placeholder.",
            ["Plugins.ThemeKit.Deals.Deal.Description"] = "Description",
            ["Plugins.ThemeKit.Deals.Deal.Description.Hint"] = "English deal description. HTML is stripped automatically.",
            ["Plugins.ThemeKit.Deals.Deal.Category"] = "Category",
            ["Plugins.ThemeKit.Deals.Deal.CategoryName"] = "Category",
            ["Plugins.ThemeKit.Deals.Deal.CategoryName.Hint"] = "Free-form category name used to group deals on the listing page, e.g. Cooling or Power Banks. Leave empty for Uncategorized.",
            ["Plugins.ThemeKit.Deals.Deal.Price"] = "Deal price",
            ["Plugins.ThemeKit.Deals.Deal.Price.Hint"] = "Current price of the deal in USD, e.g. 9.99. Shown large and bold on the card and the deal page. 0 = not shown.",
            ["Plugins.ThemeKit.Deals.Deal.OriginalPrice"] = "Original price",
            ["Plugins.ThemeKit.Deals.Deal.OriginalPrice.Hint"] = "Original (list) price in USD, e.g. 49.99 — shown struck through next to the deal price, and the discount percent is calculated from both prices. 0 = not shown.",
            ["Plugins.ThemeKit.Deals.Deal.BuyButtonText"] = "Buy button text",
            ["Plugins.ThemeKit.Deals.Deal.Locales"] = "Translations",
            ["Plugins.ThemeKit.Deals.Deal.FetchFromLink"] = "Fetch product info from link",
            ["Plugins.ThemeKit.Deals.Import.Title"] = "Import deals from another site",
            ["Plugins.ThemeKit.Deals.Import.Intro"] = "Pull the deal list of another store running this plugin and import selected deals — no need to create them twice. On the source site: enable the deals API (Settings → Submission API) and copy its token.",
            ["Plugins.ThemeKit.Deals.Import.SourceUrl"] = "Source site URL",
            ["Plugins.ThemeKit.Deals.Import.Token"] = "Source site API token",
            ["Plugins.ThemeKit.Deals.Import.Publish"] = "Publish imported deals immediately",
            ["Plugins.ThemeKit.Deals.Import.UpdateExisting"] = "Update deals that were imported before",
            ["Plugins.ThemeKit.Deals.Deal.FetchFromLink.Hint"] = "Paste a product or affiliate link (Walmart, Target, Amazon shop pages, ...) and the plugin tries to fill in the product name, description and image automatically. Links behind strong bot protection (Mavely, Amazon) may not work — fill in manually then.",
            ["Plugins.ThemeKit.Deals.Deal.Locales.Hint"] = "Optional per-language content. When a value is empty the storefront shows the base value above for that language.",
            ["Plugins.ThemeKit.Deals.Deal.BuyButtonText.Hint"] = "Custom label of the outbound button on this deal page, e.g. 'Go to Woot!'. Leave empty to use the store default ('Get This Deal').",
            ["Plugins.ThemeKit.Deals.GeoRestrictionEnabled"] = "Country restriction",
            ["Plugins.ThemeKit.Deals.GeoRestrictionEnabled.Hint"] = "When enabled, the home page deals widget and the public deal pages are only shown to visitors from the allowed countries below.",
            ["Plugins.ThemeKit.Deals.GeoAllowedCountries"] = "Allowed countries",
            ["Plugins.ThemeKit.Deals.GeoAllowedCountries.Hint"] = "Comma separated ISO country codes, e.g. US,CA. Leave empty to show the deals worldwide (future global mode).",
            ["Plugins.ThemeKit.Deals.GeoCountryHeader"] = "Country header",
            ["Plugins.ThemeKit.Deals.GeoCountryHeader.Hint"] = "Request header carrying the visitor country. Cloudflare sets CF-IPCountry on every proxied request — keep the default when the site runs behind Cloudflare.",
            ["Plugins.ThemeKit.Deals.GeoAllowUnknown"] = "Allow unknown countries",
            ["Plugins.ThemeKit.Deals.ShowAffiliateDisclaimer"] = "Amazon Associates disclosure",
            ["Plugins.ThemeKit.Deals.HeadingLocales"] = "Heading translations",
            ["Plugins.ThemeKit.Deals.HeadingLocales.Hint"] = "Heading and subtitle of the widget and the /deals page per language. The store shows the value matching the visitor's language; the fields above are the fallback when a language has no value.",
            ["Plugins.ThemeKit.Deals.ShowAffiliateDisclaimer.Hint"] = "Show the Amazon Associates disclosure on the deal pages and the home page widget. Required by the Amazon Associates Operating Agreement on pages with affiliate links.",
            ["Plugins.ThemeKit.Deals.AffiliateDisclaimerText"] = "Disclosure text",
            ["Plugins.ThemeKit.Deals.AffiliateDisclaimerText.Hint"] = "Custom disclosure wording. Leave empty to use the localized default: As an Amazon Associate, we earn from qualifying purchases. This site is a participant in the Amazon Services LLC Associates Program...",
            ["Plugins.ThemeKit.Deals.GeoAllowUnknown.Hint"] = "Show the deals when the visitor country cannot be determined (no header). Off = unknown visitors do not see the deals.",
            ["Plugins.ThemeKit.Deals.Deal.Category.Hint"] = "Store category used to group the deal on the listing page.",
            ["Plugins.ThemeKit.Deals.Deal.AffiliateUrl"] = "Product / purchase link",
            ["Plugins.ThemeKit.Deals.Deal.AffiliateUrl.Hint"] = "Where the buy button goes — an affiliate or product URL to Amazon, Woot or any other store, e.g. https://home.woot.com/offers/... or https://www.amazon.com/dp/B01N5G5RNX. Use 'Fetch product info from link' below to fill in the product data automatically.",
            ["Plugins.ThemeKit.Deals.Deal.AffiliateUrl"] = "Affiliate URL",
            ["Plugins.ThemeKit.Deals.Deal.AffiliateUrl.Hint"] = "Affiliate / tracking URL used for the purchase button. Falls back to the Amazon URL when empty.",
            ["Plugins.ThemeKit.Deals.Deal.DiscountType"] = "Discount type",
            ["Plugins.ThemeKit.Deals.Deal.DiscountType.Hint"] = "How the price is reduced: percent off, reduced price, coupon code, buy one get one or free shipping.",
            ["Plugins.ThemeKit.Deals.Deal.DiscountPercent"] = "Discount (%)",
            ["Plugins.ThemeKit.Deals.Deal.DiscountPercent.Hint"] = "Discount in percent (0-100) for \"percent off\" deals.",
            ["Plugins.ThemeKit.Deals.Deal.CouponCode"] = "Coupon code",
            ["Plugins.ThemeKit.Deals.Deal.CouponCode.Hint"] = "Coupon code the shopper has to enter at checkout (required for coupon deals).",
            ["Plugins.ThemeKit.Deals.Deal.Source"] = "Source",
            ["Plugins.ThemeKit.Deals.Deal.Source.Hint"] = "Where the deal came from: \"manual\", an authorized data source or a supplier name.",
            ["Plugins.ThemeKit.Deals.Deal.Status"] = "Status",
            ["Plugins.ThemeKit.Deals.Deal.Status.Hint"] = "Lifecycle: pending (waiting for validation), active (published), rejected, expired or disabled.",
            ["Plugins.ThemeKit.Deals.Deal.StartDate"] = "Start date",
            ["Plugins.ThemeKit.Deals.Deal.StartDate.Hint"] = "The deal is publicly visible from this date on (UTC).",
            ["Plugins.ThemeKit.Deals.Deal.ExpireDate"] = "Expire date",
            ["Plugins.ThemeKit.Deals.Deal.ExpireDate.Hint"] = "The deal expires at this date (UTC) and is moved to the expired status automatically."
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    [NonAction]
    protected virtual async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);

    #endregion
}
