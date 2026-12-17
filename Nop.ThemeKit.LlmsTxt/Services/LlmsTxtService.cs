using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Nop.Core;
using Nop.Core.Caching;
using Nop.Core.Domain.Blogs;
using Nop.Core.Domain.Catalog;
using Nop.Core.Domain.Stores;
using Nop.Core.Domain.Topics;
using Nop.Core.Http;
using Nop.Services.Blogs;
using Nop.Services.Catalog;
using Nop.Services.Configuration;
using Nop.Services.Helpers;
using Nop.Services.Topics;
using Nop.Web.Framework.Mvc.Routing;

namespace Nop.Plugin.ThemeKit.LlmsTxt.Services;

/// <summary>
/// Builds /llms.txt and /llms-full.txt from the live store content (pages, categories,
/// brands, products, blog). Both documents are cached and rebuilt automatically:
/// on a TTL basis and immediately after content changes (see LlmsTxtCacheInvalidator).
/// </summary>
public class LlmsTxtService : ILlmsTxtService
{
    protected readonly IStaticCacheManager _cacheManager;
    protected readonly ISettingService _settingService;
    protected readonly IStoreContext _storeContext;
    protected readonly IWebHelper _webHelper;
    protected readonly INopUrlHelper _nopUrlHelper;
    protected readonly ICategoryService _categoryService;
    protected readonly IManufacturerService _manufacturerService;
    protected readonly IProductService _productService;
    protected readonly ITopicService _topicService;
    protected readonly IBlogService _blogService;

    public LlmsTxtService(IStaticCacheManager cacheManager,
        ISettingService settingService,
        IStoreContext storeContext,
        IWebHelper webHelper,
        INopUrlHelper nopUrlHelper,
        ICategoryService categoryService,
        IManufacturerService manufacturerService,
        IProductService productService,
        ITopicService topicService,
        IBlogService blogService)
    {
        _cacheManager = cacheManager;
        _settingService = settingService;
        _storeContext = storeContext;
        _webHelper = webHelper;
        _nopUrlHelper = nopUrlHelper;
        _categoryService = categoryService;
        _manufacturerService = manufacturerService;
        _productService = productService;
        _topicService = topicService;
        _blogService = blogService;
    }

    public virtual async Task<string> GetLlmsTxtAsync()
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();

        var key = new CacheKey($"{LlmsTxtDefaults.CachePrefix}.llms.{store.Id}")
        {
            CacheTime = Math.Max(1, settings.CacheMinutes)
        };

