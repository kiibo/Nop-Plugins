using Nop.Data;
using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Services;

public class DealService : IDealService
{
    protected readonly IRepository<Deal> _dealRepository;
    protected readonly IRepository<DealPriceHistory> _priceRepository;
    protected readonly IRepository<DealClick> _clickRepository;
    protected readonly IRepository<DealLocale> _localeRepository;

    public DealService(IRepository<Deal> dealRepository,
        IRepository<DealPriceHistory> priceRepository,
        IRepository<DealClick> clickRepository,
        IRepository<DealLocale> localeRepository)
    {
        _dealRepository = dealRepository;
        _priceRepository = priceRepository;
        _clickRepository = clickRepository;
        _localeRepository = localeRepository;
    }

    public virtual async Task<Deal?> GetDealByIdAsync(int id) =>
        id <= 0 ? null : await _dealRepository.GetByIdAsync(id);

    public virtual async Task<Deal?> GetDealBySeNameAsync(string seName)
    {
        if (string.IsNullOrWhiteSpace(seName))
            return null;

        seName = seName.Trim().ToLowerInvariant();
        return await _dealRepository.Table
            .Where(d => d.SeName == seName)
            .OrderBy(d => d.Id)
            .FirstOrDefaultAsync();
    }

    public virtual async Task<string> EnsureSeNameAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        if (!string.IsNullOrWhiteSpace(deal.SeName))
            return deal.SeName;

        //"{yyyy-MM-dd}-{platform}-{product-name}", made unique with a -2 / -3 / … suffix
        var baseSlug = DealFormatter.BuildDealSlug(deal);
        var slug = baseSlug;
        for (var i = 2; await SlugInUseAsync(slug, deal.Id); i++)
        {
            slug = $"{baseSlug}-{i}";
            if (slug.Length > 400)
                slug = slug[..400].Trim('-');
        }

        deal.SeName = slug;
        if (deal.Id > 0)
            await _dealRepository.UpdateAsync(deal);

        return slug;
    }

    protected virtual async Task<bool> SlugInUseAsync(string slug, int dealId) =>
        await _dealRepository.Table.AnyAsync(d => d.SeName == slug && d.Id != dealId);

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
        var deals = await query
            .OrderByDescending(d => d.CreatedOnUtc)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();

        await EnsureSeNamesAsync(deals);
        return deals;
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
        {
            var top = await ordered.Take(count).ToListAsync();
            await EnsureSeNamesAsync(top);
            return top;
        }

        var all = await ordered.ToListAsync();
        await EnsureSeNamesAsync(all);
        return all;
    }

    /// <summary>Generates and persists the SEO slug for legacy rows that predate the SeName column.</summary>
    protected virtual async Task EnsureSeNamesAsync(IList<Deal> deals)
    {
        foreach (var deal in deals.Where(d => string.IsNullOrWhiteSpace(d.SeName)))
            await EnsureSeNameAsync(deal);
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
        deal.SeName = string.Empty;
        await _dealRepository.InsertAsync(deal);

        //the id is needed for the uniqueness check, so the slug is generated right after the insert
        await EnsureSeNameAsync(deal);
    }

    public virtual async Task UpdateDealAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);
        deal.StartDate = DealFormatter.Unspecified(deal.StartDate);
        deal.ExpireDate = DealFormatter.Unspecified(deal.ExpireDate);

        //the slug is generated once and then kept stable so indexed URLs never break
        if (string.IsNullOrWhiteSpace(deal.SeName))
            deal.SeName = await BuildUniqueSlugAsync(deal);

        await _dealRepository.UpdateAsync(deal);
    }

    protected virtual async Task<string> BuildUniqueSlugAsync(Deal deal)
    {
        var baseSlug = DealFormatter.BuildDealSlug(deal);
        var slug = baseSlug;
        for (var i = 2; await SlugInUseAsync(slug, deal.Id); i++)
        {
            slug = $"{baseSlug}-{i}";
            if (slug.Length > 400)
                slug = slug[..400].Trim('-');
        }
        return slug;
    }

    public virtual async Task DeleteDealAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        var clicks = await _clickRepository.Table.Where(c => c.DealId == deal.Id).ToListAsync();
        await _clickRepository.DeleteAsync(clicks);

        var prices = await _priceRepository.Table.Where(p => p.DealId == deal.Id).ToListAsync();
        await _priceRepository.DeleteAsync(prices);

        var locales = await _localeRepository.Table.Where(l => l.DealId == deal.Id).ToListAsync();
        await _localeRepository.DeleteAsync(locales);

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

    public virtual async Task<Deal?> GetDealBySourceAsync(string sourceSite, int sourceDealId)
    {
        if (string.IsNullOrWhiteSpace(sourceSite) || sourceDealId <= 0)
            return null;

        sourceSite = sourceSite.Trim().ToLowerInvariant();
        return await _dealRepository.Table
            .Where(d => d.SourceSite == sourceSite && d.SourceDealId == sourceDealId)
            .OrderBy(d => d.Id)
            .FirstOrDefaultAsync();
    }

    public virtual async Task<IList<DealLocale>> GetDealLocalesAsync(int dealId) =>
        dealId <= 0
            ? new List<DealLocale>()
            : await _localeRepository.Table.Where(l => l.DealId == dealId).ToListAsync();

    public virtual async Task<IDictionary<int, IList<DealLocale>>> GetDealLocalesByDealIdsAsync(IList<int> dealIds)
    {
        dealIds = (dealIds ?? new List<int>()).Where(id => id > 0).Distinct().ToList();
        var result = dealIds.ToDictionary(id => id, _ => (IList<DealLocale>)new List<DealLocale>());
        if (dealIds.Count == 0)
            return result;

        var rows = await _localeRepository.Table.Where(l => dealIds.Contains(l.DealId)).ToListAsync();
        foreach (var row in rows)
            result[row.DealId].Add(row);
        return result;
    }

    public virtual async Task SaveDealLocalesAsync(int dealId, IList<DealLocale> locales)
    {
        ArgumentNullException.ThrowIfNull(locales);

        var existing = await _localeRepository.Table.Where(l => l.DealId == dealId).ToListAsync();
        await _localeRepository.DeleteAsync(existing);

        var rows = locales
            .Where(l => l.LanguageId > 0
                && (!string.IsNullOrWhiteSpace(l.ProductName) || !string.IsNullOrWhiteSpace(l.Description) || !string.IsNullOrWhiteSpace(l.BuyButtonText)))
            .Select(l => new DealLocale
            {
                DealId = dealId,
                LanguageId = l.LanguageId,
                ProductName = (l.ProductName ?? string.Empty).Trim(),
                Description = (l.Description ?? string.Empty).Trim(),
                BuyButtonText = (l.BuyButtonText ?? string.Empty).Trim()
            })
            .ToList();
        if (rows.Count > 0)
            await _localeRepository.InsertAsync(rows);
    }

    public virtual async Task<IList<string>> GetDistinctCategoryNamesAsync() =>
        (await _dealRepository.Table
            .Select(d => d.CategoryName)
            .Distinct()
            .ToListAsync())
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => n.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
}
