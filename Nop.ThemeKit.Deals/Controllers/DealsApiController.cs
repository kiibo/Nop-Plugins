using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;
using Nop.Plugin.ThemeKit.Deals.Services;
using Nop.Services.Configuration;
using Nop.Web.Framework.Controllers;

namespace Nop.Plugin.ThemeKit.Deals.Controllers;

/// <summary>
/// Submission API for authorized data sources and suppliers:
/// <c>POST /deals-api/submit</c> (JSON) with the access token in the
/// <c>X-Deals-Token</c> header (or the "token" field of the payload).
/// Submitted deals land in the Deal Collector as "Pending" and go through the validator.
/// </summary>
public class DealsApiController : BasePluginController
{
    protected readonly ISettingService _settingService;
    protected readonly IDealService _dealService;
    protected readonly Nop.Services.Localization.ILanguageService _languageService;
    protected readonly Nop.Services.Helpers.IWebHelper _webHelper;

    public DealsApiController(ISettingService settingService,
        IDealService dealService,
        Nop.Services.Localization.ILanguageService languageService,
        Nop.Services.Helpers.IWebHelper webHelper)
    {
        _settingService = settingService;
        _dealService = dealService;
        _languageService = languageService;
        _webHelper = webHelper;
    }

    /// <summary>
    /// Export API for the site-to-site deal sync: <c>GET /deals-api/export</c> with the access
    /// token in the <c>X-Deals-Token</c> header (or the "token" query parameter). Returns the
    /// deals of this site (with their per-language content) as JSON, so another store running
    /// this plugin can pull and selectively import them from its admin area.
    /// </summary>
    [HttpGet]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Export([FromHeader(Name = "X-Deals-Token")] string? token,
        [FromQuery] string? token2, [FromQuery] string? category, [FromQuery] bool includeExpired = false)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        if (!settings.ApiEnabled || string.IsNullOrWhiteSpace(settings.ApiToken))
            return StatusCode(StatusCodes.Status403Forbidden, Error("The deals API is not enabled."));

        var providedToken = !string.IsNullOrWhiteSpace(token) ? token : token2;
        if (!TokenMatches(providedToken, settings.ApiToken))
            return StatusCode(StatusCodes.Status401Unauthorized, Error("Invalid API token."));

        var deals = await _dealService.SearchDealsAsync(null, -1, 0, null, 0, int.MaxValue);
        if (!string.IsNullOrWhiteSpace(category))
            deals = deals.Where(d => string.Equals((d.CategoryName ?? string.Empty).Trim(), category.Trim(), StringComparison.OrdinalIgnoreCase)).ToList();
        if (!includeExpired)
            deals = deals.Where(d => (DealStatus)d.Status is DealStatus.Active or DealStatus.Pending && d.ExpireDate >= DateTime.UtcNow).ToList();

        var languages = (await _languageService.GetAllLanguagesAsync(false)).ToDictionary(l => l.Id, l => l.LanguageCulture ?? string.Empty);
        var locales = await _dealService.GetDealLocalesByDealIdsAsync(deals.Select(d => d.Id).ToList());

        var response = new DealExportResponseModel
        {
            Success = true,
            Site = _webHelper.GetStoreLocation().TrimEnd('/'),
            Deals = deals.Select(d => new DealExportItemModel
            {
                Id = d.Id,
                SeName = d.SeName,
                Asin = d.Asin,
                ProductName = d.ProductName,
                Description = d.Description,
                ImageUrl = d.ImageUrl,
                AffiliateUrl = string.IsNullOrWhiteSpace(d.AffiliateUrl) ? d.AmazonUrl : d.AffiliateUrl,
                CategoryName = d.CategoryName,
                Price = d.Price,
                OriginalPrice = d.OriginalPrice,
                DiscountType = d.DiscountType,
                DiscountPercent = d.DiscountPercent,
                CouponCode = d.CouponCode,
                BuyButtonText = d.BuyButtonText,
                Source = d.Source,
                Status = ((DealStatus)d.Status).ToString(),
                StartDate = d.StartDate,
                ExpireDate = d.ExpireDate,
                CreatedOnUtc = d.CreatedOnUtc,
                Locales = (locales.TryGetValue(d.Id, out var rows) ? rows : new List<DealLocale>())
                    .Where(r => languages.ContainsKey(r.LanguageId))
                    .Select(r => new DealExportLocaleModel
                    {
                        LanguageCulture = languages[r.LanguageId],
                        ProductName = r.ProductName,
                        Description = r.Description,
                        BuyButtonText = r.BuyButtonText
                    }).ToList()
            }).ToList()
        };

        return Ok(response);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Submit([FromBody] DealSubmitModel? model,
        [FromHeader(Name = "X-Deals-Token")] string? token)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        if (!settings.ApiEnabled || string.IsNullOrWhiteSpace(settings.ApiToken))
            return StatusCode(StatusCodes.Status403Forbidden, Error("The submission API is not enabled."));

        var providedToken = !string.IsNullOrWhiteSpace(token) ? token : model?.Token;
        if (!TokenMatches(providedToken, settings.ApiToken))
            return StatusCode(StatusCodes.Status401Unauthorized, Error("Invalid API token."));

        if (model == null)
            return BadRequest(Error("No payload received."));

        var errors = ValidatePayload(model, settings);
        if (errors.Count > 0)
            return BadRequest(new DealSubmitResponseModel
            {
                Success = false,
                Message = "The deal was rejected by the submission validation.",
                Errors = errors
            });

