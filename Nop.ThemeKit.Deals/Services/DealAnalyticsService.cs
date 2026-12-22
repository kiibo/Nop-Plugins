using Nop.Data;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;

namespace Nop.Plugin.ThemeKit.Deals.Services;

public class DealAnalyticsService : IDealAnalyticsService
{
    protected readonly IRepository<DealClick> _clickRepository;
    protected readonly IDealService _dealService;

    public DealAnalyticsService(IRepository<DealClick> clickRepository,
        IDealService dealService)
    {
        _clickRepository = clickRepository;
        _dealService = dealService;
    }

    public virtual async Task RecordPageViewAsync(int dealId, string? referrer)
    {
        if (dealId <= 0)
            return;

        await _clickRepository.InsertAsync(new DealClick
        {
            DealId = dealId,
            ClickedOnUtc = DealFormatter.UtcNow,
            Referrer = DealFormatter.Sanitize(referrer, 1000),
            Campaign = DealsDefaults.PageViewCampaign
        });
    }

    public virtual async Task RecordPurchaseClickAsync(int dealId, string? referrer, string? campaign)
    {
        if (dealId <= 0)
            return;

        campaign = DealFormatter.Sanitize(campaign, 200);
        await _clickRepository.InsertAsync(new DealClick
        {
            DealId = dealId,
            ClickedOnUtc = DealFormatter.UtcNow,
            Referrer = DealFormatter.Sanitize(referrer, 1000),
            Campaign = string.IsNullOrWhiteSpace(campaign) ? DealsDefaults.DirectCampaign : campaign
        });
    }

    public virtual async Task<IDictionary<int, long>> GetPageViewsByDealAsync(IList<int> dealIds) =>
        await GetCountsByDealAsync(dealIds, isPageView: true);

    public virtual async Task<IDictionary<int, long>> GetPurchaseClicksByDealAsync(IList<int> dealIds) =>
        await GetCountsByDealAsync(dealIds, isPageView: false);

