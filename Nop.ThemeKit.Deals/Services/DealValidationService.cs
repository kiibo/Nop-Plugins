using Nop.Core.Domain.Catalog;
using Nop.Data;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;
using Nop.Services.Configuration;

namespace Nop.Plugin.ThemeKit.Deals.Services;

public class DealValidationService : IDealValidationService
{
    protected readonly IRepository<Deal> _dealRepository;
    protected readonly IRepository<Product> _productRepository;
    protected readonly IDealService _dealService;
    protected readonly ISettingService _settingService;

    public DealValidationService(IRepository<Deal> dealRepository,
        IRepository<Product> productRepository,
        IDealService dealService,
        ISettingService settingService)
    {
        _dealRepository = dealRepository;
        _productRepository = productRepository;
        _dealService = dealService;
        _settingService = settingService;
    }

    public virtual async Task<IList<ValidationCheckModel>> ValidateAsync(Deal deal)
    {
        ArgumentNullException.ThrowIfNull(deal);

        var checks = new List<ValidationCheckModel>();

        //--- ASIN checks (ASIN is optional: only Amazon deals have one) ---
        var asin = (deal.Asin ?? string.Empty).Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(asin))
        {
            checks.Add(Check("ASIN", CheckSeverity.Passed,
                "No ASIN — fine for non-Amazon deals (Woot and other stores)."));
        }
        else if (!DealFormatter.IsValidAsin(asin))
        {
            checks.Add(Check("ASIN format", CheckSeverity.Warning,
                $"'{asin}' is not a valid ASIN (10 alphanumeric characters, e.g. B01N5G5RNX). The ASIN is optional — clear it or correct it for Amazon deals."));
        }
        else
        {
            checks.Add(Check("ASIN format", CheckSeverity.Passed, $"ASIN {asin} is well formed."));

            var dealStart = DealFormatter.Unspecified(deal.StartDate);
            var dealExpire = DealFormatter.Unspecified(deal.ExpireDate);
            var overlapping = await _dealRepository.Table.AnyAsync(d => d.Id != deal.Id
                && d.Asin == asin
                && d.Status == (int)DealStatus.Active
                && d.StartDate < dealExpire
                && d.ExpireDate > dealStart);

            checks.Add(overlapping
                ? Check("ASIN uniqueness", CheckSeverity.Warning,
                    "Another active deal with the same ASIN overlaps this validity window.")
                : Check("ASIN uniqueness", CheckSeverity.Passed, "No other active deal uses this ASIN."));
        }

        //--- purchase link check (one link: Amazon, Woot or any other store) ---
        var purchaseUrl = (deal.AffiliateUrl ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(purchaseUrl))
            purchaseUrl = (deal.AmazonUrl ?? string.Empty).Trim(); //legacy rows before the 5.03.2 migration

        if (string.IsNullOrEmpty(purchaseUrl))
        {
            checks.Add(Check("Purchase link", CheckSeverity.Error,
                "No purchase link is set — add the product / affiliate URL (Amazon, Woot or any store)."));
        }
        else if (!DealFormatter.IsValidUrl(purchaseUrl))
        {
            checks.Add(Check("Purchase link", CheckSeverity.Error, "The purchase link is not a valid http(s) URL."));
        }
        else
        {
            checks.Add(Check("Purchase link", CheckSeverity.Passed, "The purchase link is valid."));

            //ASIN consistency only applies to Amazon links
            if (!string.IsNullOrEmpty(asin)
                && Uri.TryCreate(purchaseUrl, UriKind.Absolute, out var linkUri)
                && linkUri.Host.Contains("amazon.", StringComparison.OrdinalIgnoreCase))
            {
                checks.Add(purchaseUrl.Contains(asin, StringComparison.OrdinalIgnoreCase)
                    ? Check("ASIN / URL match", CheckSeverity.Passed, "The Amazon URL points at the deal ASIN.")
                    : Check("ASIN / URL match", CheckSeverity.Warning,
                        "The Amazon URL does not contain the deal ASIN — double check the linked product."));
            }
        }

        //--- product matching / content ---
        checks.Add(string.IsNullOrWhiteSpace(deal.ProductName)
            ? Check("Product name", CheckSeverity.Error, "The deal has no product name.")
            : Check("Product name", CheckSeverity.Passed, "Product name is set."));

        checks.Add(string.IsNullOrWhiteSpace(deal.Description)
            ? Check("Description", CheckSeverity.Warning, "The deal has no description (the generated page will be thin).")
            : Check("Description", CheckSeverity.Passed, "Description is set."));

        checks.Add(deal.CategoryId > 0
            ? Check("Category", CheckSeverity.Passed, "The deal is assigned to a category.")
            : Check("Category", CheckSeverity.Warning, "No category assigned — the deal only shows in 'All deals'."));

