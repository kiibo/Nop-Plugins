using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.LlmsTxt.Models;
using Nop.Plugin.ThemeKit.LlmsTxt.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class LlmsTxtConfigController : BasePluginController
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly ILlmsTxtService _llmsTxtService;

    public LlmsTxtConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        ILlmsTxtService llmsTxtService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _llmsTxtService = llmsTxtService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.LlmsTxt/Views/Configure.cshtml", await PrepareModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();
        settings.Enabled = model.Enabled;
        settings.ShowFooterLinks = model.ShowFooterLinks;
        settings.FooterLinkText = string.IsNullOrWhiteSpace(model.FooterLinkText) ? "AI 可读站点信息" : model.FooterLinkText.Trim();
        settings.ShowHeadLinks = model.ShowHeadLinks;
        settings.IncludePages = model.IncludePages;
        settings.IncludeCategories = model.IncludeCategories;
        settings.IncludeBrands = model.IncludeBrands;
        settings.IncludeProducts = model.IncludeProducts;
        settings.IncludeBlogPosts = model.IncludeBlogPosts;
        settings.MaxItemsPerSection = Math.Max(0, model.MaxItemsPerSection);
        settings.SummaryLength = Math.Max(50, Math.Min(2000, model.SummaryLength));
        settings.CacheMinutes = Math.Max(1, Math.Min(1440, model.CacheMinutes));
        settings.SiteSummary = (model.SiteSummary ?? string.Empty).Trim();

        await _settingService.SaveSettingAsync(settings);
        await _llmsTxtService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction("Configure");
    }

    /// <summary>Force an immediate rebuild of both files.</summary>
    [HttpPost]
    public async Task<IActionResult> Regenerate()
    {
        await _llmsTxtService.ClearCacheAsync();
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Plugins.ThemeKit.LlmsTxt.Regenerated"));
        return RedirectToAction("Configure");
    }

    [NonAction]
    private async Task<ConfigurationModel> PrepareModelAsync()
    {
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            ShowFooterLinks = settings.ShowFooterLinks,
            FooterLinkText = settings.FooterLinkText,
            ShowHeadLinks = settings.ShowHeadLinks,
            IncludePages = settings.IncludePages,
            IncludeCategories = settings.IncludeCategories,
            IncludeBrands = settings.IncludeBrands,
            IncludeProducts = settings.IncludeProducts,
            IncludeBlogPosts = settings.IncludeBlogPosts,
            MaxItemsPerSection = settings.MaxItemsPerSection,
            SummaryLength = settings.SummaryLength,
            CacheMinutes = settings.CacheMinutes,
            SiteSummary = settings.SiteSummary
        };

        if (settings.Enabled)
        {
            model.LlmsPreview = TruncatePreview(await _llmsTxtService.GetLlmsTxtAsync());
            model.LlmsFullPreview = TruncatePreview(await _llmsTxtService.GetLlmsFullTxtAsync());
        }

        return model;
    }

    private static string TruncatePreview(string content) =>
        content.Length <= 20000 ? content : content[..20000] + Environment.NewLine + "...";

    /// <summary>
    /// nop-native label + hint resources (the ? tooltip on admin labels).
    /// Idempotent — also covers upgrades where InstallAsync did not run again.
    /// </summary>
    [NonAction]
    public static async Task EnsureHintResourcesAsync(ILocalizationService localizationService)
    {
        var resources = new Dictionary<string, string>
        {
            ["Plugins.ThemeKit.LlmsTxt.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.LlmsTxt.Enabled.Hint"] = "Master switch. When disabled, /llms.txt and /llms-full.txt return 404 and no links are shown.",
            ["Plugins.ThemeKit.LlmsTxt.ShowFooterLinks"] = "Show footer links",
            ["Plugins.ThemeKit.LlmsTxt.ShowFooterLinks.Hint"] = "Add links to llms.txt and llms-full.txt in the storefront footer so visitors and AI agents can discover them.",
            ["Plugins.ThemeKit.LlmsTxt.FooterLinkText"] = "Footer link label",
            ["Plugins.ThemeKit.LlmsTxt.FooterLinkText.Hint"] = "Text shown in front of the footer links, e.g. \"AI 可读站点信息\" or \"AI-readable site info\".",
            ["Plugins.ThemeKit.LlmsTxt.ShowHeadLinks"] = "Add head discovery tags",
            ["Plugins.ThemeKit.LlmsTxt.ShowHeadLinks.Hint"] = "Add <link rel=\"alternate\" type=\"text/plain\"> tags to the page head for AI crawler discovery.",
            ["Plugins.ThemeKit.LlmsTxt.IncludePages"] = "Include content pages",
            ["Plugins.ThemeKit.LlmsTxt.IncludePages.Hint"] = "Include topics (About us, Privacy policy, shipping info, ...) in the generated files.",
            ["Plugins.ThemeKit.LlmsTxt.IncludeCategories"] = "Include categories",
            ["Plugins.ThemeKit.LlmsTxt.IncludeCategories.Hint"] = "Include all published categories in the generated files.",
            ["Plugins.ThemeKit.LlmsTxt.IncludeBrands"] = "Include brands",
            ["Plugins.ThemeKit.LlmsTxt.IncludeBrands.Hint"] = "Include all published brands (manufacturers) in the generated files.",
            ["Plugins.ThemeKit.LlmsTxt.IncludeProducts"] = "Include products",
            ["Plugins.ThemeKit.LlmsTxt.IncludeProducts.Hint"] = "Include published products (with their descriptions) in the generated files.",
            ["Plugins.ThemeKit.LlmsTxt.IncludeBlogPosts"] = "Include blog posts",
            ["Plugins.ThemeKit.LlmsTxt.IncludeBlogPosts.Hint"] = "Include published blog posts in the generated files.",
            ["Plugins.ThemeKit.LlmsTxt.MaxItemsPerSection"] = "Max items per section",
            ["Plugins.ThemeKit.LlmsTxt.MaxItemsPerSection.Hint"] = "Maximum number of entries listed per section in both files. 0 = no limit.",
            ["Plugins.ThemeKit.LlmsTxt.SummaryLength"] = "Summary length (llms.txt)",
            ["Plugins.ThemeKit.LlmsTxt.SummaryLength.Hint"] = "Maximum characters of each item description in llms.txt (llms-full.txt always contains the full text).",
            ["Plugins.ThemeKit.LlmsTxt.CacheMinutes"] = "Cache lifetime (minutes)",
            ["Plugins.ThemeKit.LlmsTxt.CacheMinutes.Hint"] = "How long the generated files are cached before they are rebuilt automatically. Content changes (products, categories, pages, blog) also trigger an immediate rebuild.",
            ["Plugins.ThemeKit.LlmsTxt.SiteSummary"] = "Site summary",
            ["Plugins.ThemeKit.LlmsTxt.SiteSummary.Hint"] = "Summary used in the header of both files (blockquote). Leave empty to generate it from the store name automatically.",
            ["Plugins.ThemeKit.LlmsTxt.Regenerated"] = "llms.txt and llms-full.txt will be rebuilt from the current content on the next request."
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    private async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}
