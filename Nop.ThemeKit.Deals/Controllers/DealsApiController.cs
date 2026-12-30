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

    public DealsApiController(ISettingService settingService,
        IDealService dealService)
    {
        _settingService = settingService;
        _dealService = dealService;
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
            Asin = model.Asin!.Trim().ToUpperInvariant(),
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

        if (string.IsNullOrWhiteSpace(model.Asin) || !DealFormatter.IsValidAsin(model.Asin))
            errors.Add("A valid ASIN (10 alphanumeric characters) is required.");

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