        //--- deal (discount) verification ---
        var discountType = (DealDiscountType)deal.DiscountType;
        if (discountType == DealDiscountType.PercentOff)
        {
            checks.Add(deal.DiscountPercent > 0 && deal.DiscountPercent <= 100
                ? Check("Discount", CheckSeverity.Passed, $"{deal.DiscountPercent:0.##}% off.")
                : Check("Discount", CheckSeverity.Error,
                    "Percent off deals need a discount between 0 and 100 percent."));
        }
        else
        {
            checks.Add(deal.DiscountPercent < 0 || deal.DiscountPercent > 100
                ? Check("Discount", CheckSeverity.Error, "The discount percent must be between 0 and 100.")
                : Check("Discount", CheckSeverity.Passed, $"Discount type: {DealFormatter.DiscountTypeLabel(deal.DiscountType)}."));
        }

        if (discountType == DealDiscountType.CouponCode && string.IsNullOrWhiteSpace(deal.CouponCode))
            checks.Add(Check("Coupon code", CheckSeverity.Error, "Coupon deals need a coupon code."));
        else if (!string.IsNullOrWhiteSpace(deal.CouponCode))
            checks.Add(Check("Coupon code", CheckSeverity.Passed, $"Coupon code '{deal.CouponCode.Trim()}' is set."));

        //--- price verification history ---
        var latestPrice = await _dealService.GetLatestPriceAsync(deal.Id);
        checks.Add(latestPrice == null
            ? Check("Price verification", CheckSeverity.Warning,
                "No verified price recorded yet (use 'Verify price' with a matched store product).")
            : Check("Price verification", CheckSeverity.Passed,
                $"Price verified on {latestPrice.RecordedOnUtc:MMM d, yyyy} via {latestPrice.VerificationSource}."));

        //--- validity management ---
        if (deal.StartDate >= deal.ExpireDate)
        {
            checks.Add(Check("Validity window", CheckSeverity.Error, "The expire date must be after the start date."));
        }
        else
        {
            var now = DealFormatter.UtcNow;
            if (deal.ExpireDate < now)
                checks.Add(Check("Validity window", CheckSeverity.Error,
                    $"The deal expired on {deal.ExpireDate:MMM d, yyyy} — extend the expire date to publish it."));
            else if (deal.StartDate > now)
                checks.Add(Check("Validity window", CheckSeverity.Warning,
                    $"The deal starts on {deal.StartDate:MMM d, yyyy} and will go live automatically."));
            else
                checks.Add(Check("Validity window", CheckSeverity.Passed,
                    $"Valid from {deal.StartDate:MMM d, yyyy} to {deal.ExpireDate:MMM d, yyyy}."));
        }

        //--- source authorization ---
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();
        var authorized = (settings.AuthorizedSources ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();

        if (authorized.Count == 0)
        {
            checks.Add(Check("Source", CheckSeverity.Passed,
                $"Source '{DealFormatter.Sanitize(deal.Source, 100)}' (no restricted source list configured)."));
        }
        else if (string.IsNullOrWhiteSpace(deal.Source)
                 || !authorized.Contains(deal.Source.Trim(), StringComparer.OrdinalIgnoreCase))
        {
            checks.Add(Check("Source", CheckSeverity.Warning,
                $"Source '{DealFormatter.Sanitize(deal.Source, 100)}' is not in the authorized source list."));
        }
        else
        {
            checks.Add(Check("Source", CheckSeverity.Passed,
                $"Source '{deal.Source.Trim()}' is authorized."));
        }

        return checks;
    }

    public virtual async Task<IList<ProductMatchModel>> MatchProductsAsync(string? searchTerm, int count = 10)
    {
        searchTerm = (searchTerm ?? string.Empty).Trim();
        if (searchTerm.Length < 2 || count <= 0)
            return new List<ProductMatchModel>();

        var query = _productRepository.Table
            .Where(p => !p.Deleted && p.Published
                && (p.Name.Contains(searchTerm)
                    || p.Sku == searchTerm
                    || p.ManufacturerPartNumber == searchTerm));

        var products = await query
            .OrderBy(p => p.Name)
            .Take(count)
            .ToListAsync();

        return products.Select(p => new ProductMatchModel
        {
            ProductId = p.Id,
            ProductName = p.Name,
            Sku = p.Sku ?? string.Empty,
            Price = p.Price,
            OldPrice = p.OldPrice
        }).ToList();
    }

    public virtual async Task<DealPriceHistory> RecordProductPriceAsync(Deal deal, Product product)
    {
        ArgumentNullException.ThrowIfNull(deal);
        ArgumentNullException.ThrowIfNull(product);

        return await _dealService.AddPriceRecordAsync(deal.Id,
            product.Price,
            product.OldPrice > 0 ? product.OldPrice : product.Price,
            DealsDefaults.StoreProductVerificationSource);
    }

    protected static ValidationCheckModel Check(string name, CheckSeverity severity, string message) => new()
    {
        Name = name,
        Severity = severity,
        Message = message
    };
}
