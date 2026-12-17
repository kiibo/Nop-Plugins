using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichComment.Models;
using Nop.Plugin.ThemeKit.RichComment.Services;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Media;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichComment.Components;

/// <summary>
/// Renders the picture grid inside a product review or blog comment.
/// </summary>
public class RichCommentPicturesViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IRichCommentService _richCommentService;
    private readonly IPictureService _pictureService;

    public RichCommentPicturesViewComponent(ISettingService settingService,
        IRichCommentService richCommentService,
        IPictureService pictureService)
    {
        _settingService = settingService;
        _richCommentService = richCommentService;
        _pictureService = pictureService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        if (!settings.Enabled || !IsSurfaceEnabled(settings, widgetZone))
            return Content("");

        var commentTypeId = widgetZone == PublicWidgetZones.BlogPostPageInsideComment
            ? (int)RichCommentCommentType.BlogComment
            : (int)RichCommentCommentType.ProductReview;

        var commentId = ResolveId(additionalData);
        if (commentId <= 0)
            return Content("");

        var rows = await _richCommentService.GetCommentPicturesAsync(commentTypeId, commentId, approvedOnly: true);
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

        return View("~/Plugins/ThemeKit.RichComment/Views/PublicPictures.cshtml", model);
    }

    protected static bool IsSurfaceEnabled(RichCommentSettings settings, string widgetZone) =>
        widgetZone == PublicWidgetZones.BlogPostPageInsideComment
            ? settings.EnableBlogCommentImages
            : settings.EnableProductReviewImages;

    /// <summary>Extracts the comment id from the widget payload (review/comment model).</summary>
    protected virtual int ResolveId(object? additionalData)
    {
        if (additionalData == null)
            return 0;

        foreach (var name in new[] { "Id", "ProductReviewId", "BlogCommentId" })
        {
            var prop = additionalData.GetType().GetProperty(name);
            if (prop?.GetValue(additionalData) is int id && id > 0)
                return id;
        }

        return 0;
    }
}

/// <summary>
/// Injects the image uploader (file picker + live preview) into the review/comment form.
/// </summary>
public class RichCommentUploadViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;

    public RichCommentUploadViewComponent(ISettingService settingService, IWebHelper webHelper)
    {
        _settingService = settingService;
        _webHelper = webHelper;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        if (!settings.Enabled)
            return Content("");

        var isBlog = widgetZone == PublicWidgetZones.BlogPostPageBeforeComments;
        if (isBlog ? !settings.EnableBlogCommentImages : !settings.EnableProductReviewImages)
            return Content("");

        var storeLocation = _webHelper.GetStoreLocation();
        var model = new UploadModel
        {
            CommentType = isBlog ? (int)RichCommentCommentType.BlogComment : (int)RichCommentCommentType.ProductReview,
            UploadUrl = storeLocation + RichCommentDefaults.UploadPath,
            RemoveUrl = storeLocation + RichCommentDefaults.RemovePath,
            MaxImages = Math.Max(1, settings.MaxImagesPerComment),
            MaxFileSizeBytes = Math.Max(1, settings.MaxFileSizeKb) * 1024L,
            AllowedExtensions = settings.AllowedExtensions ?? string.Empty,
            Label = isBlog ? "Add pictures to your comment" : "Add pictures to your review"
        };

        return View("~/Plugins/ThemeKit.RichComment/Views/PublicUpload.cshtml", model);
    }
}
