namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>
/// Payload of the supplier / data source submission API (POST /deals-api/submit).
/// </summary>
public class DealSubmitModel
{
    /// <summary>Access token (alternative to the "X-Deals-Token" header).</summary>
    public string? Token { get; set; }

    public string? Asin { get; set; }
    public string? ProductName { get; set; }
    public string? Description { get; set; }

    /// <summary>Product image URL (optional).</summary>
    public string? ImageUrl { get; set; }
    public int CategoryId { get; set; }
    public string? AmazonUrl { get; set; }
    public string? AffiliateUrl { get; set; }

    /// <summary>Discount type: enum name ("PercentOff", "CouponCode", …) or number.</summary>
    public string? DiscountType { get; set; }

    public decimal DiscountPercent { get; set; }
    public string? CouponCode { get; set; }

    /// <summary>Submitting data source / supplier name (must be authorized).</summary>
    public string? Source { get; set; }

    public DateTime? StartDate { get; set; }
    public DateTime? ExpireDate { get; set; }
}

/// <summary>Response of the submission API.</summary>
public class DealSubmitResponseModel
{
    public bool Success { get; set; }
    public int DealId { get; set; }
    public string Message { get; set; } = string.Empty;
    public IList<string> Errors { get; set; } = new List<string>();
}

/// <summary>One exported deal of the site-to-site sync (GET /deals-api/export).</summary>
public class DealExportItemModel
{
    public int Id { get; set; }
    public string SeName { get; set; } = string.Empty;
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string AffiliateUrl { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public int DiscountType { get; set; }
    public decimal DiscountPercent { get; set; }
    public string CouponCode { get; set; } = string.Empty;
    public string BuyButtonText { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public IList<DealExportLocaleModel> Locales { get; set; } = new List<DealExportLocaleModel>();
}

/// <summary>Per-language content of an exported deal (languages are matched by culture on import).</summary>
public class DealExportLocaleModel
{
    public string LanguageCulture { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string BuyButtonText { get; set; } = string.Empty;
}

public class DealExportResponseModel
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public string Site { get; set; } = string.Empty;
    public IList<DealExportItemModel> Deals { get; set; } = new List<DealExportItemModel>();
}
