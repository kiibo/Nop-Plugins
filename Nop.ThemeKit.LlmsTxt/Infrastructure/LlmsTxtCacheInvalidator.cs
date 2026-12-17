using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Topics;
using Nop.Plugin.ThemeKit.LlmsTxt.Services;
using Nop.Core.Events;
using Nop.Services.Events;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Infrastructure;

/// <summary>
/// Drops the cached llms documents whenever catalog or content data changes, so
/// newly added or edited content is reflected in /llms.txt and /llms-full.txt on
/// the very next request. Consumers are discovered and registered automatically.
/// </summary>
public class LlmsTxtCacheInvalidator :
    IConsumer<EntityInsertedEvent<Product>>, IConsumer<EntityUpdatedEvent<Product>>, IConsumer<EntityDeletedEvent<Product>>,
    IConsumer<EntityInsertedEvent<Category>>, IConsumer<EntityUpdatedEvent<Category>>, IConsumer<EntityDeletedEvent<Category>>,
    IConsumer<EntityInsertedEvent<Manufacturer>>, IConsumer<EntityUpdatedEvent<Manufacturer>>, IConsumer<EntityDeletedEvent<Manufacturer>>,
    IConsumer<EntityInsertedEvent<Topic>>, IConsumer<EntityUpdatedEvent<Topic>>, IConsumer<EntityDeletedEvent<Topic>>,
    IConsumer<EntityInsertedEvent<BlogPost>>, IConsumer<EntityUpdatedEvent<BlogPost>>, IConsumer<EntityDeletedEvent<BlogPost>>
{
    protected readonly ILlmsTxtService _llmsTxtService;

    public LlmsTxtCacheInvalidator(ILlmsTxtService llmsTxtService)
    {
        _llmsTxtService = llmsTxtService;
    }

    public Task HandleEventAsync(EntityInsertedEvent<Product> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityUpdatedEvent<Product> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityDeletedEvent<Product> eventMessage) => _llmsTxtService.ClearCacheAsync();

    public Task HandleEventAsync(EntityInsertedEvent<Category> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityUpdatedEvent<Category> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityDeletedEvent<Category> eventMessage) => _llmsTxtService.ClearCacheAsync();

    public Task HandleEventAsync(EntityInsertedEvent<Manufacturer> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityUpdatedEvent<Manufacturer> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityDeletedEvent<Manufacturer> eventMessage) => _llmsTxtService.ClearCacheAsync();

    public Task HandleEventAsync(EntityInsertedEvent<Topic> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityUpdatedEvent<Topic> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityDeletedEvent<Topic> eventMessage) => _llmsTxtService.ClearCacheAsync();

    public Task HandleEventAsync(EntityInsertedEvent<BlogPost> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityUpdatedEvent<BlogPost> eventMessage) => _llmsTxtService.ClearCacheAsync();
    public Task HandleEventAsync(EntityDeletedEvent<BlogPost> eventMessage) => _llmsTxtService.ClearCacheAsync();
}