        return await _cacheManager.GetAsync(key, async () =>
        {
            var model = await PrepareModelAsync(store, settings);
            return await BuildLlmsTxtAsync(model);
        });
    }

    public virtual async Task<string> GetLlmsFullTxtAsync()
    {
        var store = await _storeContext.GetCurrentStoreAsync();
        var settings = await _settingService.LoadSettingAsync<LlmsTxtSettings>();

        var key = new CacheKey($"{LlmsTxtDefaults.CachePrefix}.llmsfull.{store.Id}")
        {
            CacheTime = Math.Max(1, settings.CacheMinutes)
        };

        return await _cacheManager.GetAsync(key, async () =>
        {
            var model = await PrepareModelAsync(store, settings);
            return await BuildLlmsFullTxtAsync(model);
        });
    }

    public virtual async Task ClearCacheAsync() =>
        await _cacheManager.RemoveByPrefixAsync(LlmsTxtDefaults.CachePrefix);

    #region Content collection

    protected virtual async Task<LlmsDocumentModel> PrepareModelAsync(Store store, LlmsTxtSettings settings)
    {
        var model = new LlmsDocumentModel
        {
            StoreName = string.IsNullOrWhiteSpace(store.Name) ? "Store" : store.Name.Trim(),
            StoreUrl = _webHelper.GetStoreLocation(),
            Summary = BuildSummary(store, settings),
            SummaryLength = settings.SummaryLength
        };

        model.MainPages.AddRange(new[]
        {
            new LlmsItem { Title = model.StoreName, Url = _webHelper.GetStoreLocation(), Text = model.Summary },
            new LlmsItem { Title = "Search", Url = Absolute(_nopUrlHelper.RouteUrl(NopRouteNames.General.SEARCH)) },
            new LlmsItem { Title = "Blog", Url = Absolute(_nopUrlHelper.RouteUrl(NopRouteNames.General.BLOG)) },
            new LlmsItem { Title = "Contact us", Url = Absolute(_nopUrlHelper.RouteUrl(NopRouteNames.General.CONTACT_US)) },
            new LlmsItem { Title = "Sitemap", Url = Absolute(_nopUrlHelper.RouteUrl(NopRouteNames.General.SITEMAP)) }
        });

        var maxItems = settings.MaxItemsPerSection > 0 ? settings.MaxItemsPerSection : int.MaxValue;

        if (settings.IncludePages)
        {
            var topics = await _topicService.GetAllTopicsAsync(store.Id, showHidden: false);
            foreach (var topic in topics.Where(t => !t.IsPasswordProtected).Take(maxItems))
            {
                model.Pages.Add(new LlmsItem
                {
                    Title = FirstNonEmpty(topic.Title, topic.SystemName),
                    Url = Absolute(await _nopUrlHelper.RouteGenericUrlAsync(topic)),
                    Text = ToPlainText(topic.Body)
                });
            }
        }

        if (settings.IncludeCategories)
        {
            var categories = await _categoryService.GetAllCategoriesAsync(storeId: store.Id, showHidden: false);
            foreach (var category in categories.Take(maxItems))
            {
                model.Categories.Add(new LlmsItem
                {
                    Title = category.Name,
                    Url = Absolute(await _nopUrlHelper.RouteGenericUrlAsync(category)),
                    Text = ToPlainText(category.Description)
                });
            }
        }

        if (settings.IncludeBrands)
        {
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync(storeId: store.Id, showHidden: false);
            foreach (var manufacturer in manufacturers.Take(maxItems))
            {
                model.Brands.Add(new LlmsItem
                {
                    Title = manufacturer.Name,
                    Url = Absolute(await _nopUrlHelper.RouteGenericUrlAsync(manufacturer)),
                    Text = ToPlainText(manufacturer.Description)
                });
            }
        }

        if (settings.IncludeProducts)
        {
            var products = await _productService.SearchProductsAsync(
                pageIndex: 0,
                pageSize: maxItems,
                storeId: store.Id,
                visibleIndividuallyOnly: true,
                showHidden: false);

            foreach (var product in products)
            {
                model.Products.Add(new LlmsItem
                {
                    Title = product.Name,
                    Url = Absolute(await _nopUrlHelper.RouteGenericUrlAsync(product)),
                    Text = ToPlainText(FirstNonEmpty(product.ShortDescription, product.FullDescription)),
                    FullText = ToPlainText(FirstNonEmpty(product.FullDescription, product.ShortDescription))
                });
            }
        }

        if (settings.IncludeBlogPosts)
        {
            var blogPosts = await _blogService.GetAllBlogPostsAsync(
                storeId: store.Id,
                languageId: 0,
                pageIndex: 0,
                pageSize: maxItems,
                showHidden: false);

            foreach (var post in blogPosts)
            {
                model.BlogPosts.Add(new LlmsItem
                {
                    Title = post.Title,
                    Url = Absolute(await _nopUrlHelper.RouteGenericUrlAsync(post)),
                    Text = ToPlainText(FirstNonEmpty(post.BodyOverview, post.Body)),
                    FullText = ToPlainText(post.Body)
                });
            }
        }

        return model;
    }

    protected virtual string BuildSummary(Store store, LlmsTxtSettings settings)
    {
        if (!string.IsNullOrWhiteSpace(settings.SiteSummary))
            return settings.SiteSummary.Trim();

        return $"Online store: {store.Name}. Catalog, product and service information of {store.Url?.TrimEnd('/') ?? _webHelper.GetStoreLocation().TrimEnd('/')}.";
    }

    #endregion

    #region Document builders

    protected virtual Task<string> BuildLlmsTxtAsync(LlmsDocumentModel model)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"# {model.StoreName}");
        sb.AppendLine();
        sb.AppendLine($"> {model.Summary}");
        sb.AppendLine();

        AppendLinkSection(sb, "Main pages", model.MainPages, model);
        AppendLinkSection(sb, "Content pages", model.Pages, model);
        AppendLinkSection(sb, "Categories", model.Categories, model);
        AppendLinkSection(sb, "Brands", model.Brands, model);
        AppendLinkSection(sb, "Products", model.Products, model);
        AppendLinkSection(sb, "Blog", model.BlogPosts, model);

        return Task.FromResult(sb.ToString());
    }

    protected virtual Task<string> BuildLlmsFullTxtAsync(LlmsDocumentModel model)
    {
        var sb = new StringBuilder();

        sb.AppendLine($"# {model.StoreName}");
        sb.AppendLine();
        sb.AppendLine($"> {model.Summary}");
        sb.AppendLine();

        AppendFullSection(sb, "Main pages", model.MainPages, model);
        AppendFullSection(sb, "Content pages", model.Pages, model);
        AppendFullSection(sb, "Categories", model.Categories, model);
        AppendFullSection(sb, "Brands", model.Brands, model);
        AppendFullSection(sb, "Products", model.Products, model);
        AppendFullSection(sb, "Blog", model.BlogPosts, model);

        return Task.FromResult(sb.ToString());
    }

    protected virtual void AppendLinkSection(StringBuilder sb, string title, List<LlmsItem> items, LlmsDocumentModel model)
    {
        if (items.Count == 0)
            return;

        sb.AppendLine($"## {title}");
        sb.AppendLine();

        foreach (var item in items)
        {
            var summary = Truncate(ToSingleLine(item.Text), model.SummaryLength);
            sb.AppendLine(string.IsNullOrEmpty(summary)
                ? $"- [{item.Title}]({item.Url})"
                : $"- [{item.Title}]({item.Url}): {summary}");
        }

        sb.AppendLine();
    }

    protected virtual void AppendFullSection(StringBuilder sb, string title, List<LlmsItem> items, LlmsDocumentModel model)
    {
        if (items.Count == 0)
            return;

        sb.AppendLine($"## {title}");
        sb.AppendLine();

        foreach (var item in items)
        {
            sb.AppendLine($"### [{item.Title}]({item.Url})");
            sb.AppendLine();

            var body = string.IsNullOrEmpty(item.FullText) ? item.Text : item.FullText;
            if (!string.IsNullOrEmpty(body))
            {
                sb.AppendLine(body);
                sb.AppendLine();
            }
        }
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Makes a URL absolute against the current store location.
    /// </summary>
    protected virtual string Absolute(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return _webHelper.GetStoreLocation();

        url = url.Trim();
        if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return url;

        return $"{_webHelper.GetStoreLocation().TrimEnd('/')}/{url.TrimStart('~', '/')}";
    }

    /// <summary>
    /// Strips HTML markup so CMS content can be embedded in the markdown files.
    /// Block elements become line breaks; inline tags are removed without adding
    /// spaces, so CJK text doesn't get split up.
    /// </summary>
    protected virtual string ToPlainText(string? html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return string.Empty;

        var text = Regex.Replace(html, @"<script\b[^>]*>[\s\S]*?</script>", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<style\b[^>]*>[\s\S]*?</style>", " ", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<br\s*/?>|</p>|</div>|</li>|</h[1-6]>|</tr>|</section>|</article>", "\n", RegexOptions.IgnoreCase);
        text = Regex.Replace(text, @"<[^>]+>", string.Empty);
        text = WebUtility.HtmlDecode(text);
        text = Regex.Replace(text, @"[ \t\r\f\v]+", " ");
        text = Regex.Replace(text, @"\n\s*\n+", "\n\n");
        return text.Trim();
    }

    /// <summary>
    /// Flattens text into a single line (for llms.txt link summaries).
    /// </summary>
    protected virtual string ToSingleLine(string text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        return Regex.Replace(text.Replace('\n', ' '), @"\s+", " ").Trim();
    }

    protected virtual string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || maxLength <= 0 || text.Length <= maxLength)
            return text;

        var cut = text[..maxLength];
        var lastSpace = cut.LastIndexOfAny(new[] { ' ', '\n' });
        if (lastSpace > maxLength / 2)
            cut = cut[..lastSpace];

        return cut.TrimEnd() + "…";
    }

    protected static string FirstNonEmpty(params string?[] values)
    {
        foreach (var value in values)
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

        return string.Empty;
    }

    #endregion

    #region Models

    protected class LlmsDocumentModel
    {
        public string StoreName { get; set; } = string.Empty;
        public string StoreUrl { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public int SummaryLength { get; set; } = 300;
        public List<LlmsItem> MainPages { get; } = new();
        public List<LlmsItem> Pages { get; } = new();
        public List<LlmsItem> Categories { get; } = new();
        public List<LlmsItem> Brands { get; } = new();
        public List<LlmsItem> Products { get; } = new();
        public List<LlmsItem> BlogPosts { get; } = new();
    }

    protected class LlmsItem
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string FullText { get; set; } = string.Empty;
    }

    #endregion
}
