using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Nop.Core.Domain.Blogs;
using Nop.Core.Events;
using Nop.Core.Http;
using Nop.Services.Configuration;
using Nop.Services.Events;
using Nop.Services.Helpers;
using Nop.Services.Seo;
using Nop.Web.Framework.Events;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.BlogPaths.Infrastructure;

/// <summary>
/// The heart of the plugin — two official nopCommerce routing hooks, no core changes:
/// <para>
/// 1) <see cref="RouteUrlEvent"/>: every generated blog post URL (list pages, widgets,
///    RSS, canonical tags, sitemap) is rewritten to <c>/{prefix}/{slug}</c>.
/// </para>
/// 2) <see cref="GenericRoutingEvent"/>: when a slug resolves to a blog post,
///    requests under <c>/{prefix}/{slug}</c> are dispatched to the native blog post page,
///    while legacy flat URLs <c>/{slug}</c> are permanently redirected (301) to the new
///    location so search engines transfer their rankings.
/// </para>
/// Consumers are discovered and registered automatically.
/// </summary>
public class BlogPathsRoutingConsumer : IConsumer<RouteUrlEvent>, IConsumer<GenericRoutingEvent>, IConsumer<PageRenderingEvent>
{
    /// <summary>Request item key carrying the canonical path of the current blog post page.</summary>
    protected const string CanonicalItemKey = "ThemeKit.BlogPaths.CanonicalPath";

    protected readonly ISettingService _settingService;
    protected readonly IUrlRecordService _urlRecordService;
    protected readonly IWebHelper _webHelper;
    protected readonly IHttpContextAccessor _httpContextAccessor;

    public BlogPathsRoutingConsumer(ISettingService settingService,
        IUrlRecordService urlRecordService,
        IWebHelper webHelper,
        IHttpContextAccessor httpContextAccessor)
    {
        _settingService = settingService;
        _urlRecordService = urlRecordService;
        _webHelper = webHelper;
        _httpContextAccessor = httpContextAccessor;
    }

    #region URL generation

    /// <summary>Generates /{prefix}/{slug} URLs for blog posts.</summary>
    public async Task HandleEventAsync(RouteUrlEvent eventMessage)
    {
        if (eventMessage.EntityType != typeof(BlogPost))
            return;

        var settings = await _settingService.LoadSettingAsync<BlogPathsSettings>();
        if (!settings.Enabled)
            return;

        if (!eventMessage.Values.TryGetValue(NopRoutingDefaults.RouteValue.SeName, out var seNameValue)
            || string.IsNullOrWhiteSpace(seNameValue?.ToString()))
        {
            return;
        }

        var path = BuildPath(GetPrefix(settings), seNameValue.ToString()!.Trim());
        if (!string.IsNullOrEmpty(eventMessage.Fragment))
            path = $"{path}#{eventMessage.Fragment}";

        eventMessage.Url = !string.IsNullOrEmpty(eventMessage.Protocol) && !string.IsNullOrEmpty(eventMessage.Host)
            ? $"{eventMessage.Protocol}://{eventMessage.Host}{path}"
            : path;
        eventMessage.StopProcessing = true;
    }

    #endregion

    #region Inbound routing

