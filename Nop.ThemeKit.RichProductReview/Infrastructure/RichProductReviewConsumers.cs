using Nop.Core.Domain.Catalog;
using Nop.Core.Events;
using Nop.Plugin.ThemeKit.RichProductReview.Services;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.RichProductReview.Infrastructure;

/// <summary>
/// Keeps the plugin's table in sync with the native review flow:
/// - on review insert the customer's pending pictures are attached automatically
/// - on review / product deletion the attached pictures (incl. the stored images) are removed
/// Consumers are discovered and registered automatically.
/// </summary>
public class RichProductReviewConsumers :
    IConsumer<EntityInsertedEvent<ProductReview>>,
    IConsumer<EntityDeletedEvent<ProductReview>>,
    IConsumer<EntityDeletedEvent<Product>>
{
    protected readonly IRichProductReviewService _richProductReviewService;
    protected readonly ISettingService _settingService;
    protected readonly IProductReviewService _productReviewService;

    public RichProductReviewConsumers(IRichProductReviewService richProductReviewService,
        ISettingService settingService,
        IProductReviewService productReviewService)
    {
        _richProductReviewService = richProductReviewService;
        _settingService = settingService;
        _productReviewService = productReviewService;
    }

    public async Task HandleEventAsync(EntityInsertedEvent<ProductReview> eventMessage)
    {
        var settings = await _settingService.LoadSettingAsync<RichProductReviewSettings>();
        if (!settings.Enabled)
            return;

        await _richProductReviewService.AttachPendingPicturesAsync(eventMessage.Entity.Id, eventMessage.Entity.CustomerId);
    }

    /// <summary>Review deleted (single or bulk) — drop its pictures.</summary>
    public async Task HandleEventAsync(EntityDeletedEvent<ProductReview> eventMessage)
    {
        await _richProductReviewService.DeleteReviewPicturesAsync(eventMessage.Entity.Id);
    }

    /// <summary>
    /// Product deleted. nopCommerce keeps the product's reviews untouched, so their
    /// pictures would be orphaned — clean them up here.
    /// </summary>
    public async Task HandleEventAsync(EntityDeletedEvent<Product> eventMessage)
    {
        var reviews = await _productReviewService.GetAllProductReviewsAsync(productId: eventMessage.Entity.Id, showHidden: true);
        foreach (var review in reviews)
            await _richProductReviewService.DeleteReviewPicturesAsync(review.Id);
    }
}
