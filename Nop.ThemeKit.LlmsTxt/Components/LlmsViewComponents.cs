using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.LlmsTxt.Models;
using Nop.Services.Configuration;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Components;

/// <summary>
/// Storefront footer: links to /llms.txt and /llms-full.txt so AI agents
/// (and curious humans) can discover the machine-readable site info.
/// </summary>
public class LlmsFooterViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;

    public LlmsFooterViewComponent(ISettingService settingService)
    {
        _settingService = settingService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();
        if (!settings.Enabled || !settings.ShowFooterLinks)
            return Content("");

        var model = new FooterLinksModel
        {
            Label = string.IsNullOrWhiteSpace(settings.FooterLinkText) ? "AI-readable site info" : settings.FooterLinkText,
            LlmsUrl = $"/{LlmsTxtDefaults.LlmsFileName}",
            LlmsFullUrl = $"/{LlmsTxtDefaults.LlmsFullFileName}"
        };

        return View("~/Plugins/ThemeKit.LlmsTxt/Views/PublicFooterLinks.cshtml", model);
    }
}

/// <summary>
/// Storefront head: &lt;link rel="alternate" type="text/plain"&gt; discovery tags.
/// </summary>
public class LlmsHeadViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;

    public LlmsHeadViewComponent(ISettingService settingService)
    {
        _settingService = settingService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();
        if (!settings.Enabled || !settings.ShowHeadLinks)
            return Content("");

        var model = new FooterLinksModel
        {
            LlmsUrl = $"/{LlmsTxtDefaults.LlmsFileName}",
            LlmsFullUrl = $"/{LlmsTxtDefaults.LlmsFullFileName}"
        };

        return View("~/Plugins/ThemeKit.LlmsTxt/Views/PublicHeadLinks.cshtml", model);
    }
}