    /// <summary>Dispatches /{prefix}/{slug} to the blog post page and 301s legacy flat URLs.</summary>
    public async Task HandleEventAsync(GenericRoutingEvent eventMessage)
    {
        var urlRecord = eventMessage.UrlRecord;
        if (!urlRecord.EntityName.Equals(nameof(BlogPost), StringComparison.OrdinalIgnoreCase))
            return;

        var settings = await _settingService.LoadSettingAsync<BlogPathsSettings>();
        if (!settings.Enabled)
            return;

        var prefix = GetPrefix(settings);
        var slug = (urlRecord.Slug ?? string.Empty).Trim();
        var path = (eventMessage.HttpContext.Request.Path.Value ?? string.Empty).TrimEnd('/');
        if (string.IsNullOrEmpty(path))
            path = "/";

        var newStylePath = $"/{prefix}/{slug}";
        if (path.Equals(newStylePath, StringComparison.OrdinalIgnoreCase))
        {
            //the new URL — render the native blog post page (keep the /blog/... address)
            if (!urlRecord.IsActive)
            {
                //old slug of a renamed post → 301 to the current slug
                var activeSlug = await _urlRecordService.GetActiveSlugAsync(urlRecord.EntityId, urlRecord.EntityName, urlRecord.LanguageId);
                if (string.IsNullOrEmpty(activeSlug))
                    return;

                InternalRedirect(eventMessage, $"/{prefix}/{activeSlug}");
                eventMessage.StopProcessing = true;
                return;
            }

            eventMessage.HttpContext.Items[CanonicalItemKey] = newStylePath;
            eventMessage.RouteValues[NopRoutingDefaults.RouteValue.Controller] = "Blog";
            eventMessage.RouteValues[NopRoutingDefaults.RouteValue.Action] = "BlogPost";
            eventMessage.RouteValues[NopRoutingDefaults.RouteValue.SeName] = slug;
            eventMessage.RouteValues[NopRoutingDefaults.RouteValue.BlogPostId] = urlRecord.EntityId;
            eventMessage.StopProcessing = true;
            return;
        }

        if (path.Equals($"/{slug}", StringComparison.OrdinalIgnoreCase))
        {
            var targetSlug = urlRecord.IsActive
                ? slug
                : await _urlRecordService.GetActiveSlugAsync(urlRecord.EntityId, urlRecord.EntityName, urlRecord.LanguageId);

            if (string.IsNullOrEmpty(targetSlug))
                targetSlug = slug;

            //canonical always points at the /{prefix}/{slug} location
            eventMessage.HttpContext.Items[CanonicalItemKey] = $"/{prefix}/{targetSlug}";

            if (!settings.RedirectOldUrls)
                return; //legacy URL keeps rendering — the canonical tag consolidates it

            //legacy flat URL — consolidate everything under /{prefix}/{slug}
            InternalRedirect(eventMessage, $"/{prefix}/{targetSlug}");
            eventMessage.StopProcessing = true;
        }
    }

    /// <summary>
    /// nop core does not render a canonical tag for blog posts — so the plugin emits one,
    /// pointing at /{prefix}/{slug} on both the new and the legacy addresses.
    /// </summary>
    public Task HandleEventAsync(PageRenderingEvent eventMessage)
    {
        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext == null
            || !httpContext.Items.TryGetValue(CanonicalItemKey, out var canonicalPath)
            || canonicalPath is not string path
            || path.Length == 0)
        {
            return Task.CompletedTask;
        }

        var url = $"{_webHelper.GetStoreLocation().TrimEnd('/')}{path}";
        eventMessage.Helper.AddCanonicalUrlParts(url);

        return Task.CompletedTask;
    }

    #endregion

    #region Utilities

    /// <summary>Internal redirect through nop's own Common/InternalRedirect action.</summary>
    protected virtual void InternalRedirect(GenericRoutingEvent eventMessage, string path)
    {
        var httpContext = eventMessage.HttpContext;
        eventMessage.RouteValues[NopRoutingDefaults.RouteValue.Controller] = "Common";
        eventMessage.RouteValues[NopRoutingDefaults.RouteValue.Action] = "InternalRedirect";
        eventMessage.RouteValues[NopRoutingDefaults.RouteValue.Url] =
            $"{httpContext.Request.PathBase}{path}{httpContext.Request.QueryString}";
        eventMessage.RouteValues[NopRoutingDefaults.RouteValue.PermanentRedirect] = true;
        httpContext.Items[NopHttpDefaults.GenericRouteInternalRedirect] = true;
    }

    protected virtual string BuildPath(string prefix, string slug) => $"/{prefix}/{slug}";

    /// <summary>Safe prefix: trimmed, lower-case, no slashes; falls back to "blog".</summary>
    protected virtual string GetPrefix(BlogPathsSettings settings)
    {
        var prefix = (settings.BlogPrefix ?? string.Empty).Trim().Trim('/').ToLowerInvariant();
        return prefix.Length == 0 ? BlogPathsDefaults.DefaultPrefix : prefix;
    }

    #endregion
}
