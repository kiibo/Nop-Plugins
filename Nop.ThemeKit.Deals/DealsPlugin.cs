using Nop.Core.Domain.Cms;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.Deals;

/// <summary>
/// Discover Better Deals — deal collector (manual + authorized source / supplier submissions),
/// deal validator (product matching, ASIN checks, verification, validity), deal publisher
/// (auto-generated English deal pages, categories, SEO metadata) and deal analytics
/// (page views, purchase clicks, expired deal ratio).
/// </summary>
public class DealsPlugin : BasePlugin, IWidgetPlugin
{
    protected readonly ISettingService _settingService;
    protected readonly ILocalizationService _localizationService;
    protected readonly IWebHelper _webHelper;
    protected readonly WidgetSettings _widgetSettings;
    protected readonly IScheduleTaskService _scheduleTaskService;

    public DealsPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings,
        IScheduleTaskService scheduleTaskService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
        _scheduleTaskService = scheduleTaskService;
    }

    /// <summary>
    /// The widget zone follows the "home page display position" setting; when the home page
    /// switch is off (or the plugin is disabled) no zone is registered and nothing is rendered.
    /// </summary>
    public async Task<IList<string>> GetWidgetZonesAsync()
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        if (!settings.Enabled || !settings.ShowOnHomePage)
            return new List<string>();

        return new List<string> { GetHomePageWidgetZone(settings.HomePagePosition) };
    }

    public Type GetWidgetViewComponent(string widgetZone) => typeof(Components.DealsWidgetViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/DealsConfig/Configure";

    public override async Task InstallAsync()
    {
        var settings = new DealsSettings();
        await _settingService.SaveSettingAsync(settings);

        await Controllers.DealsConfigController.EnsureHintResourcesAsync(_localizationService);

        //storefront texts (English + Spanish defaults; merchants can customize them)
        var languageService = Nop.Core.Infrastructure.EngineContext.Current.Resolve<Nop.Services.Localization.ILanguageService>();
        await Services.DealPublicResources.InstallAsync(_localizationService, languageService,
            settings.WidgetTitle, settings.WidgetSubtitle);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(DealsDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(DealsDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        //validity management: scheduled expiry check
        if (await _scheduleTaskService.GetTaskByTypeAsync(DealsDefaults.ExpiryTaskType) == null)
        {
            await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
            {
                Name = DealsDefaults.ExpiryTaskName,
                Seconds = Math.Max(5, settings.ExpiryCheckIntervalMinutes) * 60,
                Type = DealsDefaults.ExpiryTaskType,
                Enabled = true,
                StopOnError = false
            });
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<DealsSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.Deals");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(DealsDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(DealsDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        var task = await _scheduleTaskService.GetTaskByTypeAsync(DealsDefaults.ExpiryTaskType);
        if (task != null)
            await _scheduleTaskService.DeleteTaskAsync(task);

        await base.UninstallAsync();
    }

    /// <summary>Maps the display position setting to the home page widget zone.</summary>
    public static string GetHomePageWidgetZone(int position) => (HomePagePosition)position switch
    {
        HomePagePosition.HomepageBeforeCategories => PublicWidgetZones.HomepageBeforeCategories,
        HomePagePosition.HomepageBeforeBestSellers => PublicWidgetZones.HomepageBeforeBestSellers,
        HomePagePosition.HomepageBeforeProducts => PublicWidgetZones.HomepageBeforeProducts,
        HomePagePosition.HomepageBottom => PublicWidgetZones.HomepageBottom,
        _ => PublicWidgetZones.HomepageTop
    };
}
