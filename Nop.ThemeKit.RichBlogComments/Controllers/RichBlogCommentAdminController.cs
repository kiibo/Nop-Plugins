using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.RichBlogComments.Domain;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Blogs;
using Nop.Services.Media;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Controllers;

/// <summary>
/// Admin AJAX endpoints backing the "images" column of the Blog comments grid.
/// </summary>
[AuthorizeAdmin]
[Area(AreaNames.ADMIN)]
public class RichBlogCommentAdminController : BasePluginController
{
    protected readonly IRichBlogCommentService _richBlogCommentService;
    protected readonly IPictureService _pictureService;
    protected readonly IBlogService _blogService;

    public RichBlogCommentAdminController(IRichBlogCommentService richBlogCommentService,
        IPictureService pictureService,
        IBlogService blogService)
    {
        _richBlogCommentService = richBlogCommentService;
        _pictureService = pictureService;
        _blogService = blogService;
    }

    /// <summary>
    /// Gets the pictures and replies of the given blog comments.
    /// GET /Admin/RichBlogCommentAdmin/Pictures?ids=1,2,3
    /// </summary>
    [HttpGet]
    [CheckPermission(StandardPermission.ContentManagement.BLOG_COMMENTS_VIEW)]
    public async Task<IActionResult> Pictures(string? ids)
    {
        var commentIds = ParseIds(ids);

        var pictures = new Dictionary<string, object>();
        var replies = new Dictionary<string, object>();
        if (commentIds.Count > 0)
        {
            var rows = await _richBlogCommentService.GetCommentPicturesAsync(commentIds);
            foreach (var group in rows.GroupBy(p => p.BlogCommentId))
            {
                var items = new List<object>();
                foreach (var row in group.OrderBy(p => p.Id))
                {
                    items.Add(new
                    {
                        thumbUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 48),
                        fullUrl = await _pictureService.GetPictureUrlAsync(row.PictureId, 0),
                        approved = row.IsApproved
                    });
                }

                pictures[group.Key.ToString()] = items;
            }

            foreach (var group in (await _richBlogCommentService.GetRepliesByCommentIdsAsync(commentIds)).GroupBy(r => r.BlogCommentId))
            {
                replies[group.Key.ToString()] = group.OrderBy(r => r.Id).Select(r => new
                {
                    id = r.Id,
                    authorName = r.AuthorName,
                    text = r.ReplyText,
                    isAdminReply = r.IsAdminReply,
                    approved = r.IsApproved,
                    createdOn = r.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
                }).ToList();
            }
        }

        return Json(new { pictures, replies });
    }

    /// <summary>Stores an administrator reply to a blog comment (always approved).</summary>
    [HttpPost]
    [CheckPermission(StandardPermission.ContentManagement.BLOG_COMMENTS_CREATE_EDIT_DELETE)]
    public async Task<IActionResult> Reply(int blogCommentId, string? text)
    {
        var reply = (text ?? string.Empty).Trim();
        if (blogCommentId <= 0 || reply.Length == 0 || reply.Length > 2000)
            return Json(new { success = false });

        var comment = await _blogService.GetBlogCommentByIdAsync(blogCommentId);
        if (comment == null)
            return Json(new { success = false });

        var row = new RichBlogCommentReply
        {
            BlogCommentId = blogCommentId,
            CustomerId = 0,
            AuthorName = "Store",
            ReplyText = reply,
            IsAdminReply = true,
            IsApproved = true,
            CreatedOnUtc = DateTime.UtcNow
        };
        await _richBlogCommentService.AddReplyAsync(row);

        return Json(new
        {
            success = true,
            reply = new
            {
                id = row.Id,
                authorName = row.AuthorName,
                text = row.ReplyText,
                isAdminReply = true,
                approved = true,
                createdOn = row.CreatedOnUtc.ToString("yyyy-MM-dd HH:mm")
            }
        });
    }

    /// <summary>Approves / hides a reply.</summary>
    [HttpPost]
    [CheckPermission(StandardPermission.ContentManagement.BLOG_COMMENTS_CREATE_EDIT_DELETE)]
    public async Task<IActionResult> ApproveReply(int id, bool approved)
    {
        await _richBlogCommentService.SetReplyApprovedAsync(id, approved);
        return Json(new { success = true });
    }

    /// <summary>Deletes a reply.</summary>
    [HttpPost]
    [CheckPermission(StandardPermission.ContentManagement.BLOG_COMMENTS_CREATE_EDIT_DELETE)]
    public async Task<IActionResult> DeleteReply(int id)
    {
        await _richBlogCommentService.DeleteReplyAsync(id);
        return Json(new { success = true });
    }

    protected static List<int> ParseIds(string? ids) =>
        (ids ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(id => int.TryParse(id, out var value) ? value : 0)
            .Where(id => id > 0)
            .Distinct()
            .Take(200)
            .ToList();
}
