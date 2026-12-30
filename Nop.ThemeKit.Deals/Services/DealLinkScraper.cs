using System.Net;
using System.Text.RegularExpressions;

namespace Nop.Plugin.ThemeKit.Deals.Services;

/// <summary>Result of scraping product information from a link.</summary>
public class DealScrapeResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public string? FinalUrl { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}

/// <summary>
/// Fetches a product page and extracts title / description / image from the Open Graph
/// and meta tags. Follows redirects (so short links and affiliate deep links resolve to
/// the final merchant page). Pages protected by bot protection (Cloudflare challenges,
/// Amazon robot checks) cannot be scraped — the result carries a clear error instead.
/// </summary>
public interface IDealLinkScraper
{
    Task<DealScrapeResult> ScrapeAsync(string url);
}

public partial class DealLinkScraper : IDealLinkScraper
{
    protected readonly IHttpClientFactory _httpClientFactory;

    public DealLinkScraper(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [GeneratedRegex(@"<meta[^>]*>", RegexOptions.IgnoreCase)]
    private static partial Regex MetaTagRegex();

    [GeneratedRegex(@"<title[^>]*>(.*?)</title>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex TitleTagRegex();

    public virtual async Task<DealScrapeResult> ScrapeAsync(string url)
    {
        var result = new DealScrapeResult();

        url = (url ?? string.Empty).Trim();
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            result.Error = "Please enter a valid http(s) link.";
            return result;
        }

        //basic SSRF guard: no loopback / private network targets
        if (IsPrivateHost(uri.Host))
        {
            result.Error = "This host is not allowed.";
            return result;
        }

        string html;
        string finalUrl;
        try
        {
            var client = _httpClientFactory.CreateClient("tk-deals-scraper");
            using var request = new HttpRequestMessage(HttpMethod.Get, uri);
            request.Headers.TryAddWithoutValidation("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
            request.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml");
            request.Headers.TryAddWithoutValidation("Accept-Language", "en-US,en;q=0.9");

            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            finalUrl = response.RequestMessage?.RequestUri?.ToString() ?? url;
            result.FinalUrl = finalUrl;

            if (!response.IsSuccessStatusCode)
            {
                result.Error = $"The page responded with {(int)response.StatusCode} {response.ReasonPhrase}. "
                    + "Sites with bot protection (Mavely, Amazon, Cloudflare challenges) often block automated fetching — please fill in the fields manually.";
                return result;
            }

            //read at most 512 KB — the meta tags live in the <head>
            await using var stream = await response.Content.ReadAsStreamAsync();
            var buffer = new byte[512 * 1024];
            var read = 0;
            while (read < buffer.Length)
            {
                var n = await stream.ReadAsync(buffer.AsMemory(read, buffer.Length - read));
                if (n == 0) break;
                read += n;
            }
            html = System.Text.Encoding.UTF8.GetString(buffer, 0, read);
        }
        catch (TaskCanceledException)
        {
            result.Error = "The request timed out.";
            return result;
        }
        catch (Exception ex)
        {
            result.Error = "Could not fetch the page: " + ex.Message;
            return result;
        }

        //a bot-challenge page is a "successful" response without product data
        if (html.Contains("Attention Required") || html.Contains("Sorry, you have been blocked")
            || html.Contains("cf-challenge") || html.Contains("captcha"))
        {
            result.Error = "The page is protected by a bot challenge (Cloudflare / captcha) and cannot be scraped — please fill in the fields manually.";
            return result;
        }

        var head = html;
        var headEnd = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        if (headEnd > 0)
            head = html[..headEnd];

        string? Meta(params string[] names)
        {
            foreach (Match tag in MetaTagRegex().Matches(head))
            {
                var t = tag.Value;
                var nameAttr = AttrValue(t, "property") ?? AttrValue(t, "name");
                var content = AttrValue(t, "content");
                if (nameAttr == null || content == null) continue;
                foreach (var n in names)
                {
                    if (string.Equals(nameAttr.Trim(), n, StringComparison.OrdinalIgnoreCase))
                        return WebUtility.HtmlDecode(content).Trim();
                }
            }
            return null;
        }

        result.Title = Meta("og:title", "twitter:title");
        if (string.IsNullOrWhiteSpace(result.Title))
        {
            var m = TitleTagRegex().Match(head);
            if (m.Success) result.Title = WebUtility.HtmlDecode(m.Groups[1].Value).Trim();
        }

        result.Description = Meta("og:description", "twitter:description", "description");
        result.ImageUrl = Meta("og:image", "og:image:url", "twitter:image", "twitter:image:src");

        //resolve a relative image url against the final page
        if (!string.IsNullOrWhiteSpace(result.ImageUrl) && !result.ImageUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase)
            && Uri.TryCreate(result.FinalUrl, UriKind.Absolute, out var baseUri)
            && Uri.TryCreate(baseUri, result.ImageUrl, out var absImage))
        {
            result.ImageUrl = absImage.ToString();
        }

        if (string.IsNullOrWhiteSpace(result.Title) && string.IsNullOrWhiteSpace(result.ImageUrl))
        {
            result.Error = "No product information (title / image) was found on the page — please fill in the fields manually.";
            return result;
        }

        result.Success = true;
        return result;
    }

    protected static string? AttrValue(string tag, string attr)
    {
        var m = Regex.Match(tag, attr + "\\s*=\\s*(\"|')(.*?)\\1", RegexOptions.IgnoreCase);
        return m.Success ? m.Groups[2].Value : null;
    }

    protected static bool IsPrivateHost(string host)
    {
        host = host.ToLowerInvariant();
        if (host is "localhost" or "::1" or "[::1]" || host.EndsWith(".local") || host.EndsWith(".internal"))
            return true;

        return IPAddress.TryParse(host, out var ip) && IsPrivateIp(ip);
    }

    protected static bool IsPrivateIp(IPAddress ip)
    {
        if (IPAddress.IsLoopback(ip)) return true;
        var b = ip.GetAddressBytes();
        if (b.Length == 4)
        {
            return b[0] == 10
                || (b[0] == 192 && b[1] == 168)
                || (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
                || (b[0] == 169 && b[1] == 254)
                || b[0] == 127;
        }
        return ip.IsIPv6LinkLocal || ip.IsIPv6SiteLocal;
    }
}
