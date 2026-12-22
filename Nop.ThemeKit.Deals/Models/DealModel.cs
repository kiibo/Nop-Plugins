using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>Admin add / edit form of the "Deal Collector" module.</summary>
public class DealModel
{
    public int Id { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Asin")]
    public string? Asin { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.ProductName")]
    public string? ProductName { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.ImageUrl")]
    public string? ImageUrl { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Description")]
    public string? Description { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Category")]
    public int CategoryId { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.AmazonUrl")]
    public string? AmazonUrl { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.AffiliateUrl")]
    public string? AffiliateUrl { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.DiscountType")]
    public int DiscountType { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.DiscountPercent")]
    public decimal DiscountPercent { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.CouponCode")]
    public string? CouponCode { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Source")]
    public string? Source { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Status")]
    public int Status { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.StartDate")]
    public DateTime? StartDate { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.ExpireDate")]
    public DateTime? ExpireDate { get; set; }

    public DateTime? CreatedOnUtc { get; set; }

    public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> DiscountTypes { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();
}
