using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Security;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Blogs;
using Nop.Services.Configuration;
using Nop.Services.Customers;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Controllers;

/// <summary>
/// Public AJAX endpoint used by the comment reply form.
/// </summary>
public class RichBlogCommentReplyController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly IRichBlogCommentService _richBlogCommentService;
    protected readonly IBlogService _blogService;
    protected readonly IWorkContext _workContext;
    protected readonly ICustomerService _customerService;
    protected readonly BlogSettings _blogSettings;
    protected readonly CaptchaSettings _captchaSettings;

    public RichBlogCommentReplyController(ISettingService settingService,
        IRichBlogCommentService richBlogCommentService,
        IBlogService blogService,
        IWorkContext workContext,
        ICustomerService customerService,
        BlogSettings blogSettings,
        CaptchaSettings captchaSettings)
    {
        _settingService = settingService;
        _richBlogCommentService = richBlogCommentService;
        _blogService = blogService;
        _workContext = workContext;
        _customerService = customerService;
        _blogSettings = blogSettings;
        _captchaSettings = captchaSettings;
    }

    [HttpPost]
    [ValidateCaptcha]
    public async Task<IActionResult> Reply(int blogCommentId, string? replyText, bool captchaValid)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled || !settings.EnableCustomerReplies)
            return Json(new { success = false, message = "Replies are disabled." });

        var customer = await _workContext.GetCurrentCustomerAsync();
        if (await _customerService.IsGuestAsync(customer) && !_blogSettings.AllowNotRegisteredUsersToLeaveComments)
            return Json(new { success = false, message = "Only registered users can leave replies." });

        //same captcha rules as the native blog comment form
        if (_captchaSettings.Enabled && _captchaSettings.ShowOnBlogCommentPage && !captchaValid)
            return Json(new { success = false, message = "The captcha verification failed, please try again." });

        var comment = await _blogService.GetBlogCommentByIdAsync(blogCommentId);
        if (comment == null || !comment.IsApproved)
            return Json(new { success = false, message = "The comment was not found." });

        var text = (replyText ?? string.Empty).Trim();
        var maxLength = Math.Max(10, Math.Min(4000, settings.MaxReplyLength));
        if (text.Length == 0)
            return Json(new { success = false, message = "Please enter a reply." });
        if (text.Length > maxLength)
            return Json(new { success = false, message = $"The reply is too long (max {maxLength} characters)." });

        var reply = new RichBlogCommentReply
        {
            BlogCommentId = comment.Id,
            CustomerId = customer.Id,
            AuthorName = await _customerService.FormatUsernameAsync(customer),
            ReplyText = text,
            IsAdminReply = false,
            IsApproved = !settings.RepliesRequireApproval,
            CreatedOnUtc = DateTime.UtcNow
        };
        await _richBlogCommentService.AddReplyAsync(reply);

        return Json(new
        {
            success = true,
            approved = reply.IsApproved,
            reply = new
            {
                id = reply.Id,
                authorName = reply.AuthorName,
                text = reply.ReplyText,
                isAdminReply = false,
                createdOn = reply.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
            }
        });
    }
}
