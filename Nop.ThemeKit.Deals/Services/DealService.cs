using Nop.Data;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Services;

public class DealService : IDealService
{
    protected readonly IRepository<Deal> _dealRepository;
    protected readonly IRepository<DealPriceHistory> _priceRepository;
    protected readonly IRepository<DealClick> _clickRepository;

    public DealService(IRepository<Deal> dealRepository,
        IRepository<DealPriceHistory> priceRepository,
        IRepository<DealClick> clickRepository)
    {
        _dealRepository = dealRepository;
        _priceRepository = priceRepository;
        _clickRepository = clickRepository;
    }

    public virtual async Task<Deal?> GetDealByIdAsync(int id) =>
        id <= 0 ? null : await _dealRepository.GetByIdAsync(id);

    public virtual async Task<IList<Deal>> GetDealsByIdsAsync(IList<int> ids)
    {
        ids = (ids ?? new List<int>()).Where(id => id > 0).Distinct().ToList();
        if (ids.Count == 0)
            return new List<Deal>();

        return await _dealRepository.Table
            .Where(d => ids.Contains(d.Id))
            .ToListAsync();
    }

    public virtual async Task<IList<Deal>> SearchDealsAsync(string? search = null, int statusId = -1,
        int categoryId = 0, string? source = null, int pageIndex = 0, int pageSize = int.MaxValue)
    {
        var query = BuildSearchQuery(search, statusId, categoryId, source);
        return await query
            .OrderByDescending(d => d.CreatedOnUtc)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public virtual async Task<int> CountDealsAsync(string? search = null, int statusId = -1,
        int categoryId = 0, string? source = null) =>
        await BuildSearchQuery(search, statusId, categoryId, source).CountAsync();

    protected virtual IQueryable<Deal> BuildSearchQuery(string? search, int statusId, int categoryId, string? source)
    {
        var query = _dealRepository.Table;

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(d => d.ProductName.Contains(search) || d.Asin.Contains(search)
                || d.CouponCode.Contains(search));
        }

        if (statusId >= 0)
            query = query.Where(d => d.Status == statusId);

        if (categoryId > 0)
            query = query.Where(d => d.CategoryId == categoryId);

        if (!string.IsNullOrWhiteSpace(source))
        {
            source = source.Trim();
            query = query.Where(d => d.Source == source);
        }

        return query;
    }

    public virtual async Task<IList<Deal>> GetVisibleDealsAsync(int count = 0, int categoryId = 0)
    {
        var now = DealFormatter.UtcNow;
        var query = _dealRepository.Table
            .Where(d => d.Status == (int)DealStatus.Active && d.StartDate <= now && d.ExpireDate >= now);

        if (categoryId > 0)
            query = query.Where(d => d.CategoryId == categoryId);

        var ordered = query
            .OrderByDescending(d => d.DiscountPercent)
            .ThenByDescending(d => d.CreatedOnUtc);

        if (count > 0)
            return await ordered.Take(count).ToListAsync();

        return await ordered.ToListAsync();
    }

    public virtual async Task<int> CountVisibleDealsAsync(int categoryId = 0)
    {
        var now = DealFormatter.UtcNow;
        var query = _dealRepository.Table
            .Where(d => d.Status == (int)DealStatus.Active && d.StartDate <= now && d.ExpireDate >= now);

        if (categoryId > 0)
            query = query.Where(d => d.CategoryId == categoryId);

        return await query.CountAsync();
    }

    public virtual async Task InsertDealAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        deal.CreatedOnUtc = DealFormatter.UtcNow;
        deal.StartDate = DealFormatter.Unspecified(deal.StartDate);
        deal.ExpireDate = DealFormatter.Unspecified(deal.ExpireDate);
        await _dealRepository.InsertAsync(deal);
    }

    public virtual async Task UpdateDealAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        deal.StartDate = DealFormatter.Unspecified(deal.StartDate);
        deal.ExpireDate = DealFormatter.Unspecified(deal.ExpireDate);
        await _dealRepository.UpdateAsync(deal);
    }

    public virtual async Task DeleteDealAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        var clicks = await _clickRepository.Table.Where(c => c.DealId == deal.Id).ToListAsync();
        await _clickRepository.DeleteAsync(clicks);

        var prices = await _priceRepository.Table.Where(p => p.DealId == deal.Id).ToListAsync();
        await _priceRepository.DeleteAsync(prices);

        await _dealRepository.DeleteAsync(deal);
    }

    public virtual async Task SetStatusAsync(Deal deal, DealStatus status)
    {
        ArgumentNullException.ThrowIfNull(deal);
        deal.Status = (int)status;
        await _dealRepository.UpdateAsync(deal);
    }

    public virtual async Task ExtendDealAsync(Deal deal, int days)
    {
        ArgumentNullException.ThrowIfNull(deal);
        if (days <= 0)
            return;

        deal.ExpireDate = deal.ExpireDate.AddDays(days);

        //a deal extended after its expiry date can go live again once approved
        if (deal.Status == (int)DealStatus.Expired)
            deal.Status = (int)DealStatus.Pending;

        await _dealRepository.UpdateAsync(deal);
    }

    public virtual async Task ExpireNowAsync(Deal deal) =>
        await SetStatusAsync(deal, DealStatus.Expired);

    public virtual async Task<int> RunValidityMaintenanceAsync()
    {
        var now = DealFormatter.UtcNow;
        var expired = await _dealRepository.Table
            .Where(d => (d.Status == (int)DealStatus.Active || d.Status == (int)DealStatus.Disabled)
                && d.ExpireDate < now)
            .ToListAsync();

        if (expired.Count == 0)
            return 0;

        foreach (var deal in expired)
        {
            deal.Status = (int)DealStatus.Expired;
        }

        await _dealRepository.UpdateAsync(expired);
        return expired.Count;
    }

    public virtual async Task<IList<DealPriceHistory>> GetPriceHistoryAsync(int dealId) =>
        dealId <= 0
            ? new List<DealPriceHistory>()
            : await _priceRepository.Table
                .Where(p => p.DealId == dealId)
                .OrderByDescending(p => p.RecordedOnUtc)
                .ToListAsync();

    public virtual async Task<DealPriceHistory?> GetLatestPriceAsync(int dealId) =>
        dealId <= 0
            ? null
            : await _priceRepository.Table
                .Where(p => p.DealId == dealId)
                .OrderByDescending(p => p.RecordedOnUtc)
                .FirstOrDefaultAsync();

    public virtual async Task<DealPriceHistory> AddPriceRecordAsync(int dealId, decimal price,
        decimal originalPrice, string verificationSource)
    {
        var row = new DealPriceHistory
        {
            DealId = dealId,
            Price = price,
            OriginalPrice = originalPrice > 0 ? originalPrice : price,
            RecordedOnUtc = DealFormatter.UtcNow,
            VerificationSource = string.IsNullOrWhiteSpace(verificationSource)
                ? DealsDefaults.StoreProductVerificationSource
                : verificationSource.Trim()
        };
        await _priceRepository.InsertAsync(row);
        return row;
    }

    public virtual async Task<int> GetCountByStatusAsync(DealStatus status) =>
        await _dealRepository.Table.Where(d => d.Status == (int)status).CountAsync();

    public virtual async Task<int> GetTotalCountAsync() =>
        await _dealRepository.Table.CountAsync();

    public virtual async Task<IList<string>> GetDistinctSourcesAsync() =>
        await _dealRepository.Table
            .Select(d => d.Source)
            .Distinct()
            .OrderBy(s => s)
            .ToListAsync();
}
