using System.Text.Json;
using Nop.Plugin.ThemeKit.Deals.Domain;
using Nop.Plugin.ThemeKit.Deals.Models;
using Nop.Services.Localization;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>Result of fetching the deal list of a remote site.</summary>
public class RemoteDealsResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public string? Site { get; set; }
    public IList<DealExportItemModel> Deals { get; set; } = new List<DealExportItemModel>();
}

/// <summary>Result of one import run.</summary>
public class DealImportResult
{
    public int Imported { get; set; }
    public int Updated { get; set; }
    public int Skipped { get; set; }
    public IList<string> Errors { get; set; } = new List<string>();
}

/// <summary>
/// Site-to-site deal sync: pulls the deal list of another store running this plugin
/// (GET {source}/deals-api/export with the source site's API token) and imports a
/// selected subset into this store. Imported deals remember their source
/// (SourceSite + SourceDealId), so re-imports are de-duplicated and can update instead
/// of duplicating. Per-language content is matched to the local languages by culture.
/// </summary>
public interface IDealSyncService
{
    Task<RemoteDealsResult> FetchRemoteDealsAsync(string sourceUrl, string token);
    Task<DealImportResult> ImportDealsAsync(string sourceSite, IList<DealExportItemModel> deals, bool publish, bool updateExisting);
}

public class DealSyncService : IDealSyncService
{
    protected readonly IHttpClientFactory _httpClientFactory;
    protected readonly IDealService _dealService;
    protected readonly ILanguageService _languageService;

    public DealSyncService(IHttpClientFactory httpClientFactory,
        IDealService dealService,
        ILanguageService languageService)
    {
        _httpClientFactory = httpClientFactory;
        _dealService = dealService;
        _languageService = languageService;
    }

    public virtual async Task<RemoteDealsResult> FetchRemoteDealsAsync(string sourceUrl, string token)
    {
        var result = new RemoteDealsResult();

        sourceUrl = (sourceUrl ?? string.Empty).Trim().TrimEnd('/');
        if (!Uri.TryCreate(sourceUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            result.Error = "Please enter a valid http(s) store URL, e.g. https://www.example.com";
            return result;
        }

        if (DealLinkScraper.IsPrivateHost(uri.Host))
        {
            result.Error = "This host is not allowed.";
            return result;
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            result.Error = "The API token of the source site is required.";
            return result;
        }

        try
        {
            var client = _httpClientFactory.CreateClient("tk-deals-scraper");
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{sourceUrl}/deals-api/export");
            request.Headers.TryAddWithoutValidation("X-Deals-Token", token.Trim());
            request.Headers.TryAddWithoutValidation("Accept", "application/json");

            using var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                result.Error = $"The source site responded with {(int)response.StatusCode}. "
                    + "Check that the ThemeKit.Deals plugin (5.04.0 or later) is installed and the API is enabled there with this token.";
                return result;
            }

            var parsed = JsonSerializer.Deserialize<DealExportResponseModel>(body,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (parsed == null || !parsed.Success)
            {
                result.Error = parsed?.Message ?? "The source site returned an unexpected response.";
                return result;
            }

            result.Success = true;
            result.Site = string.IsNullOrWhiteSpace(parsed.Site) ? uri.Host : parsed.Site;
            result.Deals = parsed.Deals ?? new List<DealExportItemModel>();
            return result;
        }
        catch (TaskCanceledException)
        {
            result.Error = "The request to the source site timed out.";
            return result;
        }
        catch (Exception ex)
        {
            result.Error = "Could not fetch the deals: " + ex.Message;
            return result;
        }
    }

    public virtual async Task<DealImportResult> ImportDealsAsync(string sourceSite, IList<DealExportItemModel> deals, bool publish, bool updateExisting)
    {
        var result = new DealImportResult();
        sourceSite = (sourceSite ?? string.Empty).Trim().ToLowerInvariant();
        if (deals == null || deals.Count == 0)
            return result;

        //local languages matched by culture (language ids differ between stores)
        var languagesByCulture = (await _languageService.GetAllLanguagesAsync(false))
            .Where(l => !string.IsNullOrWhiteSpace(l.LanguageCulture))
            .GroupBy(l => l.LanguageCulture!.Trim().ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.First().Id);

        foreach (var item in deals)
        {
            try
            {
                var existing = await _dealService.GetDealBySourceAsync(sourceSite, item.Id);
                if (existing != null && !updateExisting)
                {
                    result.Skipped++;
                    continue;
                }

                var deal = existing ?? new Deal();
                deal.Asin = DealFormatter.Sanitize(item.Asin, 16).ToUpperInvariant();
                deal.ProductName = DealFormatter.Sanitize(item.ProductName, 400);
                deal.ImageUrl = DealFormatter.SafeImageUrl(item.ImageUrl);
                deal.Description = DealFormatter.Sanitize(item.Description, 4000);
                deal.AffiliateUrl = DealFormatter.Sanitize(item.AffiliateUrl, 1000);
                deal.CategoryName = DealFormatter.Sanitize(item.CategoryName, 100);
                deal.Price = Math.Max(0, item.Price);
                deal.OriginalPrice = Math.Max(0, item.OriginalPrice);
                deal.DiscountType = item.DiscountType;
                deal.DiscountPercent = Math.Max(0, Math.Min(100, item.DiscountPercent));
                deal.CouponCode = DealFormatter.Sanitize(item.CouponCode, 100);
                deal.BuyButtonText = DealFormatter.Sanitize(item.BuyButtonText, 100);
                deal.Source = string.IsNullOrWhiteSpace(item.Source) ? sourceSite : DealFormatter.Sanitize(item.Source, 100);
                deal.SourceSite = sourceSite;
                deal.SourceDealId = item.Id;
                deal.StartDate = DealFormatter.Unspecified(item.StartDate);
                deal.ExpireDate = DealFormatter.Unspecified(item.ExpireDate);

                if (existing == null)
                {
                    deal.Status = publish ? (int)DealStatus.Active : (int)DealStatus.Pending;
                    await _dealService.InsertDealAsync(deal);
                    result.Imported++;
                }
                else
                {
                    if (publish)
                        deal.Status = (int)DealStatus.Active;
                    await _dealService.UpdateDealAsync(deal);
                    result.Updated++;
                }

                //per-language content, matched by culture
                if (item.Locales is { Count: > 0 })
                {
                    var rows = item.Locales
                        .Where(l => !string.IsNullOrWhiteSpace(l.LanguageCulture))
                        .Select(l => (l, culture: l.LanguageCulture.Trim().ToLowerInvariant()))
                        .Where(x => languagesByCulture.ContainsKey(x.culture))
                        .Select(x => new DealLocale
                        {
                            DealId = deal.Id,
                            LanguageId = languagesByCulture[x.culture],
                            ProductName = DealFormatter.Sanitize(x.l.ProductName, 400),
                            Description = DealFormatter.Sanitize(x.l.Description, 4000),
                            BuyButtonText = DealFormatter.Sanitize(x.l.BuyButtonText, 100)
                        })
                        .ToList();
                    await _dealService.SaveDealLocalesAsync(deal.Id, rows);
                }
            }
            catch (Exception ex)
            {
                result.Errors.Add($"{item.ProductName}: {ex.Message}");
            }
        }

        return result;
    }
}
