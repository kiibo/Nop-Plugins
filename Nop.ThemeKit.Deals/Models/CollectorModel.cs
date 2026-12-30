using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>One row of the "Deal Collector" list.</summary>
public class DealListItemModel
{
    public int Id { get; set; }
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string DiscountLabel { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public long PageViews { get; set; }
    public long PurchaseClicks { get; set; }
    public bool IsPublished { get; set; }
}

/// <summary>"Deal Collector" page: filterable, paged deal list.</summary>
public class CollectorModel
{
    public IList<DealListItemModel> Deals { get; set; } = new List<DealListItemModel>();

    public string? Search { get; set; }
    public int StatusId { get; set; }
    public string? CategoryName { get; set; }
    public string? Source { get; set; }

    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageIndex > 0;
    public bool HasNextPage => (PageIndex + 1) * PageSize < TotalCount;

    public IList<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    public IList<string> Sources { get; set; } = new List<string>();

    //submission API help box
    public bool ApiEnabled { get; set; }
    public bool ApiConfigured { get; set; }
}
