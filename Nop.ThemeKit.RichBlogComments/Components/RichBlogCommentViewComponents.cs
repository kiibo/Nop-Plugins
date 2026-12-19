using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.ThemeKit.RichBlogComments.Models;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Components;

/// <summary>
/// Renders the picture grid inside a blog comment.
/// </summary>
public class RichBlogCommentPicturesViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IRichBlogCommentService _richBlogCommentService;
    private readonly IPictureService _pictureService;

    public RichBlogCommentPicturesViewComponent(ISettingService settingService,
        IRichBlogCommentService richBlogCommentService,
        IPictureService pictureService)
    {
        _settingService = settingService;
        _richBlogCommentService = richBlogCommentService;
        _pictureService = pictureService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return Content("");

        var commentId = ResolveId(additionalData);
        if (commentId <= 0)
            return Content("");

        var rows = await _richBlogCommentService.GetCommentPicturesAsync(commentId, approvedOnly: true);
        if (rows.Count == 0)
            return Content("");

        var model = new PicturesModel();
        foreach (var row in rows)
        {
            model.Items.Add(new PictureItemModel
            {
                ThumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.ThumbSize)),
                FullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.FullSize))
            });
        }

        return View("~/Plugins/ThemeKit.RichBlogComments/Views/PublicPictures.cshtml", model);
    }

    /// <summary>Extracts the blog comment id from the widget payload (comment model).</summary>
    protected virtual int ResolveId(object? additionalData)
    {
        if (additionalData == null)
            return 0;

        foreach (var name in new[] { "Id", "BlogCommentId" })
        {
            var prop = additionalData.GetType().GetProperty(name);
            if (prop?.GetValue(additionalData) is int id && id > 0)
                return id;
        }

        return 0;
    }
}

/// <summary>
/// Injects the image uploader (file picker + live preview) into the blog comment form.
/// </summary>
public class RichBlogCommentUploadViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;

    public RichBlogCommentUploadViewComponent(ISettingService settingService, IWebHelper webHelper)
    {
        _settingService = settingService;
        _webHelper = webHelper;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return Content("");

        var storeLocation = _webHelper.GetStoreLocation();
        var model = new UploadModel
        {
            UploadUrl = storeLocation + RichBlogCommentDefaults.UploadPath,
            RemoveUrl = storeLocation + RichBlogCommentDefaults.RemovePath,
            MaxImages = Math.Max(1, settings.MaxImagesPerComment),
            MaxFileSizeBytes = Math.Max(1, settings.MaxFileSizeKb) * 1024L,
            AllowedExtensions = settings.AllowedExtensions ?? string.Empty,
            Label = "Add pictures to your comment"
        };

        return View("~/Plugins/ThemeKit.RichBlogComments/Views/PublicUpload.cshtml", model);
    }
}

/// <summary>
/// Adds the "images" column to the admin Blog comments grid (moderation of comment+picture).
/// Rendered through the native <c>admin_blog_comment_list_buttons</c> widget zone.
/// </summary>
public class RichBlogCommentAdminColumnViewComponent : NopViewComponent
{
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;

    public RichBlogCommentAdminColumnViewComponent(ILocalizationService localizationService,
        IWebHelper webHelper)
    {
        _localizationService = localizationService;
        _webHelper = webHelper;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        //the moderation column is always rendered — it is an admin-only aid,
        //independent from the storefront switch
        var model = new AdminImagesColumnModel
        {
            PicturesUrl = _webHelper.GetStoreLocation() + RichBlogCommentDefaults.AdminPicturesPath,
            ImagesTitle = await GetResourceOrDefaultAsync("Plugins.ThemeKit.RichBlogComments.AdminImagesColumnTitle", "Images"),
            ThumbSize = 48,
            PendingTitle = await GetResourceOrDefaultAsync("Plugins.ThemeKit.RichBlogComments.AdminPendingTitle", "Not approved yet")
        };

        return View("~/Plugins/ThemeKit.RichBlogComments/Views/AdminImagesColumn.cshtml", model);
    }

    /// <summary>Gets a locale resource, falling back to the given text when it is missing.</summary>
    protected virtual async Task<string> GetResourceOrDefaultAsync(string key, string defaultValue)
    {
        var value = await _localizationService.GetResourceAsync(key);
        return string.IsNullOrWhiteSpace(value) || value == key ? defaultValue : value;
    }
}
