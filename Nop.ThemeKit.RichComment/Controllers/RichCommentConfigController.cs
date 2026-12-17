using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichComment.Models;
using Nop.Plugin.ThemeKit.RichComment.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichComment.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class RichCommentConfigController : BasePluginController
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IPictureService _pictureService;
    private readonly IRichCommentService _richCommentService;

    public RichCommentConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPictureService pictureService,
        IRichCommentService richCommentService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _pictureService = pictureService;
        _richCommentService = richCommentService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.RichComment/Views/Configure.cshtml", await PrepareModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        settings.Enabled = model.Enabled;
        settings.EnableProductReviewImages = model.EnableProductReviewImages;
        settings.EnableBlogCommentImages = model.EnableBlogCommentImages;
        settings.AutoApprove = model.AutoApprove;
        settings.MaxImagesPerComment = Math.Max(1, Math.Min(20, model.MaxImagesPerComment));
        settings.MaxFileSizeKb = Math.Max(64, Math.Min(20480, model.MaxFileSizeKb));
        settings.AllowedExtensions = string.IsNullOrWhiteSpace(model.AllowedExtensions)
            ? "jpg,jpeg,png,gif,webp"
            : model.AllowedExtensions.Trim().ToLowerInvariant();
        settings.ThumbSize = Math.Max(50, Math.Min(600, model.ThumbSize));
        settings.FullSize = Math.Max(0, Math.Min(4000, model.FullSize));

        await _settingService.SaveSettingAsync(settings);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction("Configure");
    }

    /// <summary>Approve / hide a picture.</summary>
    [HttpPost]
    public async Task<IActionResult> ToggleApproved(int id)
    {
        var row = await _richCommentService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richCommentService.SetApprovedAsync(id, !row.IsApproved);

        return RedirectToAction("Configure");
    }

    /// <summary>Delete a picture (link row + stored image).</summary>
    [HttpPost]
    public async Task<IActionResult> DeletePicture(int id)
    {
        var row = await _richCommentService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richCommentService.DeletePictureAsync(row);

        return RedirectToAction("Configure");
    }

    [NonAction]
    private async Task<ConfigurationModel> PrepareModelAsync()
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            EnableProductReviewImages = settings.EnableProductReviewImages,
            EnableBlogCommentImages = settings.EnableBlogCommentImages,
            AutoApprove = settings.AutoApprove,
            MaxImagesPerComment = settings.MaxImagesPerComment,
            MaxFileSizeKb = settings.MaxFileSizeKb,
            AllowedExtensions = settings.AllowedExtensions,
            ThumbSize = settings.ThumbSize,
            FullSize = settings.FullSize
        };

        foreach (var row in await _richCommentService.GetLatestPicturesAsync(50))
        {
            model.RecentPictures.Add(new AdminPictureModel
            {
                Id = row.Id,
                ThumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 100),
                CommentType = row.CommentType == (int)RichCommentCommentType.BlogComment ? "Blog comment" : "Product review",
                CommentId = row.CommentId,
                CustomerId = row.CustomerId,
                IsApproved = row.IsApproved,
                CreatedOn = row.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
            });
        }

        return model;
    }

    /// <summary>
    /// nop-native label + hint resources (the ? tooltip on admin labels).
    /// Idempotent — also covers upgrades where InstallAsync did not run again.
    /// </summary>
    [NonAction]
    public static async Task EnsureHintResourcesAsync(ILocalizationService localizationService)
    {
        var resources = new Dictionary<string, string>
        {
            ["Plugins.ThemeKit.RichComment.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.RichComment.Enabled.Hint"] = "Master switch. When disabled, no image upload or picture display is shown.",
            ["Plugins.ThemeKit.RichComment.EnableProductReviewImages"] = "Images on product reviews",
            ["Plugins.ThemeKit.RichComment.EnableProductReviewImages.Hint"] = "Allow customers to attach pictures to product reviews and show them inside the review.",
            ["Plugins.ThemeKit.RichComment.EnableBlogCommentImages"] = "Images on blog comments",
            ["Plugins.ThemeKit.RichComment.EnableBlogCommentImages.Hint"] = "Allow customers to attach pictures to blog comments and show them inside the comment.",
            ["Plugins.ThemeKit.RichComment.AutoApprove"] = "Auto-approve pictures",
            ["Plugins.ThemeKit.RichComment.AutoApprove.Hint"] = "Show uploaded pictures immediately. When unchecked, pictures stay hidden until approved in the moderation list below.",
            ["Plugins.ThemeKit.RichComment.MaxImagesPerComment"] = "Max images per comment",
            ["Plugins.ThemeKit.RichComment.MaxImagesPerComment.Hint"] = "Maximum number of images a customer can attach to one review or comment.",
            ["Plugins.ThemeKit.RichComment.MaxFileSizeKb"] = "Max image size (KB)",
            ["Plugins.ThemeKit.RichComment.MaxFileSizeKb.Hint"] = "Maximum size of a single uploaded image in kilobytes.",
            ["Plugins.ThemeKit.RichComment.AllowedExtensions"] = "Allowed file extensions",
            ["Plugins.ThemeKit.RichComment.AllowedExtensions.Hint"] = "Comma-separated list of accepted image file extensions, e.g. jpg,jpeg,png,gif,webp.",
            ["Plugins.ThemeKit.RichComment.ThumbSize"] = "Thumbnail size (px)",
            ["Plugins.ThemeKit.RichComment.ThumbSize.Hint"] = "Longest side of the thumbnails shown in the comment picture grid.",
            ["Plugins.ThemeKit.RichComment.FullSize"] = "Full-size target (px)",
            ["Plugins.ThemeKit.RichComment.FullSize.Hint"] = "Longest side of the image opened when a thumbnail is clicked. 0 = original size."
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    private async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}
