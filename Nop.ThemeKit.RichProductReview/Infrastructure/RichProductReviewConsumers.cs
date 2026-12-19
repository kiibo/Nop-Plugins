using Nop.Core.Domain.Catalog;
using Nop.Core.Events;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Configuration;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.RichProductReview.Infrastructure;

/// <summary>
/// Attaches a customer's pending pictures to a freshly created product review, so the
/// native comment submission flow stays untouched: images are uploaded up-front
/// via AJAX and linked automatically the moment the comment is inserted.
/// Consumers are discovered and registered automatically.
/// </summary>
public class RichProductReviewConsumers : IConsumer<EntityInsertedEvent<ProductReview>>
{
    protected readonly IRichProductReviewService _richProductReviewService;
    protected readonly ISettingService _settingService;

    public RichProductReviewConsumers(IRichProductReviewService richProductReviewService, ISettingService settingService)
    {
        _richProductReviewService = richProductReviewService;
        _settingService = settingService;
    }

    public async Task HandleEventAsync(EntityInsertedEvent<ProductReview> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        if (!settings.Enabled)
            return;

        await _richProductReviewService.AttachPendingPicturesAsync(eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }
}
