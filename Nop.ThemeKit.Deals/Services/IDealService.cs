using Nop.Plugin.ThemeKit.Deals.Domain;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Module 1 — Deal Collector: CRUD over deals, listing queries, price history and
/// the validity management (status transitions, expiry maintenance) used by the validator.
/// </summary>
public interface IDealService
{
    Task<Deal?> GetDealByIdAsync(int id);

    /// <summary>Gets a deal by its SEO slug (case-insensitive).</summary>
    Task<Deal?> GetDealBySeNameAsync(string seName);

    /// <summary>
    /// Returns the SEO slug of the deal ("{yyyy-MM-dd}-{platform}-{product-name}"), generating
    /// and persisting it first when it is still empty. Existing slugs are never changed.
    /// </summary>
    Task<string> EnsureSeNameAsync(Deal deal);

    Task<IList<Deal>> GetDealsByIdsAsync(IList<int> ids);

    /// <summary>Filtered / paged deal list for the admin collector (statusId -1 = all statuses).</summary>
    Task<IList<Deal>> SearchDealsAsync(string? search = null, int statusId = -1, int categoryId = 0,
        string? source = null, int pageIndex = 0, int pageSize = int.MaxValue);

    /// <summary>Count of <see cref="SearchDealsAsync"/> with the same filters.</summary>
    Task<int> CountDealsAsync(string? search = null, int statusId = -1, int categoryId = 0, string? source = null);

    /// <summary>
    /// Deals currently visible on the storefront (Active and inside the start/expire window),
    /// ordered by discount strength, then newest first.
    /// </summary>
    Task<IList<Deal>> GetVisibleDealsAsync(int count = 0, int categoryId = 0);

    /// <summary>Count of deals currently visible on the storefront (optionally per category).</summary>
    Task<int> CountVisibleDealsAsync(int categoryId = 0);

    Task InsertDealAsync(Deal deal);
    Task UpdateDealAsync(Deal deal);

    /// <summary>Deletes a deal together with its price history and click rows.</summary>
    Task DeleteDealAsync(Deal deal);

    Task SetStatusAsync(Deal deal, DealStatus status);

    /// <summary>Extends the expire date by the given days (validity management).</summary>
    Task ExtendDealAsync(Deal deal, int days);

    /// <summary>Marks a deal as expired immediately (validity management).</summary>
    Task ExpireNowAsync(Deal deal);

    /// <summary>Moves expired deals to the Expired status; returns how many rows changed.</summary>
    Task<int> RunValidityMaintenanceAsync();

    //price history
    Task<IList<DealPriceHistory>> GetPriceHistoryAsync(int dealId);
    Task<DealPriceHistory?> GetLatestPriceAsync(int dealId);
    Task<DealPriceHistory> AddPriceRecordAsync(int dealId, decimal price, decimal originalPrice, string verificationSource);

    //aggregates
    Task<int> GetCountByStatusAsync(DealStatus status);
    Task<int> GetTotalCountAsync();
    Task<IList<string>> GetDistinctSourcesAsync();

    /// <summary>Distinct non-empty free-form category names ("大类"), ordered.</summary>
    Task<IList<string>> GetDistinctCategoryNamesAsync();

    /// <summary>Finds a previously imported deal by its source site + source deal id (sync de-duplication).</summary>
    Task<Deal?> GetDealBySourceAsync(string sourceSite, int sourceDealId);

    //per-language deal content
    /// <summary>All locale rows of one deal.</summary>
    Task<IList<DealLocale>> GetDealLocalesAsync(int dealId);

    /// <summary>Locale rows of the given deals (batch), keyed by deal id.</summary>
    Task<IDictionary<int, IList<DealLocale>>> GetDealLocalesByDealIdsAsync(IList<int> dealIds);

    /// <summary>Replaces the locale rows of the deal with the given set.</summary>
    Task SaveDealLocalesAsync(int dealId, IList<DealLocale> locales);
}
