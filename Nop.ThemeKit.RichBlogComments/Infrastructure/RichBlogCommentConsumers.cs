using Nop.Core.Domain.Blogs;
using Nop.Core.Events;
using Nop.Plugin.ThemeKit.RichBlogComments.Services;
using Nop.Services.Configuration;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.RichBlogComments.Infrastructure;

/// <summary>
/// Attaches a customer's pending pictures to a freshly created blog comment, so the
/// native comment submission flow stays untouched: images are uploaded up-front
/// via AJAX and linked automatically the moment the comment is inserted.
/// Consumers are discovered and registered automatically.
/// </summary>
public class RichBlogCommentConsumers : IConsumer<EntityInsertedEvent<BlogComment>>
{
    protected readonly IRichBlogCommentService _richBlogCommentService;
    protected readonly ISettingService _settingService;

    public RichBlogCommentConsumers(IRichBlogCommentService richBlogCommentService, ISettingService settingService)
    {
        _richBlogCommentService = richBlogCommentService;
        _settingService = settingService;
    }

    public async Task HandleEventAsync(EntityInsertedEvent<BlogComment> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichBlogCommentSettings>();
        if (!settings.Enabled)
            return;

        await _richBlogCommentService.AttachPendingPicturesAsync(eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }
}
