using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Plugin.ThemeKit.RichComment.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichComment;

/// <summary>
/// Rich comments with pictures: adds image upload (live preview) to product reviews
/// and blog comments, and shows the pictures inside the comment itself — while the
/// native comment submission flow stays completely untouched.
/// </summary>
public class RichCommentPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;
    private readonly IRichCommentService _richCommentService;

    public RichCommentPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings,
        IRichCommentService richCommentService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
        _richCommentService = richCommentService;
    }

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.ProductReviewsPageTop,         // storefront: uploader injected into the review form
        PublicWidgetZones.ProductReviewsPageInsideReview, // storefront: pictures inside each product review
        PublicWidgetZones.BlogPostPageBeforeComments,     // storefront: uploader injected into the comment form
        PublicWidgetZones.BlogPostPageInsideComment       // storefront: pictures inside each blog comment
    });

    public Type GetWidgetViewComponent(string widgetZone) =>
        widgetZone == PublicWidgetZones.ProductReviewsPageTop || widgetZone == PublicWidgetZones.BlogPostPageBeforeComments
            ? typeof(Components.RichCommentUploadViewComponent)
            : typeof(Components.RichCommentPicturesViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/RichCommentConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new RichCommentSettings());

        await Controllers.RichCommentConfigController.EnsureHintResourcesAsync(_localizationService);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(RichCommentDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(RichCommentDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<RichCommentSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.RichComment");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(RichCommentDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(RichCommentDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.UninstallAsync();
    }
}
