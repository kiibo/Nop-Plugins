using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Module 3 — Deal Publisher: auto-generates the English deal pages (listing, category,
/// detail, widget) including their SEO metadata and category grouping.
/// </summary>
public interface IDealPublisherService
{
    /// <summary>Auto-generated English SEO metadata (title / description / keywords) for one deal.</summary>
    Task<DealSeoModel> BuildSeoAsync(Deal deal);

    /// <summary>Home page widget model (heading + top deals).</summary>
    Task<DealsWidgetModel> BuildWidgetModelAsync(string heading, string subHeading, int count);

    /// <summary>Public listing page model (/deals, /deals/category/{id}) with paging and category nav.</summary>
    Task<DealsPageModel> BuildDealsPageModelAsync(int categoryId, string? search, int pageIndex, int pageSize, string? categoryName = null);

    /// <summary>Public detail page model (/deal/{id}); null when the deal is not visible (unless includeHidden).</summary>
    Task<DealDetailsModel?> BuildDealDetailsModelAsync(int dealId, bool includeHidden = false);

    /// <summary>Admin publisher module model: generated pages + SEO preview per deal.</summary>
    Task<PublisherModel> BuildPublisherModelAsync(int categoryId, int statusId);

    /// <summary>Publishes a deal on the storefront (status Active).</summary>
    Task PublishAsync(Deal deal);

    /// <summary>Unpublishes a deal (status Disabled).</summary>
    Task UnpublishAsync(Deal deal);

    //generated page URLs
    string GetListUrl();
    string GetCategoryUrl(int categoryId);

    /// <summary>SEO URL of the deal page: /deal/{yyyy-MM-dd}-{platform}-{product-name}.</summary>
    string GetDealUrl(Deal deal);

    string GetBuyUrl(int dealId, string? campaign = null);
}
