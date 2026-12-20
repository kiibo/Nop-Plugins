using Nop.Core.Domain.Blogs;
using Nop.Core.Events;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Blogs;
using Nop.Services.Configuration;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Infrastructure;

/// <summary>
/// Keeps the plugin's tables in sync with the native comment flow:
/// - on comment insert the customer's pending pictures are attached automatically
/// - on comment / blog post deletion the attached pictures (incl. the stored
///   images) and the replies are removed
/// Consumers are discovered and registered automatically.
/// </summary>
public class RichBlogCommentConsumers :
    IConsumer<EntityInsertedEvent<BlogComment>>,
    IConsumer<EntityDeletedEvent<BlogComment>>,
    IConsumer<EntityDeletedEvent<BlogPost>>
{
    protected readonly IRichBlogCommentService _richBlogCommentService;
    protected readonly ISettingService _settingService;
    protected readonly IBlogService _blogService;

    public RichBlogCommentConsumers(IRichBlogCommentService richBlogCommentService,
        ISettingService settingService,
        IBlogService blogService)
    {
        _richBlogCommentService = richBlogCommentService;
        _settingService = settingService;
        _blogService = blogService;
    }

    public async Task HandleEventAsync(EntityInsertedEvent<BlogComment> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return;

        await _richBlogCommentService.AttachPendingPicturesAsync(eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }

    /// <summary>Comment deleted (single, bulk, or the whole list) — drop its pictures and replies.</summary>
    public async Task HandleEventAsync(EntityDeletedEvent<BlogComment> eventMessage)
    {
        await DeleteCommentDataAsync(eventMessage.Entity.Id);
    }

    /// <summary>
    /// Blog post deleted. nopCommerce keeps the post's comments untouched, so their
    /// pictures and replies would be orphaned — clean them up here.
    /// </summary>
    public async Task HandleEventAsync(EntityDeletedEvent<BlogPost> eventMessage)
    {
        var comments = await _blogService.GetAllCommentsAsync(blogPostId: eventMessage.Entity.Id);
        foreach (var comment in comments)
            await DeleteCommentDataAsync(comment.Id);
    }

    protected virtual async Task DeleteCommentDataAsync(int blogCommentId)
    {
        await _richBlogCommentService.DeleteCommentPicturesAsync(blogCommentId);
        await _richBlogCommentService.DeleteCommentRepliesAsync(blogCommentId);
    }
}
