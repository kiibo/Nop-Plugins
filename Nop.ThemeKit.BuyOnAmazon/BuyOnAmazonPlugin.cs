using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon;

/// <summary>
/// "Buy on Amazon" button on the product details page (right after the PayPal button),
/// with a per-product redirect URL entered on the native product edit form.
/// </summary>
public class BuyOnAmazonPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;

    public BuyOnAmazonPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
    }

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.ProductDetailsAddInfo,   // storefront: inside the add-to-cart area
        AdminWidgetZones.ProductDetailsBlock      // admin: panel inside the native product form
    });

    public Type GetWidgetViewComponent(string widgetZone) => widgetZone == AdminWidgetZones.ProductDetailsBlock
        ? typeof(Components.ProductAmazonPanelViewComponent)
        : typeof(Components.AmazonButtonViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/BuyOnAmazonConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new BuyOnAmazonSettings());

        await Controllers.BuyOnAmazonConfigController.EnsureHintResourcesAsync(_localizationService);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(BuyOnAmazonDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(BuyOnAmazonDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<BuyOnAmazonSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.BuyOnAmazon");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(BuyOnAmazonDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(BuyOnAmazonDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.UninstallAsync();
    }
}
