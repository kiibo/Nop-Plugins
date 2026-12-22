using Microsoft.AspNetCore.Mvc.Rendering;

namespace Nop.Plugin.ThemeKit.Deals.Models;

/// <summary>Severity of a single validator check.</summary>
public enum CheckSeverity
{
    Passed = 0,
    Warning = 1,
    Error = 2
}

/// <summary>One line of the validator checklist.</summary>
public class ValidationCheckModel
{
    public string Name { get; set; } = string.Empty;
    public CheckSeverity Severity { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool Passed => Severity == CheckSeverity.Passed;
    public bool IsWarning => Severity == CheckSeverity.Warning;
    public bool IsError => Severity == CheckSeverity.Error;
}

/// <summary>A store product candidate found by the product matcher.</summary>
public class ProductMatchModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal OldPrice { get; set; }
}

/// <summary>One row of the price history table.</summary>
public class DealPriceHistoryModel
{
    public int Id { get; set; }
    public int DealId { get; set; }
    public decimal Price { get; set; }
    public decimal OriginalPrice { get; set; }
    public DateTime RecordedOnUtc { get; set; }
    public string VerificationSource { get; set; } = string.Empty;
}

/// <summary>"Deal Validator" page: queue + optional detail card of the selected deal.</summary>
public class ValidatorModel
{
    /// <summary>Deals waiting for validation (pending first, then active ones nearing expiry).</summary>
    public IList<ValidatorQueueItemModel> Queue { get; set; } = new List<ValidatorQueueItemModel>();

    /// <summary>Selected deal (checklist, product matching, price history, validity actions).</summary>
    public ValidatorDetailModel? Detail { get; set; }
}

public class ValidatorQueueItemModel
{
    public int Id { get; set; }
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public int ErrorCount { get; set; }
    public int WarningCount { get; set; }
    public bool CanPublish { get; set; }
}

public class ValidatorDetailModel
{
    public int Id { get; set; }
    public string Asin { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string AmazonUrl { get; set; } = string.Empty;
    public string AffiliateUrl { get; set; } = string.Empty;
    public string DiscountLabel { get; set; } = string.Empty;
    public string CouponCode { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public bool IsPublished { get; set; }

    /// <summary>Full checklist of the validator (ASIN, matching, verification, validity).</summary>
    public IList<ValidationCheckModel> Checks { get; set; } = new List<ValidationCheckModel>();

    /// <summary>Store products matched against the deal (product matching).</summary>
    public IList<ProductMatchModel> ProductMatches { get; set; } = new List<ProductMatchModel>();

    /// <summary>Product matching search term (prefilled with the product name / ASIN).</summary>
    public string? MatchSearch { get; set; }

    /// <summary>Price verification history of the deal.</summary>
    public IList<DealPriceHistoryModel> PriceHistory { get; set; } = new List<DealPriceHistoryModel>();

    public IList<SelectListItem> Categories { get; set; } = new List<SelectListItem>();
}
