using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichProductReview;

/// <summary>
/// Rich product reviews with pictures: adds image upload (live preview) to the product
/// review form, shows the pictures inside each product review, and adds an "images"
/// column to the admin Product reviews list for review+picture moderation — while the
/// native comment submission flow stays completely untouched.
/// </summary>
public class RichProductReviewPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;
    private readonly IRichProductReviewService _richProductReviewService;

    public RichProductReviewPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings,
        IRichProductReviewService richProductReviewService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
        _richProductReviewService = richProductReviewService;
    }

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.ProductReviewsPageTop,  // storefront: uploader injected into the comment form
        PublicWidgetZones.ProductReviewsPageInsideReview,   // storefront: pictures inside each product review
        AdminWidgetZones.ProductReviewListButtons        // admin: "images" column in the Product reviews grid
    });

    public Type GetWidgetViewComponent(string widgetZone) =>
        widgetZone == PublicWidgetZones.ProductReviewsPageTop
            ? typeof(Components.RichProductReviewUploadViewComponent)
            : widgetZone == PublicWidgetZones.ProductReviewsPageInsideReview
                ? typeof(Components.RichProductReviewPicturesViewComponent)
                : typeof(Components.RichProductReviewAdminColumnViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/RichProductReviewConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new RichProductReviewSettings());

        await Controllers.RichProductReviewConfigController.EnsureHintResourcesAsync(_localizationService);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(RichProductReviewDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(RichProductReviewDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<RichProductReviewSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.RichProductReview");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(RichProductReviewDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(RichProductReviewDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.UninstallAsync();
    }
}
