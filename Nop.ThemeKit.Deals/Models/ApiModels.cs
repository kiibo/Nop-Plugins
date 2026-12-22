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
