using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ThemeKit.Deals.Controllers;

/// <summary>
/// Public controllers serving the auto-generated English deal pages:
/// /deals (listing + categories), /deal/{id} (detail) and /deal/{id}/buy (tracked purchase link).
/// </summary>
public class DealsController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly IDealService _dealService;
    protected readonly IDealPublisherService _publisherService;
    protected readonly IDealAnalyticsService _analyticsService;
    protected readonly IDealGeoService _geoService;

    public DealsController(ISettingService settingService,
        IDealService dealService,
        IDealPublisherService publisherService,
        IDealAnalyticsService analyticsService,
        IDealGeoService geoService)
    {
        _settingService = settingService;
        _dealService = dealService;
        _publisherService = publisherService;
        _analyticsService = analyticsService;
        _geoService = geoService;
    }

    /// <summary>Master switch + visitor-country gate for every public deal page.</summary>
    protected virtual async Task<bool> IsPublicAsync()
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.Enabled)
            return false;

        return await _geoService.IsVisitorAllowedAsync(HttpContext);
    }

    /// <summary>Deal listing page (/deals and /deals/category/{categoryId}).</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int categoryId = 0, string? category = null, int pageIndex = 0)
    {
        if (!await IsPublicAsync())
            return NotFound();

        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        var model = await _publisherService.BuildDealsPageModelAsync(categoryId, null,
            pageIndex, settings.ListPageSize, category);

        return View("~/Plugins/ThemeKit.Deals/Views/DealsPage.cshtml", model);
    }

    /// <summary>
    /// Legacy deal detail URL (/deal/{id}) — permanently redirected (301) to the SEO URL
    /// (/deal/{yyyy-MM-dd}-{platform}-{product-name}) so indexed links keep their ranking.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        if (!await IsPublicAsync())
            return NotFound();

        var model = await _publisherService.BuildDealDetailsModelAsync(id);
        if (model == null)
            return NotFound();

        return RedirectPermanent(model.CanonicalUrl);
    }

    /// <summary>SEO deal detail page (/deal/{seName}) — records one page view.</summary>
    [HttpGet]
    public async Task<IActionResult> DetailsBySlug(string seName)
    {
        if (!await IsPublicAsync())
            return NotFound();

        var deal = await _dealService.GetDealBySeNameAsync(seName);
        if (deal == null)
            return NotFound();

        var model = await _publisherService.BuildDealDetailsModelAsync(deal.Id);
        if (model == null)
            return NotFound();

        //the slug in the URL must match the canonical one exactly (slugs are stored lower-case)
        if (!string.Equals(seName, deal.SeName, StringComparison.Ordinal))
            return RedirectPermanent(model.CanonicalUrl);

        await _analyticsService.RecordPageViewAsync(deal.Id, GetReferrer());

        return View("~/Plugins/ThemeKit.Deals/Views/DealDetailsPage.cshtml", model);
    }

    /// <summary>
    /// Tracked purchase link (/deal/{id}/buy) — records the purchase link click
    /// and redirects to the affiliate / Amazon URL.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Buy(int id, string? campaign = null)
    {
        if (!await IsPublicAsync())
            return NotFound();

        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal == null || deal.Status == (int)DealStatus.Rejected)
            return NotFound();

        var target = (deal.AffiliateUrl ?? string.Empty).Trim();
        if (!DealFormatter.IsValidUrl(target))
            target = (deal.AmazonUrl ?? string.Empty).Trim();

        if (!DealFormatter.IsValidUrl(target))
        {
            var model = await _publisherService.BuildDealDetailsModelAsync(id);
            return model == null ? NotFound() : RedirectPermanent(model.CanonicalUrl);
        }

        await _analyticsService.RecordPurchaseClickAsync(id, GetReferrer(), campaign);

        //the target is validated as an absolute http(s) URL — never redirect anywhere else
        return Redirect(target);
    }

    protected virtual string GetReferrer() => Request.Headers["Referer"].ToString();
}
