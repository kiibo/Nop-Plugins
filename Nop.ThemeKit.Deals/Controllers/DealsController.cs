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

    public DealsController(ISettingService settingService,
        IDealService dealService,
        IDealPublisherService publisherService,
        IDealAnalyticsService analyticsService)
    {
        _settingService = settingService;
        _dealService = dealService;
        _publisherService = publisherService;
        _analyticsService = analyticsService;
    }

    /// <summary>Deal listing page (/deals and /deals/category/{categoryId}).</summary>
    [HttpGet]
    public async Task<IActionResult> Index(int categoryId = 0, string? search = null, int pageIndex = 0)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.Enabled)
            return NotFound();

        var model = await _publisherService.BuildDealsPageModelAsync(categoryId, search,
            pageIndex, settings.ListPageSize);

        return View("~/Plugins/ThemeKit.Deals/Views/DealsPage.cshtml", model);
    }

    /// <summary>Deal detail page (/deal/{id}) — records one page view.</summary>
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.Enabled)
            return NotFound();

        var model = await _publisherService.BuildDealDetailsModelAsync(id);
        if (model == null)
            return NotFound();

        await _analyticsService.RecordPageViewAsync(id, GetReferrer());

        return View("~/Plugins/ThemeKit.Deals/Views/DealDetailsPage.cshtml", model);
    }

    /// <summary>
    /// Tracked purchase link (/deal/{id}/buy) — records the purchase link click
    /// and redirects to the affiliate / Amazon URL.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Buy(int id, string? campaign = null)
    {
        var deal = await _dealService.GetDealByIdAsync(id);
        if (deal == null || deal.Status == (int)DealStatus.Rejected)
            return NotFound();

        var target = (deal.AffiliateUrl ?? string.Empty).Trim();
        if (!DealFormatter.IsValidUrl(target))
            target = (deal.AmazonUrl ?? string.Empty).Trim();

        if (!DealFormatter.IsValidUrl(target))
            return RedirectToAction(nameof(Details), new { id });

        await _analyticsService.RecordPurchaseClickAsync(id, GetReferrer(), campaign);

        //the target is validated as an absolute http(s) URL — never redirect anywhere else
        return Redirect(target);
    }

    protected virtual string GetReferrer() => Request.Headers["Referer"].ToString();
}
