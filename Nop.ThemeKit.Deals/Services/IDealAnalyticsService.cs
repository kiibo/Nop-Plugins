using Nop.Plugin.ThemeKit.Deals.Models;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Module 4 — Deal Analytics: records page visits and purchase link clicks
/// (TK_Deals_Click) and aggregates them (views, clicks, expired deal ratio).
/// </summary>
public interface IDealAnalyticsService
{
    /// <summary>Records one visit of a deal page (Campaign = "page-view").</summary>
    Task RecordPageViewAsync(int dealId, string? referrer);

    /// <summary>Records one purchase link click (Campaign = campaign parameter or "direct").</summary>
    Task RecordPurchaseClickAsync(int dealId, string? referrer, string? campaign);

    /// <summary>Page views per deal (admin collector list columns).</summary>
    Task<IDictionary<int, long>> GetPageViewsByDealAsync(IList<int> dealIds);

    /// <summary>Purchase link clicks per deal (admin collector list columns).</summary>
    Task<IDictionary<int, long>> GetPurchaseClicksByDealAsync(IList<int> dealIds);

    /// <summary>Full analytics model of the admin module.</summary>
    Task<DealAnalyticsModel> GetStatsAsync(int topCount = 10, int recentCount = 15, int dailyDays = 7);
}