    protected virtual async Task<IDictionary<int, long>> GetCountsByDealAsync(IList<int> dealIds, bool isPageView)
    {
        dealIds = (dealIds ?? new List<int>()).Where(id => id > 0).Distinct().ToList();
        if (dealIds.Count == 0)
            return new Dictionary<int, long>();

        var query = _clickRepository.Table.Where(c => dealIds.Contains(c.DealId));
        query = isPageView
            ? query.Where(c => c.Campaign == DealsDefaults.PageViewCampaign)
            : query.Where(c => c.Campaign != DealsDefaults.PageViewCampaign);

        var rows = await query
            .GroupBy(c => c.DealId)
            .Select(g => new { DealId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(r => r.DealId, r => (long)r.Count);
    }

    public virtual async Task<DealAnalyticsModel> GetStatsAsync(int topCount = 10, int recentCount = 15, int dailyDays = 7)
    {
        var total = await _dealService.GetTotalCountAsync();
        var active = await _dealService.GetCountByStatusAsync(DealStatus.Active);
        var pending = await _dealService.GetCountByStatusAsync(DealStatus.Pending);
        var rejected = await _dealService.GetCountByStatusAsync(DealStatus.Rejected);
        var expired = await _dealService.GetCountByStatusAsync(DealStatus.Expired);
        var disabled = await _dealService.GetCountByStatusAsync(DealStatus.Disabled);

        var totalViews = await _clickRepository.Table
            .CountAsync(c => c.Campaign == DealsDefaults.PageViewCampaign);
        var totalClicks = await _clickRepository.Table
            .CountAsync(c => c.Campaign != DealsDefaults.PageViewCampaign);

        //top deals by purchase clicks, then by views
        var perDeal = await _clickRepository.Table
            .GroupBy(c => c.DealId)
            .Select(g => new
            {
                DealId = g.Key,
                PageViews = g.Count(c => c.Campaign == DealsDefaults.PageViewCampaign),
                PurchaseClicks = g.Count(c => c.Campaign != DealsDefaults.PageViewCampaign)
            })
            .ToListAsync();

        var topRows = perDeal
            .OrderByDescending(r => r.PurchaseClicks)
            .ThenByDescending(r => r.PageViews)
            .Take(topCount > 0 ? topCount : 10)
            .ToList();

        var topDeals = await _dealService.GetDealsByIdsAsync(topRows.Select(r => r.DealId).ToList());
        var topModel = topRows.Select(r =>
        {
            var deal = topDeals.FirstOrDefault(d => d.Id == r.DealId);
            return new DealStatRowModel
            {
                DealId = r.DealId,
                ProductName = deal == null ? $"Deal #{r.DealId}" : DealFormatter.Sanitize(deal.ProductName, 400),
                PageViews = r.PageViews,
                PurchaseClicks = r.PurchaseClicks,
                ClickThroughRate = r.PageViews > 0 ? Math.Round(r.PurchaseClicks * 100m / r.PageViews, 1) : 0,
                IsPublished = deal != null && deal.Status == (int)DealStatus.Active
            };
        }).ToList();

        //campaign breakdown (page views are folded into their own row)
        var campaignRows = await _clickRepository.Table
            .GroupBy(c => c.Campaign)
            .Select(g => new { Campaign = g.Key, Count = g.Count() })
            .ToListAsync();

        var campaigns = campaignRows
            .Select(r => new CampaignStatModel
            {
                Campaign = string.IsNullOrWhiteSpace(r.Campaign) ? DealsDefaults.DirectCampaign : r.Campaign,
                Clicks = r.Count,
                IsPageView = r.Campaign == DealsDefaults.PageViewCampaign
            })
            .OrderByDescending(c => c.Clicks)
            .ToList();

        //daily traffic
        var today = DealFormatter.UtcNow.Date;
        var since = today.AddDays(-(Math.Max(1, dailyDays) - 1));
        var dailyRows = await _clickRepository.Table
            .Where(c => c.ClickedOnUtc >= since)
            .GroupBy(c => c.ClickedOnUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var viewRows = await _clickRepository.Table
            .Where(c => c.ClickedOnUtc >= since && c.Campaign == DealsDefaults.PageViewCampaign)
            .GroupBy(c => c.ClickedOnUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync();

        var daily = new List<DailyStatModel>();
        for (var day = since; day <= today; day = day.AddDays(1))
        {
            var views = viewRows.FirstOrDefault(r => r.Date == day)?.Count ?? 0;
            var clicks = dailyRows.FirstOrDefault(r => r.Date == day)?.Count ?? 0;
            daily.Add(new DailyStatModel
            {
                Date = day,
                PageViews = views,
                PurchaseClicks = Math.Max(0, clicks - views)
            });
        }

        //recent activity
        var recentRows = await _clickRepository.Table
            .OrderByDescending(c => c.ClickedOnUtc)
            .Take(recentCount > 0 ? recentCount : 15)
            .ToListAsync();

        var recentDeals = await _dealService.GetDealsByIdsAsync(recentRows.Select(c => c.DealId).ToList());
        var recent = recentRows.Select(c => new ClickRowModel
        {
            DealId = c.DealId,
            ProductName = recentDeals.FirstOrDefault(d => d.Id == c.DealId)?.ProductName is string name
                ? DealFormatter.Sanitize(name, 400)
                : $"Deal #{c.DealId}",
            ClickedOnUtc = c.ClickedOnUtc,
            Referrer = c.Referrer,
            Campaign = c.Campaign,
            IsPageView = c.Campaign == DealsDefaults.PageViewCampaign
        }).ToList();

        return new DealAnalyticsModel
        {
            TotalDeals = total,
            PublishedDeals = active,
            PendingDeals = pending,
            RejectedDeals = rejected,
            ExpiredDeals = expired + disabled,
            ExpiredRatio = total > 0 ? Math.Round((expired + disabled) * 100m / total, 1) : 0,
            TotalPageViews = totalViews,
            TotalPurchaseClicks = totalClicks,
            ClickThroughRate = totalViews > 0 ? Math.Round(totalClicks * 100m / totalViews, 1) : 0,
            TopDeals = topModel,
            Campaigns = campaigns,
            Daily = daily,
            RecentClicks = recent
        };
    }
}
