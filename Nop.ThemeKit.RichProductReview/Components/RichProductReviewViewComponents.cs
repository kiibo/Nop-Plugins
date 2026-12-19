using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.ThemeKit.RichProductReview.Models;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.ThemeKit.RichProductReview.Components;

/// <summary>
/// Renders the picture grid inside a product review.
/// </summary>
public class RichProductReviewPicturesViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IRichProductReviewService _richProductReviewService;
    private readonly IPictureService _pictureService;

    public RichProductReviewPicturesViewComponent(ISettingService settingService,
        IRichProductReviewService richProductReviewService,
        IPictureService pictureService)
    {
        _settingService = settingService;
        _richProductReviewService = richProductReviewService;
        _pictureService = pictureService;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        if (!settings.Enabled)
            return Content("");

        var commentId = ResolveId(additionalData);
        if (commentId <= 0)
            return Content("");

        var rows = await _richProductReviewService.GetReviewPicturesAsync(commentId, approvedOnly: true);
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

        return View("~/Plugins/ThemeKit.RichProductReview/Views/PublicPictures.cshtml", model);
    }

    /// <summary>Extracts the product review id from the widget payload (comment model).</summary>
    protected virtual int ResolveId(object? additionalData)
    {
        if (additionalData == null)
            return 0;

        foreach (var name in new[] { "Id", "ProductReviewId" })
        {
            var prop = additionalData.GetType().GetProperty(name);
            if (prop?.GetValue(additionalData) is int id && id > 0)
                return id;
        }

        return 0;
    }
}

/// <summary>
/// Injects the image uploader (file picker + live preview) into the product review form.
/// </summary>
public class RichProductReviewUploadViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;

    public RichProductReviewUploadViewComponent(ISettingService settingService, IWebHelper webHelper)
    {
        _settingService = settingService;
        _webHelper = webHelper;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        if (!settings.Enabled)
            return Content("");

        var storeLocation = _webHelper.GetStoreLocation();
        var model = new UploadModel
        {
            UploadUrl = storeLocation + RichProductReviewDefaults.UploadPath,
            RemoveUrl = storeLocation + RichProductReviewDefaults.RemovePath,
            MaxImages = Math.Max(1, settings.MaxImagesPerReview),
            MaxFileSizeBytes = Math.Max(1, settings.MaxFileSizeKb) * 1024L,
            AllowedExtensions = settings.AllowedExtensions ?? string.Empty,
            Label = "Add pictures to your review"
        };

        return View("~/Plugins/ThemeKit.RichProductReview/Views/PublicUpload.cshtml", model);
    }
}

/// <summary>
/// Adds the "images" column to the admin Product reviews grid (moderation of review+picture).
/// Rendered through the native <c>admin_product_review_list_buttons</c> widget zone.
/// </summary>
public class RichProductReviewAdminColumnViewComponent : NopViewComponent
{
    private readonly ILocalizationService _localizationService;
    private readonly IWebHelper _webHelper;

    public RichProductReviewAdminColumnViewComponent(ILocalizationService localizationService,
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
            PicturesUrl = _webHelper.GetStoreLocation() + RichProductReviewDefaults.AdminPicturesPath,
            ImagesTitle = await GetResourceOrDefaultAsync("Plugins.ThemeKit.RichProductReview.AdminImagesColumnTitle", "Images"),
            AnchorTitle = await GetResourceOrDefaultAsync("Admin.Catalog.ProductReviews.Fields.ReviewText", "Review text"),
            ThumbSize = 48,
            PendingTitle = await GetResourceOrDefaultAsync("Plugins.ThemeKit.RichProductReview.AdminPendingTitle", "Not approved yet")
        };

        return View("~/Plugins/ThemeKit.RichProductReview/Views/AdminImagesColumn.cshtml", model);
    }

    /// <summary>Gets a locale resource, falling back to the given text when it is missing.</summary>
    protected virtual async Task<string> GetResourceOrDefaultAsync(string key, string defaultValue)
    {
        var value = await _localizationService.GetResourceAsync(key);
        return string.IsNullOrWhiteSpace(value) || value == key ? defaultValue : value;
    }
}
