using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Plugin.ThemeKit.LlmsTxt.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.LlmsTxt;

/// <summary>
/// Generates /llms.txt and /llms-full.txt from the store content so AI agents can
/// easily read the site, and adds matching links to the storefront footer.
/// Existing content is included automatically; new or edited content is picked up
/// automatically (event-driven cache invalidation + on-demand rebuild).
/// </summary>
public class LlmsTxtPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;
    private readonly ILlmsTxtService _llmsTxtService;

    public LlmsTxtPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings,
        ILlmsTxtService llmsTxtService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
        _llmsTxtService = llmsTxtService;
    }

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.Footer,      // storefront: links to llms.txt / llms-full.txt in the footer
        PublicWidgetZones.HeadHtmlTag  // storefront: <link rel="alternate"> discovery tags in <head>
    });

    public Type GetWidgetViewComponent(string widgetZone) => widgetZone == PublicWidgetZones.HeadHtmlTag
        ? typeof(Components.LlmsHeadViewComponent)
        : typeof(Components.LlmsFooterViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/LlmsTxtConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new LlmsTxtSettings());

        await Controllers.LlmsTxtConfigController.EnsureHintResourcesAsync(_localizationService);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(LlmsTxtDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(LlmsTxtDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _llmsTxtService.ClearCacheAsync();

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<LlmsTxtSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.LlmsTxt");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(LlmsTxtDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(LlmsTxtDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await _llmsTxtService.ClearCacheAsync();

        await base.UninstallAsync();
    }
}