        var deal = new Deal
        {
            Asin = (model.Asin ?? string.Empty).Trim().ToUpperInvariant(),
            ProductName = DealFormatter.Sanitize(model.ProductName, 400),
            ImageUrl = DealFormatter.SafeImageUrl(model.ImageUrl),
            Description = DealFormatter.Sanitize(model.Description, 4000),
            CategoryId = model.CategoryId > 0 ? model.CategoryId : 0,
            AmazonUrl = DealFormatter.Sanitize(model.AmazonUrl, 1000),
            //the purchase link is AffiliateUrl; AmazonUrl is accepted from old callers and folded in
            AffiliateUrl = DealFormatter.IsValidUrl(model.AffiliateUrl)
                ? DealFormatter.Sanitize(model.AffiliateUrl, 1000)
                : DealFormatter.Sanitize(model.AmazonUrl, 1000),
            DiscountType = ParseDiscountType(model.DiscountType),
            DiscountPercent = model.DiscountPercent,
            CouponCode = DealFormatter.Sanitize(model.CouponCode, 100),
            Source = DealFormatter.Sanitize(model.Source, 100),
            Status = (int)DealStatus.Pending,
            StartDate = model.StartDate?.ToUniversalTime() ?? DateTime.UtcNow,
            ExpireDate = (model.ExpireDate?.ToUniversalTime() ?? DateTime.UtcNow.AddDays(30)),
            CreatedOnUtc = DateTime.UtcNow
        };

        await _dealService.InsertDealAsync(deal);

        return Ok(new DealSubmitResponseModel
        {
            Success = true,
            DealId = deal.Id,
            Message = "Deal received. It is pending validation and will be published after approval."
        });
    }

    #region Validation

    protected virtual IList<string> ValidatePayload(DealSubmitModel model, DealsSettings settings)
    {
        var errors = new List<string>();

        //ASIN is optional (only Amazon deals have one) — but when provided it must be well formed
        if (!string.IsNullOrWhiteSpace(model.Asin) && !DealFormatter.IsValidAsin(model.Asin))
            errors.Add("Asin must be a valid ASIN (10 alphanumeric characters) when provided, or left empty for non-Amazon deals.");

        if (string.IsNullOrWhiteSpace(model.ProductName))
            errors.Add("ProductName is required.");

        if (!DealFormatter.IsValidUrl(model.AffiliateUrl) && !DealFormatter.IsValidUrl(model.AmazonUrl))
            errors.Add("A valid http(s) purchase URL (AffiliateUrl — Amazon, Woot or any store) is required.");

        if (!string.IsNullOrWhiteSpace(model.ImageUrl) && !DealFormatter.IsValidUrl(model.ImageUrl))
            errors.Add("ImageUrl must be a valid http(s) URL when provided.");

        if (model.DiscountPercent < 0 || model.DiscountPercent > 100)
            errors.Add("DiscountPercent must be between 0 and 100.");

        if (string.IsNullOrWhiteSpace(model.DiscountType)
            || (!int.TryParse(model.DiscountType, out _)
                && !Enum.TryParse<DealDiscountType>(model.DiscountType, true, out _)))
        {
            errors.Add("DiscountType must be one of: PercentOff, FixedAmount, CouponCode, BuyOneGetOne, FreeShipping, Other.");
        }

        if (Enum.TryParse<DealDiscountType>(model.DiscountType, true, out var type)
            && type == DealDiscountType.CouponCode
            && string.IsNullOrWhiteSpace(model.CouponCode))
        {
            errors.Add("CouponCode is required for coupon deals.");
        }

        if (model.StartDate.HasValue && model.ExpireDate.HasValue
            && model.StartDate.Value.ToUniversalTime() >= model.ExpireDate.Value.ToUniversalTime())
        {
            errors.Add("ExpireDate must be after StartDate.");
        }

        if (model.ExpireDate.HasValue && model.ExpireDate.Value.ToUniversalTime() < DateTime.UtcNow)
            errors.Add("ExpireDate must be in the future.");

        if (string.IsNullOrWhiteSpace(model.Source))
            errors.Add("Source (the submitting data source / supplier name) is required.");
        else
        {
            var authorized = (settings.AuthorizedSources ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList();

            if (authorized.Count > 0 && !authorized.Contains(model.Source.Trim(), StringComparer.OrdinalIgnoreCase))
                errors.Add($"Source '{DealFormatter.Sanitize(model.Source, 100)}' is not authorized.");
        }

        return errors;
    }

    /// <summary>Constant-time token comparison (SHA-256 of both sides).</summary>
    protected virtual bool TokenMatches(string? provided, string expected)
    {
        if (string.IsNullOrWhiteSpace(provided) || string.IsNullOrWhiteSpace(expected))
            return false;

        var providedHash = SHA256.HashData(Encoding.UTF8.GetBytes(provided.Trim()));
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected.Trim()));
        return CryptographicOperations.FixedTimeEquals(providedHash, expectedHash);
    }

    protected static int ParseDiscountType(string? value)
    {
        if (Enum.TryParse<DealDiscountType>(value, true, out var type))
            return (int)type;

        return int.TryParse(value, out var number) ? number : (int)DealDiscountType.Other;
    }

    protected static DealSubmitResponseModel Error(string message) => new()
    {
        Success = false,
        Message = message,
        Errors = new List<string> { message }
    };

    #endregion
}
