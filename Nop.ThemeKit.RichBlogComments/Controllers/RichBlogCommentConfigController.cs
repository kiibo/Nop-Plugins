using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichBlogComments.Models;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Services.Messages;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Controllers;

[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class RichBlogCommentConfigController : BasePluginController
{
    private readonly ISettingService _settingService;
    private readonly ILocalizationService _localizationService;
    private readonly INotificationService _notificationService;
    private readonly IPictureService _pictureService;
    private readonly IRichBlogCommentService _richBlogCommentService;

    public RichBlogCommentConfigController(ISettingService settingService,
        ILocalizationService localizationService,
        INotificationService notificationService,
        IPictureService pictureService,
        IRichBlogCommentService richBlogCommentService)
    {
        _settingService = settingService;
        _localizationService = localizationService;
        _notificationService = notificationService;
        _pictureService = pictureService;
        _richBlogCommentService = richBlogCommentService;
    }

    [HttpGet]
    public async Task<IActionResult> Configure()
    {
        await EnsureHintResourcesAsync();
        return View("~/Plugins/ThemeKit.RichBlogComments/Views/Configure.cshtml", await PrepareModelAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Configure(ConfigurationModel model)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        settings.Enabled = model.Enabled;
        settings.AutoApprove = model.AutoApprove;
        settings.MaxImagesPerComment = Math.Max(1, Math.Min(20, model.MaxImagesPerComment));
        settings.MaxFileSizeKb = Math.Max(64, Math.Min(20480, model.MaxFileSizeKb));
        settings.AllowedExtensions = string.IsNullOrWhiteSpace(model.AllowedExtensions)
            ? "jpg,jpeg,png,gif,webp"
            : model.AllowedExtensions.Trim().ToLowerInvariant();
        settings.ThumbSize = Math.Max(50, Math.Min(600, model.ThumbSize));
        settings.FullSize = Math.Max(0, Math.Min(4000, model.FullSize));
        settings.EnableCustomerReplies = model.EnableCustomerReplies;
        settings.RepliesRequireApproval = model.RepliesRequireApproval;
        settings.MaxReplyLength = Math.Max(10, Math.Min(4000, model.MaxReplyLength));

        await _settingService.SaveSettingAsync(settings);

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));
        return RedirectToAction("Configure");
    }

    /// <summary>Approve / hide a picture.</summary>
    [HttpPost]
    public async Task<IActionResult> ToggleApproved(int id)
    {
        var row = await _richBlogCommentService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richBlogCommentService.SetApprovedAsync(id, !row.IsApproved);

        return RedirectToAction("Configure");
    }

    /// <summary>Delete a picture (link row + stored image).</summary>
    [HttpPost]
    public async Task<IActionResult> DeletePicture(int id)
    {
        var row = await _richBlogCommentService.GetPictureRowByIdAsync(id);
        if (row != null)
            await _richBlogCommentService.DeletePictureAsync(row);

        return RedirectToAction("Configure");
    }

    /// <summary>Approve / hide a reply.</summary>
    [HttpPost]
    public async Task<IActionResult> ToggleReplyApproved(int id)
    {
        var reply = await _richBlogCommentService.GetReplyByIdAsync(id);
        if (reply != null)
            await _richBlogCommentService.SetReplyApprovedAsync(id, !reply.IsApproved);

        return RedirectToAction("Configure");
    }

    /// <summary>Delete a reply.</summary>
    [HttpPost]
    public async Task<IActionResult> DeleteReply(int id)
    {
        await _richBlogCommentService.DeleteReplyAsync(id);
        return RedirectToAction("Configure");
    }

    [NonAction]
    private async Task<ConfigurationModel> PrepareModelAsync()
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        var model = new ConfigurationModel
        {
            Enabled = settings.Enabled,
            AutoApprove = settings.AutoApprove,
            MaxImagesPerComment = settings.MaxImagesPerComment,
            MaxFileSizeKb = settings.MaxFileSizeKb,
            AllowedExtensions = settings.AllowedExtensions,
            ThumbSize = settings.ThumbSize,
            FullSize = settings.FullSize,
            EnableCustomerReplies = settings.EnableCustomerReplies,
            RepliesRequireApproval = settings.RepliesRequireApproval,
            MaxReplyLength = settings.MaxReplyLength
        };

        foreach (var row in await _richBlogCommentService.GetLatestPicturesAsync(50))
        {
            model.RecentPictures.Add(new AdminPictureModel
            {
                Id = row.Id,
                ThumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 100),
                BlogCommentId = row.BlogCommentId,
                CustomerId = row.CustomerId,
                IsApproved = row.IsApproved,
                CreatedOn = row.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
            });
        }

        foreach (var reply in await _richBlogCommentService.GetLatestRepliesAsync(50))
        {
            model.RecentReplies.Add(new AdminReplyModel
            {
                Id = reply.Id,
                BlogCommentId = reply.BlogCommentId,
                IsAdminReply = reply.IsAdminReply,
                AuthorName = reply.AuthorName,
                ReplyText = reply.ReplyText,
                IsApproved = reply.IsApproved,
                CreatedOn = reply.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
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
            ["Plugins.ThemeKit.RichBlogComments.Enabled"] = "Enabled",
            ["Plugins.ThemeKit.RichBlogComments.Enabled.Hint"] = "Master switch. When disabled, no image upload or picture display is shown.",
            ["Plugins.ThemeKit.RichBlogComments.AutoApprove"] = "Auto-approve pictures",
            ["Plugins.ThemeKit.RichBlogComments.AutoApprove.Hint"] = "Show uploaded pictures immediately. When unchecked, pictures stay hidden on the blog post page until approved in the moderation list below (the admin grid column always shows them).",
            ["Plugins.ThemeKit.RichBlogComments.MaxImagesPerComment"] = "Max images per comment",
            ["Plugins.ThemeKit.RichBlogComments.MaxImagesPerComment.Hint"] = "Maximum number of images a customer can attach to one blog comment.",
            ["Plugins.ThemeKit.RichBlogComments.MaxFileSizeKb"] = "Max image size (KB)",
            ["Plugins.ThemeKit.RichBlogComments.MaxFileSizeKb.Hint"] = "Maximum size of a single uploaded image in kilobytes.",
            ["Plugins.ThemeKit.RichBlogComments.AllowedExtensions"] = "Allowed file extensions",
            ["Plugins.ThemeKit.RichBlogComments.AllowedExtensions.Hint"] = "Comma-separated list of accepted image file extensions, e.g. jpg,jpeg,png,gif,webp.",
            ["Plugins.ThemeKit.RichBlogComments.ThumbSize"] = "Thumbnail size (px)",
            ["Plugins.ThemeKit.RichBlogComments.ThumbSize.Hint"] = "Longest side of the thumbnails shown in the blog comment picture grid.",
            ["Plugins.ThemeKit.RichBlogComments.FullSize"] = "Full-size target (px)",
            ["Plugins.ThemeKit.RichBlogComments.FullSize.Hint"] = "Longest side of the image opened when a thumbnail is clicked. 0 = original size.",
            ["Plugins.ThemeKit.RichBlogComments.EnableCustomerReplies"] = "Customer replies",
            ["Plugins.ThemeKit.RichBlogComments.EnableCustomerReplies.Hint"] = "Allow customers to reply to blog comments (one level deep). Replies use the shared reply form under the comment form.",
            ["Plugins.ThemeKit.RichBlogComments.RepliesRequireApproval"] = "Replies require approval",
            ["Plugins.ThemeKit.RichBlogComments.RepliesRequireApproval.Hint"] = "Customer replies stay hidden until approved (in the moderation list below or in the Blog comments grid). Store replies from the admin area are always visible.",
            ["Plugins.ThemeKit.RichBlogComments.MaxReplyLength"] = "Max reply length",
            ["Plugins.ThemeKit.RichBlogComments.MaxReplyLength.Hint"] = "Maximum number of characters of a reply.",
            ["Plugins.ThemeKit.RichBlogComments.AdminImagesColumnTitle"] = "Images",
            ["Plugins.ThemeKit.RichBlogComments.AdminPendingTitle"] = "Not approved yet"
        };
        await localizationService.AddOrUpdateLocaleResourceAsync(resources);
    }

    private async Task EnsureHintResourcesAsync() =>
        await EnsureHintResourcesAsync(_localizationService);
}
