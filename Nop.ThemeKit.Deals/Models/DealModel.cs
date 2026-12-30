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

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.CategoryName")]
    public string? CategoryName { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.Price")]
    public decimal Price { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.OriginalPrice")]
    public decimal OriginalPrice { get; set; }

    [NopResourceDisplayName("Plugins.ThemeKit.Deals.Deal.BuyButtonText")]
    public string? BuyButtonText { get; set; }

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

    /// <summary>Existing free-form category names, suggested in the category input (datalist).</summary>
    public IList<string> CategorySuggestions { get; set; } = new List<string>();

    /// <summary>Per-language content of the deal (empty values fall back to the base values above).</summary>
    public IList<DealLocaleModel> Locales { get; set; } = new List<DealLocaleModel>();

    public IList<SelectListItem> DiscountTypes { get; set; } = new List<SelectListItem>();
    public IList<SelectListItem> Statuses { get; set; } = new List<SelectListItem>();
}

/// <summary>Localized deal content for one language (admin edit form).</summary>
public class DealLocaleModel
{
    public int LanguageId { get; set; }
    public string LanguageName { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? Description { get; set; }
    public string? BuyButtonText { get; set; }
}
