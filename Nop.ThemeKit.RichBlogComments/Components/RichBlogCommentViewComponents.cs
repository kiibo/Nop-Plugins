using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Security;
using Nop.Plugin.ThemeKit.RichBlogComments.Models;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Services.Helpers;
using Nop.Services.Html;
using Nop.Services.Localization;
using Nop.Services.Media;
using Nop.Web.Framework.Components;
using Nop.Web.Framework.Infrastructure;
using System.Text;
using System.Text.RegularExpressions;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Components;

/// <summary>
/// Renders the picture grid inside a blog comment.
/// </summary>
public class RichBlogCommentPicturesViewComponent : NopViewComponent
{
    private readonly ISettingService _settingService;
    private readonly IRichBlogCommentService _richBlogCommentService;
    private readonly IPictureService _pictureService;
    private readonly IHtmlFormatter _htmlFormatter;
    private readonly IWorkContext _workContext;
    private readonly ICustomerService _customerService;
    private readonly BlogSettings _blogSettings;
    private readonly CaptchaSettings _captchaSettings;
    private readonly IWebHelper _webHelper;

    public RichBlogCommentPicturesViewComponent(ISettingService settingService,
        IRichBlogCommentService richBlogCommentService,
        IPictureService pictureService,
        IHtmlFormatter htmlFormatter,
        IWorkContext workContext,
        ICustomerService customerService,
        BlogSettings blogSettings,
        CaptchaSettings captchaSettings,
        IWebHelper webHelper)
    {
        _settingService = settingService;
        _richBlogCommentService = richBlogCommentService;
        _pictureService = pictureService;
        _htmlFormatter = htmlFormatter;
        _workContext = workContext;
        _customerService = customerService;
        _blogSettings = blogSettings;
        _captchaSettings = captchaSettings;
        _webHelper = webHelper;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return Content("");

        var commentId = ResolveId(additionalData);
        if (commentId <= 0)
            return Content("");

        var model = new PicturesModel { CommentId = commentId };

        var rows = await _richBlogCommentService.GetCommentPicturesAsync(commentId, approvedOnly: true);
        foreach (var row in rows)
        {
            model.Items.Add(new PictureItemModel
            {
                ThumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.ThumbSize)),
                FullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, Math.Max(0, settings.FullSize))
            });
        }

        //approved replies (store replies + customer replies), one level deep
        foreach (var reply in await _richBlogCommentService.GetCommentRepliesAsync(commentId, approvedOnly: true))
        {
            model.Replies.Add(new ReplyItemModel
            {
                Id = reply.Id,
                IsAdminReply = reply.IsAdminReply,
                AuthorName = reply.AuthorName,
                ReplyTextHtml = Linkify(_htmlFormatter.FormatText(reply.ReplyText)),
                CreatedOn = reply.CreatedOnUtc.ToString("g")
            });
        }

        model.CanReply = settings.EnableCustomerReplies && await CanCurrentCustomerReplyAsync();
        model.ReplyUrl = _webHelper.GetStoreLocation() + RichBlogCommentDefaults.ReplyPath;
        model.MaxReplyLength = Math.Max(10, Math.Min(4000, settings.MaxReplyLength));
        model.ShowCaptcha = _captchaSettings.Enabled && _captchaSettings.ShowOnBlogCommentPage;

        if (model.Items.Count == 0 && model.Replies.Count == 0 && !model.CanReply)
            return Content("");

        return View("~/Plugins/ThemeKit.RichBlogComments/Views/PublicPictures.cshtml", model);
    }

    /// <summary>Whether the current visitor is allowed to reply to a comment.</summary>
    protected virtual async Task<bool> CanCurrentCustomerReplyAsync()
    {
        var customer = await _workContext.GetCurrentCustomerAsync();
        return !await _customerService.IsGuestAsync(customer) || _blogSettings.AllowNotRegisteredUsersToLeaveComments;
    }

    protected static readonly Regex UrlRegex =
        new(@"\b((?:https?:\/\/|www\.)[^\s<>""']+)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Turns bare URLs inside already formatted (HTML-encoded) text into clickable links.
    /// The input is escaped, so attribute injection is not possible.
    /// </summary>
    protected static string Linkify(string formattedText)
    {
        if (string.IsNullOrEmpty(formattedText))
            return string.Empty;

        var result = new StringBuilder();
        var last = 0;
        foreach (Match match in UrlRegex.Matches(formattedText))
        {
            var url = match.Value;
            var tail = string.Empty;
            while (url.Length > 0 && ".,;:!?)]".IndexOf(url[^1]) >= 0)
            {
                tail = url[^1] + tail;
                url = url[..^1];
            }
            if (url.Length == 0)
                continue;

            var href = url.StartsWith("www.", StringComparison.OrdinalIgnoreCase) ? "https://" + url : url;
            result.Append(formattedText[last..match.Index]);
            result.Append("<a href=\"").Append(href).Append("\" target=\"_blank\" rel=\"noopener noreferrer\">")
                .Append(url).Append("</a>").Append(tail);
            last = match.Index + match.Value.Length;
        }
        result.Append(formattedText[last..]);
        return result.ToString();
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
    private readonly IWorkContext _workContext;
    private readonly ICustomerService _customerService;
    private readonly BlogSettings _blogSettings;
    private readonly CaptchaSettings _captchaSettings;

    public RichBlogCommentUploadViewComponent(ISettingService settingService,
        IWebHelper webHelper,
        IWorkContext workContext,
        ICustomerService customerService,
        BlogSettings blogSettings,
        CaptchaSettings captchaSettings)
    {
        _settingService = settingService;
        _webHelper = webHelper;
        _workContext = workContext;
        _customerService = customerService;
        _blogSettings = blogSettings;
        _captchaSettings = captchaSettings;
    }

    public async Task<IViewComponentResult> InvokeAsync(string widgetZone, object? additionalData)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return Content("");

        var storeLocation = _webHelper.GetStoreLocation();

        var canReply = settings.EnableCustomerReplies;
        if (canReply)
        {
            var customer = await _workContext.GetCurrentCustomerAsync();
            canReply = !await _customerService.IsGuestAsync(customer) || _blogSettings.AllowNotRegisteredUsersToLeaveComments;
        }

        var model = new UploadModel
        {
            UploadUrl = storeLocation + RichBlogCommentDefaults.UploadPath,
            RemoveUrl = storeLocation + RichBlogCommentDefaults.RemovePath,
            MaxImages = Math.Max(1, settings.MaxImagesPerComment),
            MaxFileSizeBytes = Math.Max(1, settings.MaxFileSizeKb) * 1024L,
            AllowedExtensions = settings.AllowedExtensions ?? string.Empty,
            Label = "Add pictures to your comment",
            ReplyUrl = storeLocation + RichBlogCommentDefaults.ReplyPath,
            ShowReplyForm = canReply,
            MaxReplyLength = Math.Max(10, Math.Min(4000, settings.MaxReplyLength)),
            ShowCaptcha = _captchaSettings.Enabled && _captchaSettings.ShowOnBlogCommentPage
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
            ReplyUrl = _webHelper.GetStoreLocation() + "Admin/RichBlogCommentAdmin/Reply",
            ApproveReplyUrl = _webHelper.GetStoreLocation() + "Admin/RichBlogCommentAdmin/ApproveReply",
            DeleteReplyUrl = _webHelper.GetStoreLocation() + "Admin/RichBlogCommentAdmin/DeleteReply",
            ImagesTitle = await GetResourceOrDefaultAsync("Plugins.ThemeKit.RichBlogComments.AdminImagesColumnTitle", "Images"),
            AnchorTitle = await GetResourceOrDefaultAsync("Admin.ContentManagement.Blog.Comments.Fields.Comment", "Comment"),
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
