using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichProductReview.Models;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichProductReview.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class RichProductReviewConfigController : BasePluginController
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IPictureService _pictureService;
    private readonly IRichProductReviewService _richProductReviewService;

    public RichProductReviewConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPictureService pictureService,
        IRichProductReviewService richProductReviewService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _pictureService = pictureService;
        _richProductReviewService = richProductReviewService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.RichProductReview/Views/Configure.cshtml", await PrepareModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        settings.Enabled = model.Enabled;
        settings.AutoApprove = model.AutoApprove;
        settings.MaxImagesPerReview = Math.Max(1, Math.Min(20, model.MaxImagesPerReview));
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
        var row = await _richProductReviewService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richProductReviewService.SetApprovedAsync(id, !row.IsApproved);

        return RedirectToAction("Configure");
    }

    /// <summary>Delete a picture (link row + stored image).</summary>
    [HttpPost]
    public async Task<IActionResult> DeletePicture(int id)
    {
        var row = await _richProductReviewService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richProductReviewService.DeletePictureAsync(row);

        return RedirectToAction("Configure");
    }

    [NonAction]
    private async Task<ConfigurationModel> PrepareModelAsync()
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            AutoApprove = settings.AutoApprove,
            MaxImagesPerReview = settings.MaxImagesPerReview,
            MaxFileSizeKb = settings.MaxFileSizeKb,
            AllowedExtensions = settings.AllowedExtensions,
            ThumbSize = settings.ThumbSize,
            FullSize = settings.FullSize
        };

        foreach (var row in await _richProductReviewService.GetLatestPicturesAsync(50))
        {
            model.RecentPictures.Add(new AdminPictureModel
            {
                Id = row.Id,
                ThumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 100),
                ProductReviewId = row.ProductReviewId,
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
            ["Plugins.ThemeKit.RichProductReview.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.RichProductReview.Enabled.Hint"] = "Master switch. When disabled, no image upload or picture display is shown.",
            ["Plugins.ThemeKit.RichProductReview.AutoApprove"] = "Auto-approve pictures",
            ["Plugins.ThemeKit.RichProductReview.AutoApprove.Hint"] = "Show uploaded pictures immediately. When unchecked, pictures stay hidden on the product page until approved in the moderation list below (the admin grid column always shows them).",
            ["Plugins.ThemeKit.RichProductReview.MaxImagesPerReview"] = "Max images per review",
            ["Plugins.ThemeKit.RichProductReview.MaxImagesPerReview.Hint"] = "Maximum number of images a customer can attach to one product review.",
            ["Plugins.ThemeKit.RichProductReview.MaxFileSizeKb"] = "Max image size (KB)",
            ["Plugins.ThemeKit.RichProductReview.MaxFileSizeKb.Hint"] = "Maximum size of a single uploaded image in kilobytes.",
            ["Plugins.ThemeKit.RichProductReview.AllowedExtensions"] = "Allowed file extensions",
            ["Plugins.ThemeKit.RichProductReview.AllowedExtensions.Hint"] = "Comma-separated list of accepted image file extensions, e.g. jpg,jpeg,png,gif,webp.",
            ["Plugins.ThemeKit.RichProductReview.ThumbSize"] = "Thumbnail size (px)",
            ["Plugins.ThemeKit.RichProductReview.ThumbSize.Hint"] = "Longest side of the thumbnails shown in the product review picture grid.",
            ["Plugins.ThemeKit.RichProductReview.FullSize"] = "Full-size target (px)",
            ["Plugins.ThemeKit.RichProductReview.FullSize.Hint"] = "Longest side of the image opened when a thumbnail is clicked. 0 = original size.",
            ["Plugins.ThemeKit.RichProductReview.AdminImagesColumnTitle"] = "Images",
            ["Plugins.ThemeKit.RichProductReview.AdminPendingTitle"] = "Not approved yet"
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    private async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}
