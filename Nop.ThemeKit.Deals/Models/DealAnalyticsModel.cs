namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>"Deal Analytics" page.</summary>
public class DealAnalyticsModel
{
    //deal lifecycle
    public int TotalDeals { get; set; }
    public int PublishedDeals { get; set; }
    public int PendingDeals { get; set; }
    public int RejectedDeals { get; set; }
    public int ExpiredDeals { get; set; }

    /// <summary>Share of expired deals in percent (expired / total).</summary>
    public decimal ExpiredRatio { get; set; }

    //traffic
    public long TotalPageViews { get; set; }
    public long TotalPurchaseClicks { get; set; }

    /// <summary>Purchase clicks per page view in percent.</summary>
    public decimal ClickThroughRate { get; set; }

    public IList<DealStatRowModel> TopDeals { get; set; } = new List<DealStatRowModel>();
    public IList<CampaignStatModel> Campaigns { get; set; } = new List<CampaignStatModel>();
    public IList<DailyStatModel> Daily { get; set; } = new List<DailyStatModel>();
    public IList<ClickRowModel> RecentClicks { get; set; } = new List<ClickRowModel>();
}

public class DealStatRowModel
{
    public int DealId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public long PageViews { get; set; }
    public long PurchaseClicks { get; set; }
    public decimal ClickThroughRate { get; set; }
    public bool IsPublished { get; set; }
}

public class CampaignStatModel
{
    public string Campaign { get; set; } = string.Empty;
    public long Clicks { get; set; }
    public bool IsPageView { get; set; }
}

public class DailyStatModel
{
    public DateTime Date { get; set; }
    public long PageViews { get; set; }
    public long PurchaseClicks { get; set; }
}

public class ClickRowModel
{
    public int DealId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime ClickedOnUtc { get; set; }
    public string Referrer { get; set; } = string.Empty;
    public string Campaign { get; set; } = string.Empty;
    public bool IsPageView { get; set; }
}
