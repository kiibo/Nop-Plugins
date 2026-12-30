using Microsoft.AspNetCore.Http;
using Nop.Services.Configuration;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>
/// Visitor-country gate of the public deal module. The country is read from a request
/// header set by the CDN / proxy in front of the store (Cloudflare's CF-IPCountry by
/// default — present on every request when the site is proxied through Cloudflare).
/// </summary>
public interface IDealGeoService
{
    /// <summary>True when the current visitor may see the public deal widget and deal pages.</summary>
    Task<bool> IsVisitorAllowedAsync(HttpContext httpContext);
}

public class DealGeoService : IDealGeoService
{
    protected readonly ISettingService _settingService;

    public DealGeoService(ISettingService settingService)
    {
        _settingService = settingService;
    }

    public virtual async Task<bool> IsVisitorAllowedAsync(HttpContext httpContext)
    {
        var settings = await _settingService.LoadSettingAsync<DealsSettings>();

        //restriction off → worldwide
        if (!settings.GeoRestrictionEnabled)
            return true;

        //no allowed countries configured → worldwide (future "global" mode)
        var allowed = (settings.GeoAllowedCountries ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(c => c.Length == 2)
            .Select(c => c.ToUpperInvariant())
            .ToHashSet();
        if (allowed.Count == 0)
            return true;

        //country from the CDN header (e.g. CF-IPCountry: US / CA / CN)
        var headerName = string.IsNullOrWhiteSpace(settings.GeoCountryHeader) ? "CF-IPCountry" : settings.GeoCountryHeader.Trim();
        var country = httpContext?.Request?.Headers[headerName].ToString().Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(country) || country is "XX" or "T1")
            return settings.GeoAllowUnknown;

        return allowed.Contains(country);
    }
}
