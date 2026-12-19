using Nop.Core;
using Nop.Core.Domain.Cms;
using Nop.Services.Cms;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichBlogComments;

/// <summary>
/// Rich blog comments with pictures: adds image upload (live preview) to the blog
/// comment form, shows the pictures inside each blog comment, and adds an "images"
/// column to the admin Blog comments list for comment+picture moderation — while the
/// native comment submission flow stays completely untouched.
/// </summary>
public class RichBlogCommentPlugin : BasePlugin, IWidgetPlugin
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;
    private readonly WidgetSettings _widgetSettings;
    private readonly IRichBlogCommentService _richBlogCommentService;

    public RichBlogCommentPlugin(ISettingService settingService,
        ILocalizationService localizationService,
        IWebHelper webHelper,
        WidgetSettings widgetSettings,
        IRichBlogCommentService richBlogCommentService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _webHelper = webHelper;
        _widgetSettings = widgetSettings;
        _richBlogCommentService = richBlogCommentService;
    }

    public Task<IList<string>> GetWidgetZonesAsync() => Task.FromResult<IList<string>>(new List<string>
    {
        PublicWidgetZones.BlogPostPageBeforeComments,  // storefront: uploader injected into the comment form
        PublicWidgetZones.BlogPostPageInsideComment,   // storefront: pictures inside each blog comment
        AdminWidgetZones.BlogCommentListButtons        // admin: "images" column in the Blog comments grid
    });

    public Type GetWidgetViewComponent(string widgetZone) =>
        widgetZone == PublicWidgetZones.BlogPostPageBeforeComments
            ? typeof(Components.RichBlogCommentUploadViewComponent)
            : widgetZone == PublicWidgetZones.BlogPostPageInsideComment
                ? typeof(Components.RichBlogCommentPicturesViewComponent)
                : typeof(Components.RichBlogCommentAdminColumnViewComponent);

    public bool HideInWidgetList => false;

    public override string GetConfigurationPageUrl() =>
        $"{_webHelper.GetStoreLocation()}Admin/RichBlogCommentConfig/Configure";

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new RichBlogCommentSettings());

        await Controllers.RichBlogCommentConfigController.EnsureHintResourcesAsync(_localizationService);

        if (!_widgetSettings.ActiveWidgetSystemNames.Contains(RichBlogCommentDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Add(RichBlogCommentDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<RichBlogCommentSettings>();
        await _localizationService.DeleteLocaleResourcesAsync("Plugins.ThemeKit.RichBlogComments");

        if (_widgetSettings.ActiveWidgetSystemNames.Contains(RichBlogCommentDefaults.SystemName))
        {
            _widgetSettings.ActiveWidgetSystemNames.Remove(RichBlogCommentDefaults.SystemName);
            await _settingService.SaveSettingAsync(_widgetSettings);
        }

        await base.UninstallAsync();
    }
}
