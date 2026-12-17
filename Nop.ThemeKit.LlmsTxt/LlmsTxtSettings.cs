using Nop.Core.Configuration;

namespace Nop.Plugin.ThemeKit.LlmsTxt;

public class LlmsTxtSettings : ISettings
{
    /// <summary>Master switch. When disabled, neither the files nor the footer links are served.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Show links to llms.txt / llms-full.txt in the storefront footer.</summary>
    public bool ShowFooterLinks { get; set; } = true;

    /// <summary>Label shown in front of the footer links.</summary>
    public string FooterLinkText { get; set; } = "AI 可读站点信息";

    /// <summary>Add &lt;link rel="alternate" type="text/plain"&gt; discovery tags to the page head.</summary>
    public bool ShowHeadLinks { get; set; } = true;

    /// <summary>Include content pages (topics such as "About us", "Privacy policy") in the files.</summary>
    public bool IncludePages { get; set; } = true;

    /// <summary>Include categories in the files.</summary>
    public bool IncludeCategories { get; set; } = true;

    /// <summary>Include brands (manufacturers) in the files.</summary>
    public bool IncludeBrands { get; set; } = true;

    /// <summary>Include products in the files.</summary>
    public bool IncludeProducts { get; set; } = true;

    /// <summary>Include blog posts in the files.</summary>
    public bool IncludeBlogPosts { get; set; } = true;

    /// <summary>Max entries per section (0 = no limit).</summary>
    public int MaxItemsPerSection { get; set; } = 200;

    /// <summary>Max characters of the per-item description shown in llms.txt (llms-full.txt always uses the full text).</summary>
    public int SummaryLength { get; set; } = 300;

    /// <summary>Minutes to cache the generated files before rebuilding them.</summary>
    public int CacheMinutes { get; set; } = 30;

    /// <summary>Optional summary shown in the blockquote of both files. Falls back to the store description.</summary>
    public string SiteSummary { get; set; } = string.Empty;
}

public static class LlmsTxtDefaults
{
    public const string SystemName = "ThemeKit.LlmsTxt";
    public const string FolderName = "ThemeKit.LlmsTxt";
    public const string CachePrefix = "themetkit.llmstxt";

    /// <summary>Public URL (relative to the store root) of the concise file.</summary>
    public const string LlmsFileName = "llms.txt";

    /// <summary>Public URL (relative to the store root) of the full-content file.</summary>
    public const string LlmsFullFileName = "llms-full.txt";
}
