using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.Deals.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.ThemeKit.Deals.Components;

/// <summary>
/// Storefront: renders the "Discover Better Deals" widget on the home page
/// (placement follows the configured display position).
/// </summary>
public class DealsWidgetViewComponent : NopViewComponent
{
    protected readonly ISettingService _settingService;
    protected readonly IDealPublisherService _publisherService;
    protected readonly IDealGeoService _geoService;

    public DealsWidgetViewComponent(ISettingService settingService,
        IDealPublisherService publisherService,
        IDealGeoService geoService)
    {
        _settingService = settingService;
        _publisherService = publisherService;
        _geoService = geoService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.Enabled || !settings.ShowOnHomePage)
            return Content("");

        //visitor-country gate (Cloudflare CF-IPCountry) — outside the allowed countries
        //the widget renders nothing at all
        if (!_geoService.IsVisitorAllowedAsync(HttpContext).GetAwaiter().GetResult())
            return Content("");

        var model = await _publisherService.BuildWidgetModelAsync(
            settings.WidgetTitle,
            settings.WidgetSubtitle,
            settings.NumberOfDeals);

        if (model.Deals.Count == 0)
            return Content("");

        return View("~/Plugins/ThemeKit.Deals/Views/DealsWidget.cshtml", model);
    }
}
