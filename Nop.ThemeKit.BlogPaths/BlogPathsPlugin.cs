using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;

namespace Nop.Plugin.ThemeKit.BlogPaths;

/// <summary>
/// SEO-friendly blog URLs: blog posts live under /blog/{slug} instead of the flat
/// /{slug} path. All generated links, canonical URLs and sitemap entries use the new
/// location and old flat URLs are permanently redirected (301).
/// </summary>
public class BlogPathsPlugin : BasePlugin
{
    protected readonly ISettingService _settingService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IWebHelper _webHelper;

    public BlogPathsPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
    }

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/BlogPathsConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new BlogPathsSettings());

        await Controllers.BlogPathsConfigController.EnsureHintResourcesAsync(_localizationService);

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<BlogPathsSettings>();
        await _localizationService.DeleteLocaleResourcesAsync(BlogPathsDefaults.ResourcesPrefix);

        await base.UninstallAsync();
    }
}
