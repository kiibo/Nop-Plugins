using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.BlogPaths.Models;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.BlogPaths.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class BlogPathsConfigController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly ILocalizationService _localizationService;
    protected readonly INotificationService _notificationService;

    public BlogPathsConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();

        var settings = await _settingService.LoadSettingAsync<BlogPathsSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            BlogPrefix = settings.BlogPrefix,
            RedirectOldUrls = settings.RedirectOldUrls,
            ExampleUrl = $"{GetPrefix(settings)}/your-blog-post"
        };

        return View("~/Plugins/ThemeKit.BlogPaths/Views/Configure.cshtml", model);
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<BlogPathsSettings>();

        settings.Enabled = model.Enabled;
        settings.RedirectOldUrls = model.RedirectOldUrls;

        var prefix = (model.BlogPrefix ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
        if (prefix.Length == 0 || !Regex.IsMatch(prefix, BlogPathsDefaults.PrefixPattern))
        {
            _notificationService.ErrorNotification(
                "The path segment must be 2-20 lower-case letters, digits or dashes (e.g. \"blog\").");
            return RedirectToAction(nameof(Configure));
        }

        var prefixChanged = !prefix.Equals(settings.BlogPrefix, StringComparison.OrdinalIgnoreCase);
        settings.BlogPrefix = prefix;

        await _settingService.SaveSettingAsync(settings);
        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        if (prefixChanged)
        {
            _notificationService.WarningNotification(
                "The path segment changed — restart the application so the new route takes effect.");
        }

        return RedirectToAction(nameof(Configure));
    }

    protected static string GetPrefix(BlogPathsSettings settings)
    {
        var prefix = (settings.BlogPrefix ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
        return prefix.Length == 0 ? BlogPathsDefaults.DefaultPrefix : prefix;
    }

    /// <summary>
    /// nop-native label + hint resources (the ? tooltip on admin labels).
    /// Idempotent — also covers upgrades where InstallAsync did not run again.
    /// </summary>
    [NonAction]
    public static async Task EnsureHintResourcesAsync(ILocalizationService localizationService)
    {
        var resources = new Dictionary<string, string>
        {
            ["Plugins.ThemeKit.BlogPaths.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.BlogPaths.Enabled.Hint"] = "Master switch. When disabled, blog posts keep the default flat URLs (/{slug}).",
            ["Plugins.ThemeKit.BlogPaths.BlogPrefix"] = "URL path segment",
            ["Plugins.ThemeKit.BlogPaths.BlogPrefix.Hint"] = "The segment in front of the blog post slug, e.g. \"blog\" → /blog/my-post. 2-20 lower-case letters, digits or dashes. Changing it requires an application restart.",
            ["Plugins.ThemeKit.BlogPaths.RedirectOldUrls"] = "Redirect old flat URLs",
            ["Plugins.ThemeKit.BlogPaths.RedirectOldUrls.Hint"] = "Permanently redirect (301) the old flat URLs (/{slug}) to /{segment}/{slug}, so search engines transfer the existing rankings to the new URLs. Keep this on after going live."
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    [NonAction]
    protected virtual async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}
