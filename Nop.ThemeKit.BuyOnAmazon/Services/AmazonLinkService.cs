using Nop.Data;
using Nop.Plugin.ThemeKit.BuyOnAmazon.Domain;

namespace Nop.Plugin.ThemeKit.BuyOnAmazon.Services;

public interface IAmazonLinkService
{
    Task<AmazonProductLink?> GetByProductIdAsync(int productId);
    Task<string> GetUrlAsync(int productId);
    Task SaveUrlAsync(int productId, string? url);
    Task<IList<AmazonProductLink>> GetAllAsync();
}

public class AmazonLinkService : IAmazonLinkService
{
    protected readonly IRepository<AmazonProductLink> _repository;

    public AmazonLinkService(IRepository<AmazonProductLink> repository)
    {
        _repository = repository;
    }

    public virtual async Task<AmazonProductLink?> GetByProductIdAsync(int productId) =>
        await _repository.Table.FirstOrDefaultAsync(l => l.ProductId == productId);

    public virtual async Task<string> GetUrlAsync(int productId) =>
        (await GetByProductIdAsync(productId))?.Url ?? string.Empty;

    public virtual async Task SaveUrlAsync(int productId, string? url)
    {
        if (productId <= 0)
            return;

        url = (url ?? string.Empty).Trim();
        var existing = await GetByProductIdAsync(productId);

        if (string.IsNullOrEmpty(url))
        {
            if (existing != null)
                await _repository.DeleteAsync(existing);
            return;
        }

        if (existing != null)
        {
            existing.Url = url;
            existing.UpdatedOnUtc = DateTime.UtcNow;
            await _repository.UpdateAsync(existing);
        }
        else
        {
            await _repository.InsertAsync(new AmazonProductLink
            {
                ProductId = productId,
                Url = url,
                UpdatedOnUtc = DateTime.UtcNow
            });
        }
    }

    public virtual async Task<IList<AmazonProductLink>> GetAllAsync() =>
        await _repository.Table.OrderBy(l => l.ProductId).ToListAsync();
}
