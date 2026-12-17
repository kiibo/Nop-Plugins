using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Catalog;
using Nop.Core.Events;
using Nop.Plugin.ThemeKit.RichComment.Services;
using Nop.Services.Configuration;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.RichComment.Infrastructure;

/// <summary>
/// Attaches a customer's pending pictures to a freshly created comment, so the
/// native comment submission flow stays untouched: images are uploaded up-front
/// via AJAX and linked automatically the moment the review/comment is inserted.
/// Consumers are discovered and registered automatically.
/// </summary>
public class RichCommentConsumers :
    IConsumer<EntityInsertedEvent<ProductReview>>,
    IConsumer<EntityInsertedEvent<BlogComment>>
{
    protected readonly IRichCommentService _richCommentService;
    protected readonly ISettingService _settingService;

    public RichCommentConsumers(IRichCommentService richCommentService, ISettingService settingService)
    {
        _richCommentService = richCommentService;
        _settingService = settingService;
    }

    public async Task HandleEventAsync(EntityInsertedEvent<ProductReview> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        if (!settings.Enabled || !settings.EnableProductReviewImages)
            return;

        await _richCommentService.AttachPendingPicturesAsync(
            (int)RichCommentCommentType.ProductReview, eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }

    public async Task HandleEventAsync(EntityInsertedEvent<BlogComment> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichCommentSettings>();
        if (!settings.Enabled || !settings.EnableBlogCommentImages)
            return;

        await _richCommentService.AttachPendingPicturesAsync(
            (int)RichCommentCommentType.BlogComment, eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }
}
